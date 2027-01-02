using System;

namespace PlantPlanet.StaticData
{
    /// <summary>
    /// 靜態資料平行陣列輔助工具：將試算表中的 *ItemIds 與 *Counts 平行陣列組裝為成對結構陣列
    /// </summary>
    public static class StaticDataParallelArrayHelper
    {
        public static StaticDataItemCountPair[] ZipItemCounts(string[] itemIds, int[] counts)
        {
            if (itemIds == null || itemIds.Length == 0)
                return Array.Empty<StaticDataItemCountPair>();

            int len = counts != null ? Math.Min(itemIds.Length, counts.Length) : itemIds.Length;
            var result = new StaticDataItemCountPair[len];
            for (int i = 0; i < len; i++)
            {
                int c = (counts != null && i < counts.Length) ? counts[i] : 0;
                result[i] = new StaticDataItemCountPair(itemIds[i], c);
            }
            return result;
        }
    }

    /// <summary>
    /// 關卡建築資料列擴充方法（partial 延伸自自動產生的 StaticDataStageBuildingRow.g.cs）
    /// </summary>
    public partial class StaticDataStageBuildingRow
    {
        public bool CanBuildOn(StaticDataTerrainType terrain)
        {
            if (buildableTerrains == null || buildableTerrains.Length == 0)
                return false;

            for (int i = 0; i < buildableTerrains.Length; i++)
            {
                if (buildableTerrains[i] == StaticDataTerrainType.All || buildableTerrains[i] == terrain)
                    return true;
            }
            return false;
        }
    }

    /// <summary>
    /// 關卡建築等級資料列擴充方法（partial 延伸自自動產生的 StaticDataStageBuildingLevelRow.g.cs）
    /// </summary>
    public partial class StaticDataStageBuildingLevelRow
    {
        public StaticDataItemCountPair[] GetCosts() => StaticDataParallelArrayHelper.ZipItemCounts(costItemIds, costCounts);
    }

    /// <summary>
    /// 關卡物品資料列擴充方法（partial 延伸自自動產生的 StaticDataStageItemRow.g.cs），封裝主產物、副產品機率抽樣與藍圖研發消耗
    /// </summary>
    public partial class StaticDataStageItemRow
    {
        public bool HasMainProduct => !string.IsNullOrEmpty(mainProductItemId);

        public bool HasByproducts => byproductItemIds != null && byproductItemIds.Length > 0;

        public StaticDataByproductEntry[] GetByproducts()
        {
            if (byproductItemIds == null || byproductItemIds.Length == 0)
                return Array.Empty<StaticDataByproductEntry>();

            int len = byproductRates != null
                ? Math.Min(byproductItemIds.Length, byproductRates.Length)
                : byproductItemIds.Length;

            var result = new StaticDataByproductEntry[len];
            for (int i = 0; i < len; i++)
            {
                float rate = (byproductRates != null && i < byproductRates.Length) ? byproductRates[i] : 0f;
                result[i] = new StaticDataByproductEntry(byproductItemIds[i], rate);
            }
            return result;
        }

        public StaticDataItemCountPair[] GetResearchCosts() => StaticDataParallelArrayHelper.ZipItemCounts(researchCostItemIds, researchCostCounts);

        /// <summary>
        /// 依副產品機率(%)加權隨機抽出一項副產品物品 ID
        /// </summary>
        public string RollByproduct()
        {
            var entries = GetByproducts();
            if (entries.Length == 0)
                return null;

            float totalRate = 0f;
            for (int i = 0; i < entries.Length; i++)
                totalRate += entries[i].rate;

            float maxRoll = totalRate > 0f ? totalRate : 100f;
            float roll = UnityEngine.Random.Range(0f, maxRoll);
            float acc = 0f;

            for (int i = 0; i < entries.Length; i++)
            {
                acc += entries[i].rate;
                if (roll <= acc)
                    return entries[i].itemId;
            }

            return entries[entries.Length - 1].itemId;
        }
    }

    /// <summary>
    /// 關卡配方資料列擴充方法（partial 延伸自自動產生的 StaticDataStageRecipeRow.g.cs），提供輸入/輸出成對陣列與同產線簽章比對
    /// </summary>
    public partial class StaticDataStageRecipeRow
    {
        public StaticDataItemCountPair[] GetInputs() => StaticDataParallelArrayHelper.ZipItemCounts(inputItemIds, inputCounts);

        public StaticDataItemCountPair[] GetOutputs() => StaticDataParallelArrayHelper.ZipItemCounts(outputItemIds, outputCounts);

        public string GetMainOutputItemId()
        {
            return outputItemIds != null && outputItemIds.Length > 0 ? outputItemIds[0] : string.Empty;
        }

        /// <summary>
        /// 判斷兩個配方是否為同一條產線（產出物品 ID 序列與消耗物品 ID 序列皆一致）
        /// </summary>
        public bool HasSameSignature(StaticDataStageRecipeRow other)
        {
            if (other == null) return false;
            return SequenceEquals(outputItemIds, other.outputItemIds) &&
                   SequenceEquals(inputItemIds, other.inputItemIds);
        }

        private static bool SequenceEquals(string[] a, string[] b)
        {
            int lenA = a?.Length ?? 0;
            int lenB = b?.Length ?? 0;
            if (lenA != lenB) return false;
            for (int i = 0; i < lenA; i++)
            {
                if (!string.Equals(a[i], b[i], StringComparison.Ordinal))
                    return false;
            }
            return true;
        }
    }

    /// <summary>
    /// 關卡設計資料列擴充方法（partial 延伸自自動產生的 StaticDataStageDesignRow.g.cs）
    /// </summary>
    public partial class StaticDataStageDesignRow
    {
        public StaticDataItemCountPair[] GetInitWarehouseItems() => StaticDataParallelArrayHelper.ZipItemCounts(initWarehouseItemIds, initWarehouseCounts);

        public StaticDataItemCountPair[] GetFirstClearRewards() => StaticDataParallelArrayHelper.ZipItemCounts(firstClearRewardIds, firstClearRewardCounts);
    }

    /// <summary>
    /// 家園建築資料列擴充方法（partial 延伸自自動產生的 StaticDataHomeBuildingRow.g.cs）
    /// </summary>
    public partial class StaticDataHomeBuildingRow
    {
        public StaticDataItemCountPair[] GetResearchCosts() => StaticDataParallelArrayHelper.ZipItemCounts(researchCostItemIds, researchCostCounts);
    }

    /// <summary>
    /// 家園建築等級資料列擴充方法（partial 延伸自自動產生的 StaticDataHomeBuildingLevelRow.g.cs）
    /// </summary>
    public partial class StaticDataHomeBuildingLevelRow
    {
        public StaticDataItemCountPair[] GetUpgradeCosts() => StaticDataParallelArrayHelper.ZipItemCounts(upgradeCostItemIds, upgradeCostCounts);
    }

    /// <summary>
    /// 家園配方資料列擴充方法（partial 延伸自自動產生的 StaticDataHomeRecipeRow.g.cs）
    /// </summary>
    public partial class StaticDataHomeRecipeRow
    {
        public StaticDataItemCountPair[] GetInputs() => StaticDataParallelArrayHelper.ZipItemCounts(inputItemIds, inputCounts);

        public StaticDataItemCountPair[] GetOutputs() => StaticDataParallelArrayHelper.ZipItemCounts(outputItemIds, outputCounts);
    }
}
