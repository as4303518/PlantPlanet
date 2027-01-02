using System;
using System.Collections.Generic;

namespace PlantPlanet.StaticData
{
    /// <summary>
    /// 關卡建築主表容器（對應 StageBuilding.json）：提供建築分類、欄位型判定、可建地形與建造秒數查詢
    /// </summary>
    public sealed class StaticDataStageBuildingTable : StaticDataTable<StaticDataStageBuildingRow>
    {
        public static readonly StaticDataStageBuildingTable Empty = new StaticDataStageBuildingTable(string.Empty, Array.Empty<StaticDataStageBuildingRow>());

        public StaticDataStageBuildingTable(string version, IEnumerable<StaticDataStageBuildingRow> rows)
            : base(StaticDataTableNames.StageBuilding, version, rows, r => r.buildingId) { }

        public bool IsPlotProduction(string buildingId)
        {
            return TryGet(buildingId, out var row) && row.isPlotProduction;
        }

        public bool CanBuildOn(string buildingId, StaticDataTerrainType terrain)
        {
            return TryGet(buildingId, out var row) && row.CanBuildOn(terrain);
        }

        /// <summary>
        /// 取得建造時間：依新企劃 level=1 使用主表 buildTimeSec，升級無等待時間（0 秒）
        /// </summary>
        public float GetBuildTimeSec(string buildingId, int level)
        {
            if (level > 1) return 0f;
            return TryGet(buildingId, out var row) ? row.buildTimeSec : 0f;
        }

        public List<StaticDataStageBuildingRow> GetByCategory(StaticDataBuildingCategory category)
        {
            var list = new List<StaticDataStageBuildingRow>();
            for (int i = 0; i < Rows.Count; i++)
            {
                if (Rows[i].category == category)
                    list.Add(Rows[i]);
            }
            return list;
        }
    }

    /// <summary>
    /// 關卡建築等級表容器（對應 StageBuildingLevel.json）：以 (buildingId, level) 查詢各等級消耗、工人上限、存續時間、效果數值與累積配方
    /// </summary>
    public sealed class StaticDataStageBuildingLevelTable : StaticDataGroupedTable<StaticDataStageBuildingLevelRow, int>
    {
        public static readonly StaticDataStageBuildingLevelTable Empty = new StaticDataStageBuildingLevelTable(string.Empty, Array.Empty<StaticDataStageBuildingLevelRow>());

        public StaticDataStageBuildingLevelTable(string version, IEnumerable<StaticDataStageBuildingLevelRow> rows)
            : base(StaticDataTableNames.StageBuildingLevel, version, rows, r => r.buildingId, r => r.level) { }

        public int GetMaxLevel(string buildingId)
        {
            var group = GetGroup(buildingId);
            return group.Count > 0 ? group[group.Count - 1].level : 0;
        }

        public int GetMaxWorkers(string buildingId, int level)
        {
            return TryGet(buildingId, level, out var row) ? row.maxWorkers : 0;
        }

        public float GetEffectValue(string buildingId, int level)
        {
            return TryGet(buildingId, level, out var row) ? row.effectValue : 0f;
        }

        public float GetDurationSec(string buildingId, int level)
        {
            return TryGet(buildingId, level, out var row) ? row.durationSec : 0f;
        }

        public StaticDataItemCountPair[] GetCosts(string buildingId, int level)
        {
            return TryGet(buildingId, level, out var row) ? row.GetCosts() : Array.Empty<StaticDataItemCountPair>();
        }

        /// <summary>
        /// 累積取得 1..level 級的所有配方（同產出+同消耗簽章時，高等級覆蓋低等級，符合「同產品升級變快／省料」）
        /// </summary>
        public List<StaticDataStageRecipeRow> GetCumulativeRecipes(string buildingId, int level, StaticDataStageRecipeTable recipeTable)
        {
            var result = new List<StaticDataStageRecipeRow>();
            if (recipeTable == null || string.IsNullOrEmpty(buildingId) || level <= 0)
                return result;

            var group = GetGroup(buildingId);
            for (int g = 0; g < group.Count; g++)
            {
                var lvRow = group[g];
                if (lvRow.level > level) break;
                if (lvRow.recipeIds == null) continue;

                for (int r = 0; r < lvRow.recipeIds.Length; r++)
                {
                    if (!recipeTable.TryGet(lvRow.recipeIds[r], out var recipe))
                        continue;

                    int existingIdx = -1;
                    for (int k = 0; k < result.Count; k++)
                    {
                        if (result[k].HasSameSignature(recipe))
                        {
                            existingIdx = k;
                            break;
                        }
                    }

                    if (existingIdx >= 0)
                        result[existingIdx] = recipe;
                    else
                        result.Add(recipe);
                }
            }

            return result;
        }

