using System;
using System.Collections.Generic;
using PlantPlanet.StaticData;

namespace PlantPlanet._Editor.StaticData
{
    /// <summary>
    /// 單一靜態資料分頁的匯出規格定義（對應中文分頁名稱、英文表名、C# 類別名稱與主鍵欄位）
    /// </summary>
    public sealed class StaticDataTableExportSpec
    {
        public string SheetTitle { get; }
        public string TableName { get; }
        public string RowClassName { get; }
        public string PrimaryKeyField { get; }
        public string SecondaryKeyField { get; }
        public bool IsGlobalConfig { get; }
        public bool GenerateIdConstants { get; }
        public string IdConstantsClassName { get; }
        public string ClassDescription { get; }

        public StaticDataTableExportSpec(
            string sheetTitle,
            string tableName,
            string primaryKeyField,
            string classDescription,
            string secondaryKeyField = null,
            bool isGlobalConfig = false,
            bool generateIdConstants = false,
            string idConstantsClassName = null)
        {
            SheetTitle = sheetTitle;
            TableName = tableName;
            RowClassName = "StaticData" + tableName + "Row";
            PrimaryKeyField = primaryKeyField;
            SecondaryKeyField = secondaryKeyField;
            IsGlobalConfig = isGlobalConfig;
            GenerateIdConstants = generateIdConstants;
            IdConstantsClassName = idConstantsClassName;
            ClassDescription = classDescription;
        }
    }

    /// <summary>
    /// 靜態資料同步工具全域匯出設定表：集中定義所有分頁對應、輸出路徑、略過欄位與強型別枚舉覆寫規則
    /// </summary>
    public static class StaticDataTableExportConfig
    {
        public const string DefaultSourcePath = "StaticDataSource/PlantPlanetStaticData.xlsx";
        public const string JsonOutputDir = "Assets/Application/Json/StaticData";
        public const string GeneratedCsDir = "Assets/Script/StaticData/Generated";
        public const string AddressablesGroupName = "StaticData";
        public const string AddressablesLabel = "StaticData";

        public static readonly HashSet<string> SkippedSheetTitles = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "欄位說明與枚舉對照"
        };

