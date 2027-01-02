using System;
using System.Collections.Generic;
using System.Linq;
using PlantPlanet.Game;
using UnityEngine;

namespace PlantPlanet.StaticData
{
    /// <summary>
    /// 關卡靜態資料純字串 ID 查詢門面：封裝 StaticDataManager 跨表查詢（建築、等級、配方、物品、副產品與全域常數），不依賴任何舊靜態表
    /// </summary>
    public static class StaticDataStageQuery
    {
        public static bool HasStageBuilding(string buildingId)
        {
            return StaticDataManager.IsLoaded && StaticDataManager.StageBuildings.Contains(buildingId);
        }

        public static bool IsPlotProduction(string buildingId)
        {
            return StaticDataManager.StageBuildings.IsPlotProduction(buildingId);
        }

        /// <summary>
        /// 將新版 StaticDataStageBuildingRow 對應為現有場景／UI 使用之 ArchitectureType
        /// </summary>
        public static ArchitectureType GetArchitectureType(string buildingId)
        {
            if (string.IsNullOrEmpty(buildingId) ||
                string.Equals(buildingId, BuildingSpecialIds.BuildingConstruction, StringComparison.Ordinal))
            {
                return ArchitectureType.None;
            }

            if (StaticDataManager.StageBuildings.TryGet(buildingId, out var row))
                return MapToArchitectureType(row);

            return ArchitectureType.None;
        }

        public static ArchitectureType MapToArchitectureType(StaticDataStageBuildingRow row)
        {
            if (row == null) return ArchitectureType.None;

            switch (row.category)
            {
                case StaticDataBuildingCategory.House:
                    return ArchitectureType.Store;
                case StaticDataBuildingCategory.Production:
                    return ArchitectureType.Production;
                case StaticDataBuildingCategory.Consume:
                    return ArchitectureType.Consume;
                case StaticDataBuildingCategory.Effect:
                    return MapEffectTypeToArchitectureType(row.effectType);
                default:
                    return ArchitectureType.None;
            }
        }

        public static ArchitectureType MapEffectTypeToArchitectureType(StaticDataEffectType effectType)
        {
            switch (effectType)
            {
                case StaticDataEffectType.AddMorale:
                    return ArchitectureType.ImproveMorale;
                case StaticDataEffectType.ReduceMoraleDecay:
                    return ArchitectureType.ImproveSpeed;
                case StaticDataEffectType.ReduceStaminaDrain:
                    return ArchitectureType.ImproveProduct;
                default:
                    return ArchitectureType.ImproveMorale;
            }
        }

        public static bool CanBuildOn(string buildingId, TerrainKind landTerrain)
        {
            return StaticDataManager.StageBuildings.CanBuildOn(buildingId, ToTerrainType(landTerrain));
        }

        public static List<TerrainKind> GetBuildableTerrains(string buildingId)
        {
            var list = new List<TerrainKind>();
            if (StaticDataManager.StageBuildings.TryGet(buildingId, out var row) && row.buildableTerrains != null)
            {
                for (int i = 0; i < row.buildableTerrains.Length; i++)
                {
                    if (TryToTerrainKind(row.buildableTerrains[i], out var tk))
                        list.Add(tk);
                }
            }
            return list;
        }

        /// <summary>
        /// 查詢地形改造建築完工後的目標地形（若非地形改造建築回傳 false）
        /// </summary>
        public static bool TryGetBecomeTerrain(string buildingId, out TerrainKind targetTerrain)
        {
            if (StaticDataManager.StageBuildings.TryGet(buildingId, out var row) &&
                row.becomeTerrain != StaticDataTerrainType.None &&
                TryToTerrainKind(row.becomeTerrain, out targetTerrain))
            {
                return true;
            }

            targetTerrain = TerrainKind.None;
            return false;
        }

        public static float GetBuildTimeSec(string buildingId, int level)
        {
            return StaticDataManager.StageBuildings.GetBuildTimeSec(buildingId, level);
        }

        public static byte GetMaxLevel(string buildingId)
        {
            int maxLv = StaticDataManager.StageBuildingLevels.GetMaxLevel(buildingId);
            return (byte)Mathf.Clamp(maxLv, 1, 255);
        }

        public static byte GetMaxWorkers(string buildingId, int level)
        {
            int workers = StaticDataManager.StageBuildingLevels.GetMaxWorkers(buildingId, level);
            return (byte)Mathf.Clamp(workers, 0, 255);
        }

        public static List<VolumeAndCount> GetLevelCosts(string buildingId, int level)
        {
            var pairs = StaticDataManager.StageBuildingLevels.GetCosts(buildingId, level);
            return ToVolumeAndCounts(pairs);
        }