        /// <summary>
        /// 取得單一等級開放的配方清單
        /// </summary>
        public List<StaticDataStageRecipeRow> GetLevelRecipes(string buildingId, int level, StaticDataStageRecipeTable recipeTable)
        {
            var result = new List<StaticDataStageRecipeRow>();
            if (recipeTable == null || !TryGet(buildingId, level, out var lvRow) || lvRow.recipeIds == null)
                return result;

            for (int i = 0; i < lvRow.recipeIds.Length; i++)
            {
                if (recipeTable.TryGet(lvRow.recipeIds[i], out var recipe))
                    result.Add(recipe);
            }
            return result;
        }
    }

    /// <summary>
    /// 關卡物品表容器（對應 StageItem.json）：提供物品分類、主產物轉換、副產品抽率與關卡研究室藍圖索引查詢
    /// </summary>
    public sealed class StaticDataStageItemTable : StaticDataTable<StaticDataStageItemRow>
    {
        public static readonly StaticDataStageItemTable Empty = new StaticDataStageItemTable(string.Empty, Array.Empty<StaticDataStageItemRow>());

        private readonly Dictionary<string, List<StaticDataStageItemRow>> _blueprintsByTarget = new Dictionary<string, List<StaticDataStageItemRow>>(StringComparer.Ordinal);

        public StaticDataStageItemTable(string version, IEnumerable<StaticDataStageItemRow> rows)
            : base(StaticDataTableNames.StageItem, version, rows, r => r.itemId)
        {
            for (int i = 0; i < Rows.Count; i++)
            {
                var row = Rows[i];
                if (row.category == StaticDataItemCategory.Blueprint && !string.IsNullOrEmpty(row.unlockTargetId))
                {
                    if (!_blueprintsByTarget.TryGetValue(row.unlockTargetId, out var list))
                    {
                        list = new List<StaticDataStageItemRow>();
                        _blueprintsByTarget.Add(row.unlockTargetId, list);
                    }
                    list.Add(row);
                }
            }

            foreach (var pair in _blueprintsByTarget)
            {
                pair.Value.Sort((a, b) => a.unlockTargetLevel.CompareTo(b.unlockTargetLevel));
            }
        }

        public bool HasMainProduct(string itemId)
        {
            return TryGet(itemId, out var row) && row.HasMainProduct;
        }

        public string GetMainProductId(string itemId)
        {
            if (TryGet(itemId, out var row) && row.HasMainProduct)
                return row.mainProductItemId;
            return itemId;
        }

        public bool HasByproducts(string itemId)
        {
            return TryGet(itemId, out var row) && row.HasByproducts;
        }

        public StaticDataByproductEntry[] GetByproducts(string itemId)
        {
            return TryGet(itemId, out var row) ? row.GetByproducts() : Array.Empty<StaticDataByproductEntry>();
        }

        public string RollByproduct(string itemId)
        {
            return TryGet(itemId, out var row) ? row.RollByproduct() : null;
        }

        public IReadOnlyList<StaticDataStageItemRow> GetBlueprintsFor(string unlockTargetId)
        {
            if (!string.IsNullOrEmpty(unlockTargetId) && _blueprintsByTarget.TryGetValue(unlockTargetId, out var list))
                return list;
            return Array.Empty<StaticDataStageItemRow>();
        }