        /// <summary>
        /// 不匯出至 JSON 與 C# 的企劃備註欄位
        /// </summary>
        public static readonly HashSet<string> ExcludedColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "note"
        };

        public static readonly StaticDataTableExportSpec[] Specs =
        {
            new StaticDataTableExportSpec("關卡建築", StaticDataTableNames.StageBuilding, "buildingId",
                "關卡建築主表單筆資料列（對應 StageBuilding.json）",
                generateIdConstants: true, idConstantsClassName: "StaticDataStageBuildingIds"),
            new StaticDataTableExportSpec("關卡建築等級", StaticDataTableNames.StageBuildingLevel, "buildingId",
                "關卡建築各等級消耗、工人上限、效果與配方資料列（對應 StageBuildingLevel.json）",
                secondaryKeyField: "level"),
            new StaticDataTableExportSpec("關卡物品", StaticDataTableNames.StageItem, "itemId",
                "關卡物品、料理、副產品與藍圖單筆資料列（對應 StageItem.json）",
                generateIdConstants: true, idConstantsClassName: "StaticDataStageItemIds"),
            new StaticDataTableExportSpec("關卡配方", StaticDataTableNames.StageRecipe, "recipeId",
                "關卡建築生產與合成配方單筆資料列（對應 StageRecipe.json）",
                generateIdConstants: true, idConstantsClassName: "StaticDataStageRecipeIds"),
            new StaticDataTableExportSpec("關卡設計", StaticDataTableNames.StageDesign, "stageId",
                "單一關卡星球配置、初始資源與通關條件資料列（對應 StageDesign.json）",
                generateIdConstants: true, idConstantsClassName: "StaticDataStageDesignIds"),
            new StaticDataTableExportSpec("家園建築", StaticDataTableNames.HomeBuilding, "homeBuildingId",
                "家園建築主表單筆資料列（對應 HomeBuilding.json）",
                generateIdConstants: true, idConstantsClassName: "StaticDataHomeBuildingIds"),
            new StaticDataTableExportSpec("家園建築等級", StaticDataTableNames.HomeBuildingLevel, "homeBuildingId",
                "家園建築各等級升級消耗與功能參數資料列（對應 HomeBuildingLevel.json）",
                secondaryKeyField: "level"),
            new StaticDataTableExportSpec("家園物品", StaticDataTableNames.HomeItem, "itemId",
                "家園物品、輔助道具、外觀與商店商品單筆資料列（對應 HomeItem.json）",
                generateIdConstants: true, idConstantsClassName: "StaticDataHomeItemIds"),
            new StaticDataTableExportSpec("家園配方", StaticDataTableNames.HomeRecipe, "homeRecipeId",
                "家園離線產出與手動合成配方單筆資料列（對應 HomeRecipe.json）",
                generateIdConstants: true, idConstantsClassName: "StaticDataHomeRecipeIds"),
            new StaticDataTableExportSpec("npc", StaticDataTableNames.Npc, "charId",
                "角色、居民與 NPC 單筆資料列（對應 Npc.json）",
                generateIdConstants: true, idConstantsClassName: "StaticDataNpcIds"),
            new StaticDataTableExportSpec("駐點星球", StaticDataTableNames.StationPlanet, "stationPlanetId",
                "駐點星球與附屬關卡設定單筆資料列（對應 StationPlanet.json）",
                generateIdConstants: true, idConstantsClassName: "StaticDataStationPlanetIds"),
            new StaticDataTableExportSpec("任務星球", StaticDataTableNames.MissionPlanet, "missionPlanetId",
                "任務星球輪替、隨機池與分級獎勵單筆資料列（對應 MissionPlanet.json）",
                generateIdConstants: true, idConstantsClassName: "StaticDataMissionPlanetIds"),
            new StaticDataTableExportSpec("對話", StaticDataTableNames.Dialogue, "dialogueId",
                "劇情對話與漫畫分格演出單筆資料列（對應 Dialogue.json）"),
            new StaticDataTableExportSpec("全域系統常數", StaticDataTableNames.GlobalConfig, "configKey",
                "全遊戲單一系統常數設定類別（對應 GlobalConfig.json）",
                isGlobalConfig: true),
        };

        /// <summary>
        /// 依「欄位說明與枚舉對照」指定固定行為欄位的強型別 C# Enum（其餘 ID 欄位一律保持 string）
        /// Key 格式："{TableName}.{fieldKey}"
        /// </summary>
        public static readonly Dictionary<string, (Type EnumType, bool IsArray)> EnumOverrides =
            new Dictionary<string, (Type, bool)>(StringComparer.Ordinal)
            {
                // StageBuilding
                { $"{StaticDataTableNames.StageBuilding}.category", (typeof(StaticDataBuildingCategory), false) },
                { $"{StaticDataTableNames.StageBuilding}.subCategory", (typeof(StaticDataBuildingSubCategory), false) },
                { $"{StaticDataTableNames.StageBuilding}.buildableTerrains", (typeof(StaticDataTerrainType), true) },
                { $"{StaticDataTableNames.StageBuilding}.becomeTerrain", (typeof(StaticDataTerrainType), false) },
                { $"{StaticDataTableNames.StageBuilding}.effectType", (typeof(StaticDataEffectType), false) },

                // StageItem
                { $"{StaticDataTableNames.StageItem}.category", (typeof(StaticDataItemCategory), false) },

                // StageRecipe
                { $"{StaticDataTableNames.StageRecipe}.frequency", (typeof(StaticDataFabricateFrequency), false) },

                // StageDesign
                { $"{StaticDataTableNames.StageDesign}.taskDisplayStyle", (typeof(StaticDataTaskDisplayStyle), false) },
                { $"{StaticDataTableNames.StageDesign}.winConditionMode", (typeof(StaticDataWinConditionMode), false) },

                // HomeBuilding
                { $"{StaticDataTableNames.HomeBuilding}.category", (typeof(StaticDataHomeBuildingCategory), false) },

                // HomeItem
                { $"{StaticDataTableNames.HomeItem}.itemType", (typeof(StaticDataHomeItemType), false) },
                { $"{StaticDataTableNames.HomeItem}.shopTab", (typeof(StaticDataShopTab), false) },

                // HomeRecipe
                { $"{StaticDataTableNames.HomeRecipe}.recipeMode", (typeof(StaticDataHomeRecipeMode), false) },
                { $"{StaticDataTableNames.HomeRecipe}.outputType", (typeof(StaticDataHomeOutputType), false) },

                // Npc
                { $"{StaticDataTableNames.Npc}.roleType", (typeof(StaticDataNpcRoleType), false) },
                { $"{StaticDataTableNames.Npc}.species", (typeof(StaticDataSpecies), false) },
                { $"{StaticDataTableNames.Npc}.ageGroup", (typeof(StaticDataAgeGroup), false) },
                { $"{StaticDataTableNames.Npc}.gender", (typeof(StaticDataGender), false) },
                { $"{StaticDataTableNames.Npc}.planetScope", (typeof(StaticDataPlanetScope), true) },

                // Dialogue
                { $"{StaticDataTableNames.Dialogue}.presentationType", (typeof(StaticDataPresentationType), false) },
                { $"{StaticDataTableNames.Dialogue}.triggerType", (typeof(StaticDataTriggerType), false) },
            };

        public static StaticDataTableExportSpec FindSpec(string sheetTitleOrTableName)
        {
            if (string.IsNullOrWhiteSpace(sheetTitleOrTableName))
                return null;

            string trimmed = sheetTitleOrTableName.Trim();
            for (int i = 0; i < Specs.Length; i++)
            {
                if (string.Equals(Specs[i].SheetTitle, trimmed, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(Specs[i].TableName, trimmed, StringComparison.OrdinalIgnoreCase))
                {
                    return Specs[i];
                }
            }
            return null;
        }
    }
}
