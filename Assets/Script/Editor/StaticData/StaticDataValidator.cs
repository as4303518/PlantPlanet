using System;
using System.Collections.Generic;
using System.Globalization;
using PlantPlanet.StaticData;

namespace PlantPlanet._Editor.StaticData
{
    /// <summary>
    /// 靜態資料驗證問題嚴重度等級
    /// </summary>
    public enum StaticDataValidationSeverity
    {
        Warning,
        Error
    }

    /// <summary>
    /// 靜態資料驗證器回報的單筆錯誤或警告訊息
    /// </summary>
    public sealed class StaticDataValidationIssue
    {
        public StaticDataValidationSeverity Severity { get; set; }
        public string TableName { get; set; }
        public int RowNumber { get; set; }
        public string Message { get; set; }

        public override string ToString()
        {
            string rowPart = RowNumber > 0 ? $" (第 {RowNumber} 列)" : string.Empty;
            return $"[{Severity}] {TableName}{rowPart}: {Message}";
        }
    }

    /// <summary>
    /// 靜態資料完整性驗證器：於匯出 JSON 前檢查主鍵唯一性、跨表外鍵引用、平行陣列長度、副產品機率加總與型別／枚舉合法性
    /// </summary>
    public static class StaticDataValidator
    {
        public static List<StaticDataValidationIssue> Validate(List<StaticDataParsedSheet> sheets)
        {
            var issues = new List<StaticDataValidationIssue>();
            var byName = new Dictionary<string, StaticDataParsedSheet>(StringComparer.Ordinal);
            for (int i = 0; i < sheets.Count; i++)
                byName[sheets[i].Spec.TableName] = sheets[i];

            var globalIds = new Dictionary<string, string>(StringComparer.Ordinal);

            for (int s = 0; s < sheets.Count; s++)
            {
                var sheet = sheets[s];
                var spec = sheet.Spec;
                var seenKeys = new HashSet<string>(StringComparer.Ordinal);

                for (int r = 0; r < sheet.Rows.Count; r++)
                {
                    var row = sheet.Rows[r];
                    string pk = row.Get(spec.PrimaryKeyField);
                    string compositeKey = string.IsNullOrEmpty(spec.SecondaryKeyField)
                        ? pk
                        : $"{pk}#{row.Get(spec.SecondaryKeyField)}";

                    if (!seenKeys.Add(compositeKey))
                        AddError(issues, spec.TableName, row.SheetRowNumber, $"重複主鍵 \"{compositeKey}\"");

                    if (string.IsNullOrEmpty(spec.SecondaryKeyField) && !spec.IsGlobalConfig)
                    {
                        if (globalIds.TryGetValue(pk, out var otherTable) && otherTable != spec.TableName)
                            AddError(issues, spec.TableName, row.SheetRowNumber, $"全域 ID \"{pk}\" 與分頁 {otherTable} 撞名");
                        else
                            globalIds[pk] = spec.TableName;
                    }

                    for (int f = 0; f < sheet.Fields.Count; f++)
                    {
                        var field = sheet.Fields[f];
                        if (field.IsExcluded) continue;
                        string raw = row.Get(field.FieldKey);
                        if (string.IsNullOrEmpty(raw)) continue;

                        ValidateFieldValue(spec.TableName, row.SheetRowNumber, field, raw, issues);
                    }
                }
            }

            var stageBuildingIds = CollectKeySet(byName, StaticDataTableNames.StageBuilding, "buildingId");
            var stageItemIds = CollectKeySet(byName, StaticDataTableNames.StageItem, "itemId");
            var stageRecipeIds = CollectKeySet(byName, StaticDataTableNames.StageRecipe, "recipeId");

            if (byName.TryGetValue(StaticDataTableNames.StageBuildingLevel, out var lvSheet))
            {
                var buildingsWithLevels = new HashSet<string>(StringComparer.Ordinal);
                var usedRecipes = new HashSet<string>(StringComparer.Ordinal);

                foreach (var row in lvSheet.Rows)
                {
                    string bId = row.Get("buildingId");
                    buildingsWithLevels.Add(bId);
                    if (stageBuildingIds.Count > 0 && !stageBuildingIds.Contains(bId))
                        AddError(issues, lvSheet.Spec.TableName, row.SheetRowNumber, $"buildingId \"{bId}\" 不存在於 StageBuilding");

                    CheckParallelParity(issues, lvSheet.Spec.TableName, row, "costItemIds", "costCounts");
                    CheckForeignKeys(issues, lvSheet.Spec.TableName, row, "costItemIds", stageItemIds, "StageItem");
                    CheckForeignKeys(issues, lvSheet.Spec.TableName, row, "recipeIds", stageRecipeIds, "StageRecipe");

                    foreach (var recId in StaticDataSheetSchemaParser.SplitArray(row.Get("recipeIds")))
                        usedRecipes.Add(recId);
                }

                foreach (var bId in stageBuildingIds)
                {
                    if (!buildingsWithLevels.Contains(bId))
                        AddWarning(issues, StaticDataTableNames.StageBuilding, 0, $"建築 \"{bId}\" 沒有任何等級資料列");
                }

                foreach (var recId in stageRecipeIds)
                {
                    if (!usedRecipes.Contains(recId))
                        AddWarning(issues, StaticDataTableNames.StageRecipe, 0, $"配方 \"{recId}\" 未被任何建築等級引用");
                }
            }

            if (byName.TryGetValue(StaticDataTableNames.StageRecipe, out var recipeSheet))
            {
                foreach (var row in recipeSheet.Rows)
                {
                    CheckParallelParity(issues, recipeSheet.Spec.TableName, row, "inputItemIds", "inputCounts");
                    CheckParallelParity(issues, recipeSheet.Spec.TableName, row, "outputItemIds", "outputCounts");
                    CheckForeignKeys(issues, recipeSheet.Spec.TableName, row, "inputItemIds", stageItemIds, "StageItem");
                    CheckForeignKeys(issues, recipeSheet.Spec.TableName, row, "outputItemIds", stageItemIds, "StageItem");
                }
            }

            if (byName.TryGetValue(StaticDataTableNames.StageItem, out var itemSheet))
            {
                foreach (var row in itemSheet.Rows)
                {
                    CheckParallelParity(issues, itemSheet.Spec.TableName, row, "byproductItemIds", "byproductRates");
                    CheckParallelParity(issues, itemSheet.Spec.TableName, row, "researchCostItemIds", "researchCostCounts");
                    CheckForeignKeys(issues, itemSheet.Spec.TableName, row, "mainProductItemId", stageItemIds, "StageItem");
                    CheckForeignKeys(issues, itemSheet.Spec.TableName, row, "byproductItemIds", stageItemIds, "StageItem");
                    CheckForeignKeys(issues, itemSheet.Spec.TableName, row, "researchCostItemIds", stageItemIds, "StageItem");

                    string unlockTarget = row.Get("unlockTargetId");
                    if (!string.IsNullOrEmpty(unlockTarget) &&
                        !stageBuildingIds.Contains(unlockTarget) &&
                        !stageItemIds.Contains(unlockTarget))
                    {
                        AddWarning(issues, itemSheet.Spec.TableName, row.SheetRowNumber, $"unlockTargetId \"{unlockTarget}\" 未在 StageBuilding 或 StageItem 中找到");
                    }

                    var rates = StaticDataSheetSchemaParser.SplitArray(row.Get("byproductRates"));
                    if (rates.Length > 0)
                    {
                        float sum = 0f;
                        for (int i = 0; i < rates.Length; i++)
                        {
                            if (float.TryParse(rates[i], NumberStyles.Float, CultureInfo.InvariantCulture, out float v))
                                sum += v;
                        }
                        if (Math.Abs(sum - 100f) > 0.01f)
                        {
                            AddError(issues, itemSheet.Spec.TableName, row.SheetRowNumber, $"byproductRates 加總為 {sum}，應為 100");
                        }
                    }
                }
            }

            if (byName.TryGetValue(StaticDataTableNames.StageDesign, out var designSheet))
            {
                foreach (var row in designSheet.Rows)
                {
                    CheckParallelParity(issues, designSheet.Spec.TableName, row, "initWarehouseItemIds", "initWarehouseCounts");
                    CheckParallelParity(issues, designSheet.Spec.TableName, row, "firstClearRewardIds", "firstClearRewardCounts");
                }
            }

            if (byName.TryGetValue(StaticDataTableNames.HomeBuilding, out var homeBldSheet))
            {
                foreach (var row in homeBldSheet.Rows)
                    CheckParallelParity(issues, homeBldSheet.Spec.TableName, row, "researchCostItemIds", "researchCostCounts");
            }

            if (byName.TryGetValue(StaticDataTableNames.HomeBuildingLevel, out var homeLvSheet))
            {
                foreach (var row in homeLvSheet.Rows)
                    CheckParallelParity(issues, homeLvSheet.Spec.TableName, row, "upgradeCostItemIds", "upgradeCostCounts");
            }

            if (byName.TryGetValue(StaticDataTableNames.HomeRecipe, out var homeRecSheet))
            {
                foreach (var row in homeRecSheet.Rows)
                {
                    CheckParallelParity(issues, homeRecSheet.Spec.TableName, row, "inputItemIds", "inputCounts");
                    CheckParallelParity(issues, homeRecSheet.Spec.TableName, row, "outputItemIds", "outputCounts");
                }
            }

            return issues;
        }