        public static ConsumeCondition GetConsumeCondition(string buildingId, int level)
        {
            var levelRecipes = StaticDataManager.StageBuildingLevels.GetLevelRecipes(
                buildingId, level, StaticDataManager.StageRecipes);

            return new ConsumeCondition
            {
                buildTime = GetBuildTimeSec(buildingId, level),
                levelUpConsume = GetLevelCosts(buildingId, level),
                productionAndConsumptionList = levelRecipes.Select(ToProductionAndConsumption).ToList()
            };
        }

        public static List<ProductionAndConsumption> GetCumulativeProductionList(string buildingId, int level)
        {
            var recipes = StaticDataManager.StageBuildingLevels.GetCumulativeRecipes(
                buildingId, level, StaticDataManager.StageRecipes);
            var result = new List<ProductionAndConsumption>(recipes.Count);
            for (int i = 0; i < recipes.Count; i++)
                result.Add(ToProductionAndConsumption(recipes[i]));
            return result;
        }

        public static List<string> GetAllUsedIngredients(string buildingId)
        {
            var set = new HashSet<string>(StringComparer.Ordinal);
            var levels = StaticDataManager.StageBuildingLevels.GetGroup(buildingId);
            for (int i = 0; i < levels.Count; i++)
            {
                var recIds = levels[i].recipeIds;
                if (recIds == null) continue;
                for (int r = 0; r < recIds.Length; r++)
                {
                    if (!StaticDataManager.StageRecipes.TryGet(recIds[r], out var recipe)) continue;
                    AddIds(set, recipe.outputItemIds);
                    AddIds(set, recipe.inputItemIds);
                }
            }
            return set.ToList();
        }

        public static string[] GetProducedIngredientsPreview(string buildingId, int maxCount = 3)
        {
            var list = new List<string>(maxCount);
            var levels = StaticDataManager.StageBuildingLevels.GetGroup(buildingId);
            for (int i = 0; i < levels.Count; i++)
            {
                var recIds = levels[i].recipeIds;
                if (recIds == null) continue;
                for (int r = 0; r < recIds.Length; r++)
                {
                    if (!StaticDataManager.StageRecipes.TryGet(recIds[r], out var recipe)) continue;
                    if (recipe.outputItemIds == null) continue;
                    for (int o = 0; o < recipe.outputItemIds.Length; o++)
                    {
                        var itemId = recipe.outputItemIds[o];
                        if (!string.IsNullOrEmpty(itemId) && !list.Contains(itemId))
                        {
                            list.Add(itemId);
                            if (list.Count >= maxCount)
                                return list.ToArray();
                        }
                    }
                }
            }
            return list.ToArray();
        }

        public static List<(ArchitectureType, string)> GetBuildingIngredientFunctions(string buildingId)
        {
            var ingreds = new HashSet<(ArchitectureType, string)>();
            if (StaticDataManager.StageBuildings.TryGet(buildingId, out var row))
            {
                if (row.category == StaticDataBuildingCategory.Production)
                {
                    var levels = StaticDataManager.StageBuildingLevels.GetGroup(buildingId);
                    for (int i = 0; i < levels.Count; i++)
                    {
                        var recIds = levels[i].recipeIds;
                        if (recIds == null) continue;
                        for (int r = 0; r < recIds.Length; r++)
                        {
                            if (!StaticDataManager.StageRecipes.TryGet(recIds[r], out var recipe)) continue;
                            if (recipe.outputItemIds != null)
                            {
                                for (int o = 0; o < recipe.outputItemIds.Length; o++)
                                    if (!string.IsNullOrEmpty(recipe.outputItemIds[o]))
                                        ingreds.Add((ArchitectureType.Production, recipe.outputItemIds[o]));
                            }
                            if (recipe.inputItemIds != null)
                            {
                                for (int inp = 0; inp < recipe.inputItemIds.Length; inp++)
                                    if (!string.IsNullOrEmpty(recipe.inputItemIds[inp]))
                                        ingreds.Add((ArchitectureType.Consume, recipe.inputItemIds[inp]));
                            }
                        }
                    }
                }
                else
                {
                    ingreds.Add((MapToArchitectureType(row), string.Empty));
                }
            }

            var list = ingreds.ToList();
            list.Sort((v1, v2) => v1.Item1 == ArchitectureType.Consume ? 1 : -1);
            return list;
        }

