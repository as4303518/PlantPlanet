using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using PlantPlanet.Expansion;
using PlantPlanet.StaticData;
using PlantPlanet.User;
using Unity.VisualScripting;
using UnityEngine;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 執行期特殊建築 ID 常數（非靜態表建築之狀態標記，如建造中建築）
    /// </summary>
    public static class BuildingSpecialIds
    {
        public const string None = "";
        public const string BuildingConstruction = "BuildingConstruction";
    }

    /// <summary>
    /// 建築功能大類枚舉（供執行期場景生成、UI 頁籤與效果系統分類使用）
    /// </summary>
    public enum ArchitectureType
    {
        None,
        Production,
        Fabrication,
        Consume,
        Store,
        ImproveMorale,
        ImproveProduct,
        ImproveSpeed,
        Decorate,
        Sale,
    }

    /// <summary>
    /// 效果加成作用範圍樣式（供升級彈窗顯示用）
    /// </summary>
    public enum EffectAdditionStyle
    {
        None,
        Global,
        CurrentPlanet,
        GlobalArchType,
        CurrentPlanetArchType,
        GlobalLand,
        CurrentPlanetLand,
    }

    /// <summary>
    /// 建築單一等級的建造／升級消耗與開放配方資料結構（執行期由新版靜態資料表動態組裝）
    /// </summary>
    [Serializable]
    public struct ConsumeCondition
    {
        /// <summary>
        /// 建造時間（秒）
        /// </summary>
        public float buildTime;

        /// <summary>
        /// 建造或升級消耗清單
        /// </summary>
        public List<VolumeAndCount> levelUpConsume;

        /// <summary>
        /// 該等級開放的生產與消耗配方清單
        /// </summary>
        public List<ProductionAndConsumption> productionAndConsumptionList;

        /// <summary>
        /// 當前主倉庫存是否足以支付升級消耗
        /// </summary>
        public bool CanLevelUp => levelUpConsume == null || !levelUpConsume.Any(v => v.count > MUser.mUserData.GetIngredientCount(v.kind));

        /// <summary>
        /// 彙整此等級所有配方涉及的物品 ID
        /// </summary>
        public IEnumerable<string> TidyUseIngredientAtAll()
        {
            HashSet<string> list = new HashSet<string>(StringComparer.Ordinal);
            if (productionAndConsumptionList != null && productionAndConsumptionList.Count > 0)
            {
                for (int i = 0; i < productionAndConsumptionList.Count; i++)
                    list.AddRange(productionAndConsumptionList[i].TidyUseIngredientAtAll());
            }
            return list;
        }
    }

    /// <summary>
    /// 建築單一配方的產出、消耗與耗時執行期結構（由 StaticDataStageRecipeRow 轉換而來）
    /// </summary>
    [Serializable]
    public struct ProductionAndConsumption : IComparer<ProductionAndConsumption>, IComparable<ProductionAndConsumption>
    {
        public List<VolumeAndCount> productIngredient;
        public List<VolumeAndCount> consumeExchange;
        public float consumeTime;
        public StaticDataFabricateFrequency frequency;

        /// <summary>
        /// 取得此配方的主要產出物品 ID
        /// </summary>
        public string GetMainProductionProduct()
        {
            if (productIngredient == null || productIngredient.Count <= 0)
            {
                Debug.LogWarning("找不到生產主力產品=>" + JsonConvert.SerializeObject(this));
                return string.Empty;
            }
            return productIngredient[0].kind ?? string.Empty;
        }

        /// <summary>
        /// 取得主要顯示的產出或消耗物品 ID
        /// </summary>
        public string GetMainProduct()
        {
            if (consumeExchange != null && consumeExchange.Count > 0)
                return (productIngredient?.Count ?? 0) <= consumeExchange.Count
                    ? (productIngredient != null && productIngredient.Count > 0 ? productIngredient[0].kind : string.Empty)
                    : consumeExchange[0].kind;
            return productIngredient != null && productIngredient.Count > 0 ? productIngredient[0].kind : string.Empty;
        }

        /// <summary>
        /// 彙整本配方涉及的所有產出與消耗物品 ID
        /// </summary>
        public IEnumerable<string> TidyUseIngredientAtAll()
        {
            HashSet<string> list = new HashSet<string>(StringComparer.Ordinal);
            if (productIngredient != null)
                list.AddRange(productIngredient.TidyUseIngredientAtAll());
            if (consumeExchange != null)
                list.AddRange(consumeExchange.TidyUseIngredientAtAll());
            return list;
        }

        public static bool operator ==(ProductionAndConsumption a, ProductionAndConsumption b)
        {
            if (a.productIngredient == null || b.productIngredient == null)
                return false;

            var proArrA = a.productIngredient.Select(v => v.kind).ToArray();
            var proArrB = b.productIngredient.Select(v => v.kind).ToArray();
            var conArrA = a.consumeExchange?.Select(v => v.kind).ToArray() ?? Array.Empty<string>();
            var conArrB = b.consumeExchange?.Select(v => v.kind).ToArray() ?? Array.Empty<string>();

            return proArrA.SequenceEqual(proArrB, StringComparer.Ordinal) &&
                   conArrA.SequenceEqual(conArrB, StringComparer.Ordinal);
        }

        public static bool operator !=(ProductionAndConsumption a, ProductionAndConsumption b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            return obj is ProductionAndConsumption other && this == other;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            if (productIngredient != null)
            {
                foreach (var item in productIngredient)
                    hash = hash * 31 + (item.kind != null ? StringComparer.Ordinal.GetHashCode(item.kind) : 0);
            }
            if (consumeExchange != null)
            {
                foreach (var item in consumeExchange)
                    hash = hash * 31 + (item.kind != null ? StringComparer.Ordinal.GetHashCode(item.kind) : 0);
            }
            return hash;
        }

        public int CompareTo(ProductionAndConsumption other)
        {
            if (this == other) return 0;
            return string.CompareOrdinal(GetMainProductionProduct(), other.GetMainProductionProduct());
        }

        public int Compare(ProductionAndConsumption a, ProductionAndConsumption b)
        {
            if (a == b) return 0;
            return string.CompareOrdinal(a.GetMainProductionProduct(), b.GetMainProductionProduct());
        }
    }

    /// <summary>
    /// 物品字串 ID 與數量配對結構（供建造消耗、配方與搬運預約使用）
    /// </summary>
    [Serializable]
    public struct VolumeAndCount
    {
        /// <summary>
        /// 物品字串 ID（對應 StaticDataStageItemRow.itemId）
        /// </summary>
        public string kind;

        /// <summary>
        /// 數量
        /// </summary>
        public int count;

        public VolumeAndCount(string itemId, int _count)
        {
            kind = itemId ?? string.Empty;
            count = _count;
        }
    }

    /// <summary>
    /// 副產品顯示與抽樣結構（執行期由 StaticDataStageItemRow 轉換）
    /// </summary>
    [Serializable]
    public struct ByProductIngredientData
    {
        public string mainIngredient;
        public ByProductRate[] kinds;
        public float time;

        public ByProductIngredientData(string _mainIngredient, ByProductRate[] _kinds, float _time)
        {
            mainIngredient = _mainIngredient ?? string.Empty;
            kinds = _kinds;
            time = _time;
        }

        /// <summary>
        /// 單一副產品項目與抽率(%)
        /// </summary>
        [Serializable]
        public struct ByProductRate
        {
            public string kind;
            public float rate;

            public ByProductRate(string itemId, float _rate)
            {
                kind = itemId ?? string.Empty;
                rate = _rate;
            }
        }
    }
}
