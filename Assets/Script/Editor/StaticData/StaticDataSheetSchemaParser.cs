using System;
using System.Collections.Generic;

namespace PlantPlanet._Editor.StaticData
{
    /// <summary>
    /// 靜態資料單一欄位的中繼描述（由第 1～3 列表頭解析而得，供 JSON 匯出與 C# 程式碼產生共用）
    /// </summary>
    public sealed class StaticDataFieldSchema
    {
        public int ColumnIndex { get; set; }
        public string RawType { get; set; }
        public string ChineseTitle { get; set; }
        public string FieldKey { get; set; }
        public Type EnumType { get; set; }
        public bool IsArray { get; set; }
        public bool IsExcluded { get; set; }

        public string CSharpTypeName
        {
            get
            {
                if (EnumType != null)
                    return IsArray ? EnumType.Name + "[]" : EnumType.Name;
                return RawType;
            }
        }
    }

    /// <summary>
    /// 靜態資料解析後的單筆原始文字資料列（保留來源試算表列號以利驗證報錯定位）
    /// </summary>
    public sealed class StaticDataParsedRow
    {
        public int SheetRowNumber { get; set; }
        public Dictionary<string, string> Values { get; set; } = new Dictionary<string, string>(StringComparer.Ordinal);

        public string Get(string key) => Values.TryGetValue(key, out var v) ? v : string.Empty;
    }

    /// <summary>
    /// 靜態資料解析後的單一分頁結構（含匯出規格、欄位定義與所有有效資料列）
    /// </summary>
    public sealed class StaticDataParsedSheet
    {
        public StaticDataTableExportSpec Spec { get; set; }
        public List<StaticDataFieldSchema> Fields { get; set; } = new List<StaticDataFieldSchema>();
        public List<StaticDataParsedRow> Rows { get; set; } = new List<StaticDataParsedRow>();
    }

    /// <summary>
    /// 靜態資料表頭與資料列解析器：依「第 1 列型別 / 第 2 列中文標題 / 第 3 列欄位 Key / 第 4 列起資料」規範解析整份活頁簿
    /// </summary>
    public static class StaticDataSheetSchemaParser
    {
        public static List<StaticDataParsedSheet> ParseWorkbook(
            Dictionary<string, List<string[]>> rawSheets,
            List<string> warnings)
        {
            var parsedList = new List<StaticDataParsedSheet>();

            for (int s = 0; s < StaticDataTableExportConfig.Specs.Length; s++)
            {
                var spec = StaticDataTableExportConfig.Specs[s];
                List<string[]> grid = null;

                if (!rawSheets.TryGetValue(spec.SheetTitle, out grid) &&
                    !rawSheets.TryGetValue(spec.TableName, out grid))
                {
                    warnings?.Add($"來源中找不到分頁「{spec.SheetTitle}」（{spec.TableName}），已略過。");
                    continue;
                }

                parsedList.Add(ParseSingleSheet(spec, grid, warnings));
            }

            foreach (var key in rawSheets.Keys)
            {
                if (StaticDataTableExportConfig.SkippedSheetTitles.Contains(key))
                    continue;
                if (StaticDataTableExportConfig.FindSpec(key) == null)
                    warnings?.Add($"未註冊的分頁「{key}」未列於 StaticDataTableExportConfig，已略過。");
            }

            return parsedList;
        }

        public static StaticDataParsedSheet ParseSingleSheet(StaticDataTableExportSpec spec, List<string[]> grid, List<string> warnings)
        {
            var sheet = new StaticDataParsedSheet { Spec = spec };
            if (grid == null || grid.Count < 3)
            {
                warnings?.Add($"分頁「{spec.SheetTitle}」不足 3 列（需含型別、中文標題、欄位 Key）。");
                return sheet;
            }

            var typeRow = grid[0];
            var titleRow = grid[1];
            var keyRow = grid[2];

            int colCount = Math.Max(typeRow.Length, Math.Max(titleRow.Length, keyRow.Length));
            for (int c = 0; c < colCount; c++)
            {
                string rawType = c < typeRow.Length ? (typeRow[c] ?? string.Empty).Trim() : string.Empty;
                string title = c < titleRow.Length ? (titleRow[c] ?? string.Empty).Trim() : string.Empty;
                string fieldKey = c < keyRow.Length ? (keyRow[c] ?? string.Empty).Trim() : string.Empty;

                if (string.IsNullOrEmpty(fieldKey))
                    continue;

                bool isExcluded = StaticDataTableExportConfig.ExcludedColumns.Contains(fieldKey);
                bool isArray = rawType.EndsWith("[]", StringComparison.Ordinal);
                Type enumType = null;

                string overrideKey = $"{spec.TableName}.{fieldKey}";
                if (StaticDataTableExportConfig.EnumOverrides.TryGetValue(overrideKey, out var enumInfo))
                {
                    enumType = enumInfo.EnumType;
                    isArray = enumInfo.IsArray;
                }

                sheet.Fields.Add(new StaticDataFieldSchema
                {
                    ColumnIndex = c,
                    RawType = string.IsNullOrEmpty(rawType) ? "string" : rawType,
                    ChineseTitle = title,
                    FieldKey = fieldKey,
                    EnumType = enumType,
                    IsArray = isArray,
                    IsExcluded = isExcluded
                });
            }

            for (int r = 3; r < grid.Count; r++)
            {
                var rowCells = grid[r];
                if (IsRowBlank(rowCells))
                    continue;

                var parsedRow = new StaticDataParsedRow { SheetRowNumber = r + 1 };
                bool hasPrimaryKey = false;

                for (int f = 0; f < sheet.Fields.Count; f++)
                {
                    var field = sheet.Fields[f];
                    string val = field.ColumnIndex < rowCells.Length
                        ? (rowCells[field.ColumnIndex] ?? string.Empty).Trim()
                        : string.Empty;
                    parsedRow.Values[field.FieldKey] = val;

                    if (field.FieldKey == spec.PrimaryKeyField && !string.IsNullOrEmpty(val))
                        hasPrimaryKey = true;
                }

                if (!hasPrimaryKey)
                    continue;

                sheet.Rows.Add(parsedRow);
            }

            return sheet;
        }

        private static bool IsRowBlank(string[] cells)
        {
            if (cells == null) return true;
            for (int i = 0; i < cells.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(cells[i]))
                    return false;
            }
            return true;
        }

        public static string[] SplitArray(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return Array.Empty<string>();

            var parts = raw.Split(';');
            var list = new List<string>(parts.Length);
            for (int i = 0; i < parts.Length; i++)
            {
                string t = parts[i].Trim();
                if (!string.IsNullOrEmpty(t))
                    list.Add(t);
            }
            return list.ToArray();
        }
    }
}