        public StaticDataStageItemRow GetNextBlueprintFor(string unlockTargetId, int currentLevel)
        {
            var list = GetBlueprintsFor(unlockTargetId);
            int targetLevel = currentLevel + 1;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].unlockTargetLevel == targetLevel)
                    return list[i];
            }
            return null;
        }

        public List<StaticDataStageItemRow> GetByCategory(StaticDataItemCategory category)
        {
            var list = new List<StaticDataStageItemRow>();
            for (int i = 0; i < Rows.Count; i++)
            {
                if (Rows[i].category == category)
                    list.Add(Rows[i]);
            }
            return list;
        }
    }

    /// <summary>
    /// 關卡配方表容器（對應 StageRecipe.json）：以 recipeId 查詢生產消耗、產出與作業時間
    /// </summary>
    public sealed class StaticDataStageRecipeTable : StaticDataTable<StaticDataStageRecipeRow>
    {
        public static readonly StaticDataStageRecipeTable Empty = new StaticDataStageRecipeTable(string.Empty, Array.Empty<StaticDataStageRecipeRow>());

        public StaticDataStageRecipeTable(string version, IEnumerable<StaticDataStageRecipeRow> rows)
            : base(StaticDataTableNames.StageRecipe, version, rows, r => r.recipeId) { }
    }

    /// <summary>
    /// 關卡設計表容器（對應 StageDesign.json）：以 stageId 查詢關卡星球配置、初始資源、開放建築與通關條件
    /// </summary>
    public sealed class StaticDataStageDesignTable : StaticDataTable<StaticDataStageDesignRow>
    {
        public static readonly StaticDataStageDesignTable Empty = new StaticDataStageDesignTable(string.Empty, Array.Empty<StaticDataStageDesignRow>());

        public StaticDataStageDesignTable(string version, IEnumerable<StaticDataStageDesignRow> rows)
            : base(StaticDataTableNames.StageDesign, version, rows, r => r.stageId) { }
    }

    /// <summary>
    /// 家園建築主表容器（對應 HomeBuilding.json）：以 homeBuildingId 查詢布置圖層、額度上限與研究消耗
    /// </summary>
    public sealed class StaticDataHomeBuildingTable : StaticDataTable<StaticDataHomeBuildingRow>
    {
        public static readonly StaticDataHomeBuildingTable Empty = new StaticDataHomeBuildingTable(string.Empty, Array.Empty<StaticDataHomeBuildingRow>());

        public StaticDataHomeBuildingTable(string version, IEnumerable<StaticDataHomeBuildingRow> rows)
            : base(StaticDataTableNames.HomeBuilding, version, rows, r => r.homeBuildingId) { }
    }

    /// <summary>
    /// 家園建築等級表容器（對應 HomeBuildingLevel.json）：以 (homeBuildingId, level) 查詢各等級升級消耗、功能參數與開放家園配方
    /// </summary>
    public sealed class StaticDataHomeBuildingLevelTable : StaticDataGroupedTable<StaticDataHomeBuildingLevelRow, int>
    {
        public static readonly StaticDataHomeBuildingLevelTable Empty = new StaticDataHomeBuildingLevelTable(string.Empty, Array.Empty<StaticDataHomeBuildingLevelRow>());

        public StaticDataHomeBuildingLevelTable(string version, IEnumerable<StaticDataHomeBuildingLevelRow> rows)
            : base(StaticDataTableNames.HomeBuildingLevel, version, rows, r => r.homeBuildingId, r => r.level) { }

        public int GetMaxLevel(string homeBuildingId)
        {
            var group = GetGroup(homeBuildingId);
            return group.Count > 0 ? group[group.Count - 1].level : 0;
        }
    }

    /// <summary>
    /// 家園物品表容器（對應 HomeItem.json）：以 itemId 查詢家園材料、輔助道具、造型與商店售價
    /// </summary>
    public sealed class StaticDataHomeItemTable : StaticDataTable<StaticDataHomeItemRow>
    {
        public static readonly StaticDataHomeItemTable Empty = new StaticDataHomeItemTable(string.Empty, Array.Empty<StaticDataHomeItemRow>());

        public StaticDataHomeItemTable(string version, IEnumerable<StaticDataHomeItemRow> rows)
            : base(StaticDataTableNames.HomeItem, version, rows, r => r.itemId) { }
    }

    /// <summary>
    /// 家園配方表容器（對應 HomeRecipe.json）：以 homeRecipeId 查詢離線產出與手動合成配方
    /// </summary>
    public sealed class StaticDataHomeRecipeTable : StaticDataTable<StaticDataHomeRecipeRow>
    {
        public static readonly StaticDataHomeRecipeTable Empty = new StaticDataHomeRecipeTable(string.Empty, Array.Empty<StaticDataHomeRecipeRow>());

        public StaticDataHomeRecipeTable(string version, IEnumerable<StaticDataHomeRecipeRow> rows)
            : base(StaticDataTableNames.HomeRecipe, version, rows, r => r.homeRecipeId) { }
    }

    /// <summary>
    /// 角色與 NPC 資料表容器（對應 Npc.json）：以 charId 查詢外觀模板、互動對話、氣泡台詞與交易設定
    /// </summary>
    public sealed class StaticDataNpcTable : StaticDataTable<StaticDataNpcRow>
    {
        public static readonly StaticDataNpcTable Empty = new StaticDataNpcTable(string.Empty, Array.Empty<StaticDataNpcRow>());

        public StaticDataNpcTable(string version, IEnumerable<StaticDataNpcRow> rows)
            : base(StaticDataTableNames.Npc, version, rows, r => r.charId) { }
    }

    /// <summary>
    /// 駐點星球表容器（對應 StationPlanet.json）：以 stationPlanetId 查詢附屬關卡、駐點 NPC 與場景資源設定
    /// </summary>
    public sealed class StaticDataStationPlanetTable : StaticDataTable<StaticDataStationPlanetRow>
    {
        public static readonly StaticDataStationPlanetTable Empty = new StaticDataStationPlanetTable(string.Empty, Array.Empty<StaticDataStationPlanetRow>());

        public StaticDataStationPlanetTable(string version, IEnumerable<StaticDataStationPlanetRow> rows)
            : base(StaticDataTableNames.StationPlanet, version, rows, r => r.stationPlanetId) { }
    }

    /// <summary>
    /// 任務星球表容器（對應 MissionPlanet.json）：以 missionPlanetId 查詢輪替組別、隨機生成池與分級獎勵設定
    /// </summary>
    public sealed class StaticDataMissionPlanetTable : StaticDataTable<StaticDataMissionPlanetRow>
    {
        public static readonly StaticDataMissionPlanetTable Empty = new StaticDataMissionPlanetTable(string.Empty, Array.Empty<StaticDataMissionPlanetRow>());

        public StaticDataMissionPlanetTable(string version, IEnumerable<StaticDataMissionPlanetRow> rows)
            : base(StaticDataTableNames.MissionPlanet, version, rows, r => r.missionPlanetId) { }
    }

    /// <summary>
    /// 對話與漫畫劇情表容器（對應 Dialogue.json）：依 storyId 分組並按 stepOrder 排序演出步驟，亦支援以 dialogueId 單筆查詢
    /// </summary>
    public sealed class StaticDataDialogueTable : StaticDataGroupedTable<StaticDataDialogueRow, int>
    {
        public static readonly StaticDataDialogueTable Empty = new StaticDataDialogueTable(string.Empty, Array.Empty<StaticDataDialogueRow>());

        private readonly Dictionary<string, StaticDataDialogueRow> _byDialogueId = new Dictionary<string, StaticDataDialogueRow>(StringComparer.Ordinal);

        public StaticDataDialogueTable(string version, IEnumerable<StaticDataDialogueRow> rows)
            : base(StaticDataTableNames.Dialogue, version, rows, r => r.storyId, r => r.stepOrder)
        {
            for (int i = 0; i < Rows.Count; i++)
            {
                var r = Rows[i];
                if (!string.IsNullOrEmpty(r.dialogueId))
                    _byDialogueId[r.dialogueId] = r;
            }
        }

        public bool TryGetByDialogueId(string dialogueId, out StaticDataDialogueRow row)
        {
            if (string.IsNullOrEmpty(dialogueId))
            {
                row = null;
                return false;
            }
            return _byDialogueId.TryGetValue(dialogueId, out row);
        }

        public IReadOnlyList<StaticDataDialogueRow> GetStorySteps(string storyId)
        {
            return GetGroup(storyId);
        }
    }
}