        /// <summary>
        /// 查詢效果建築於指定等級的增益類型、數值與說明
        /// </summary>
        public static bool TryGetEffectInfo(
            string buildingId,
            int level,
            out StaticDataEffectType effectType,
            out float effectValue,
            out string description)
        {
            if (StaticDataManager.StageBuildings.TryGet(buildingId, out var row) &&
                row.category == StaticDataBuildingCategory.Effect &&
                row.effectType != StaticDataEffectType.None)
            {
                effectType = row.effectType;
                effectValue = StaticDataManager.StageBuildingLevels.GetEffectValue(buildingId, level);
                description = row.description;
                return true;
            }

            effectType = StaticDataEffectType.None;
            effectValue = 0f;
            description = string.Empty;
            return false;
        }

        public static bool HasByproducts(string itemId)
        {
            return StaticDataManager.StageItems.HasByproducts(itemId);
        }

        public static float GetByproductIntervalSec(string itemId)
        {
            return StaticDataManager.StageItems.TryGet(itemId, out var row) ? row.byproductIntervalSec : 0f;
        }

        /// <summary>
        /// 決定物品實際入庫 ID（例如 Chicken -> ChickenMeat, Cow -> Beef, Pig -> Pork, Duck -> DuckMeat, Sheep -> Mutton）
        /// </summary>
        public static string ResolveStorageItemId(string itemId)
        {
            if (string.IsNullOrEmpty(itemId)) return string.Empty;
            return StaticDataManager.StageItems.GetMainProductId(itemId);
        }

        public static string RollByproductId(string itemId)
        {
            return StaticDataManager.StageItems.RollByproduct(itemId) ?? string.Empty;
        }

        public static ByProductIngredientData GetByproductData(string itemId)
        {
            if (StaticDataManager.StageItems.TryGet(itemId, out var row))
            {
                string mainId = row.HasMainProduct ? row.mainProductItemId : itemId;
                var entries = row.GetByproducts();
                var rates = new ByProductIngredientData.ByProductRate[entries.Length];
                for (int i = 0; i < entries.Length; i++)
                    rates[i] = new ByProductIngredientData.ByProductRate(entries[i].itemId, entries[i].rate);

                return new ByProductIngredientData(
                    mainId,
                    rates.Length > 0 ? rates : null,
                    row.byproductIntervalSec);
            }

            return default;
        }

        public static int GetPlotSlotsPerWorker()
        {
            return StaticDataManager.IsLoaded && StaticDataManager.Config.PlotSlotsPerWorker > 0
                ? StaticDataManager.Config.PlotSlotsPerWorker
                : 2;
        }

        public static int GetStageMainWarehouseCap()
        {
            return StaticDataManager.IsLoaded && StaticDataManager.Config.StageMainWarehouseMaxPerItem > 0
                ? StaticDataManager.Config.StageMainWarehouseMaxPerItem
                : 9999999;
        }

        public static int GetMaxStagePopulation()
        {
            return StaticDataManager.IsLoaded && StaticDataManager.Config.MaxStagePopulation > 0
                ? StaticDataManager.Config.MaxStagePopulation
                : 37;
        }

        public static ProductionAndConsumption ToProductionAndConsumption(StaticDataStageRecipeRow recipe)
        {
            var inputs = ToVolumeAndCounts(recipe.GetInputs());
            var outputs = ToVolumeAndCounts(recipe.GetOutputs());

            return new ProductionAndConsumption
            {
                productIngredient = outputs,
                consumeExchange = inputs.Count > 0 ? inputs : null,
                consumeTime = recipe.produceTimeSec,
                frequency = recipe.frequency
            };
        }

        public static List<VolumeAndCount> ToVolumeAndCounts(StaticDataItemCountPair[] pairs)
        {
            var list = new List<VolumeAndCount>(pairs?.Length ?? 0);
            if (pairs == null) return list;

            for (int i = 0; i < pairs.Length; i++)
            {
                if (!string.IsNullOrEmpty(pairs[i].itemId))
                    list.Add(new VolumeAndCount(pairs[i].itemId, pairs[i].count));
            }
            return list;
        }

        private static void AddIds(HashSet<string> set, string[] ids)
        {
            if (ids == null) return;
            for (int i = 0; i < ids.Length; i++)
            {
                if (!string.IsNullOrEmpty(ids[i]))
                    set.Add(ids[i]);
            }
        }

        public static StaticDataTerrainType ToTerrainType(TerrainKind terrain)
        {
            return Enum.TryParse(terrain.ToString(), ignoreCase: true, out StaticDataTerrainType parsed)
                ? parsed
                : StaticDataTerrainType.None;
        }

        public static bool TryToTerrainKind(StaticDataTerrainType terrain, out TerrainKind kind)
        {
            if (Enum.TryParse(terrain.ToString(), ignoreCase: true, out kind))
                return true;
            kind = TerrainKind.None;
            return false;
        }
    }
}