        private static void ValidateFieldValue(
            string tableName,
            int rowNumber,
            StaticDataFieldSchema field,
            string raw,
            List<StaticDataValidationIssue> issues)
        {
            if (field.EnumType != null)
            {
                var tokens = field.IsArray ? StaticDataSheetSchemaParser.SplitArray(raw) : new[] { raw };
                for (int i = 0; i < tokens.Length; i++)
                {
                    if (!Enum.TryParse(field.EnumType, tokens[i], ignoreCase: true, out _))
                    {
                        AddError(issues, tableName, rowNumber, $"欄位 {field.FieldKey} 的值 \"{tokens[i]}\" 不是合法的 {field.EnumType.Name}");
                    }
                }
                return;
            }

            switch (field.RawType)
            {
                case "int":
                    if (!TryParseFlexibleInt(raw, out _))
                        AddError(issues, tableName, rowNumber, $"欄位 {field.FieldKey} 無法解析為 int：\"{raw}\"");
                    break;
                case "float":
                    if (!float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
                        AddError(issues, tableName, rowNumber, $"欄位 {field.FieldKey} 無法解析為 float：\"{raw}\"");
                    break;
                case "bool":
                    if (!raw.Equals("TRUE", StringComparison.OrdinalIgnoreCase) &&
                        !raw.Equals("FALSE", StringComparison.OrdinalIgnoreCase) &&
                        raw != "1" && raw != "0")
                        AddError(issues, tableName, rowNumber, $"欄位 {field.FieldKey} 無法解析為 bool：\"{raw}\"");
                    break;
                case "int[]":
                    foreach (var t in StaticDataSheetSchemaParser.SplitArray(raw))
                    {
                        if (!TryParseFlexibleInt(t, out _))
                            AddError(issues, tableName, rowNumber, $"欄位 {field.FieldKey} 元素 \"{t}\" 無法解析為 int");
                    }
                    break;
                case "float[]":
                    foreach (var t in StaticDataSheetSchemaParser.SplitArray(raw))
                    {
                        if (!float.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
                            AddError(issues, tableName, rowNumber, $"欄位 {field.FieldKey} 元素 \"{t}\" 無法解析為 float");
                    }
                    break;
            }
        }

        private static HashSet<string> CollectKeySet(Dictionary<string, StaticDataParsedSheet> map, string tableName, string keyField)
        {
            var set = new HashSet<string>(StringComparer.Ordinal);
            if (!map.TryGetValue(tableName, out var sheet)) return set;
            for (int i = 0; i < sheet.Rows.Count; i++)
            {
                var k = sheet.Rows[i].Get(keyField);
                if (!string.IsNullOrEmpty(k)) set.Add(k);
            }
            return set;
        }

        private static void CheckParallelParity(List<StaticDataValidationIssue> issues, string tableName, StaticDataParsedRow row, string fieldA, string fieldB)
        {
            int countA = StaticDataSheetSchemaParser.SplitArray(row.Get(fieldA)).Length;
            int countB = StaticDataSheetSchemaParser.SplitArray(row.Get(fieldB)).Length;
            if (countA != countB)
                AddError(issues, tableName, row.SheetRowNumber, $"平行陣列數量不符：{fieldA}({countA}) != {fieldB}({countB})");
        }

        private static void CheckForeignKeys(
            List<StaticDataValidationIssue> issues,
            string tableName,
            StaticDataParsedRow row,
            string fieldKey,
            HashSet<string> validIds,
            string targetTableName)
        {
            if (validIds.Count == 0) return;
            foreach (var id in StaticDataSheetSchemaParser.SplitArray(row.Get(fieldKey)))
            {
                if (!validIds.Contains(id))
                    AddError(issues, tableName, row.SheetRowNumber, $"欄位 {fieldKey} 引用了不存在於 {targetTableName} 的 ID \"{id}\"");
            }
        }

        public static bool TryParseFlexibleInt(string raw, out int value)
        {
            if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
                return true;
            if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double d) &&
                Math.Abs(d - Math.Round(d)) < 1e-9 &&
                d >= int.MinValue && d <= int.MaxValue)
            {
                value = (int)Math.Round(d);
                return true;
            }
            value = 0;
            return false;
        }

        private static void AddError(List<StaticDataValidationIssue> issues, string table, int row, string msg) =>
            issues.Add(new StaticDataValidationIssue { Severity = StaticDataValidationSeverity.Error, TableName = table, RowNumber = row, Message = msg });

        private static void AddWarning(List<StaticDataValidationIssue> issues, string table, int row, string msg) =>
            issues.Add(new StaticDataValidationIssue { Severity = StaticDataValidationSeverity.Warning, TableName = table, RowNumber = row, Message = msg });
    }
}
