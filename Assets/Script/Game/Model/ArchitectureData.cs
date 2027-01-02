using System;
using System.Collections.Generic;
using System.Linq;
using PlantPlanet.StaticData;
using PlantPlanet.User;
using UnityEngine;

namespace PlantPlanet.Game
{
    public interface IArchitectureData
    {
        PieceLandData LandData { get; set; }

        /// <summary>
        /// 建築字串 ID（對應 StaticDataStageBuildingRow.buildingId）
        /// </summary>
        string Kind { get; set; }

        /// <summary>
        /// 建築等級
        /// </summary>
        byte Level { get; set; }
    }

    /// <summary>
    /// 場上建築執行期資料模型基底
    /// </summary>
    public abstract class ArchitectureData : IArchitectureData
    {
        public PieceLandData LandData { get { return landData; } set { landData = value; } }
        protected PieceLandData landData;

        public string Kind { get { return kind; } set { kind = value ?? string.Empty; } }
        protected string kind = string.Empty;

        public byte Level { get { return level; } set { level = value; } }
        protected byte level = 0;
    }

    /// <summary>
    /// 帶本地倉庫的建築資料基底（管理工人派駐、物品鎖定與搬運預約）
    /// </summary>
    public abstract class InventoryArchitectureData : ArchitectureData
    {
        public abstract Inventory Inventory { get; }

        public virtual Dictionary<string, int> InventoryQuantity => Inventory.InventoryQuantity;

        public List<WorkerStateData> workerDataList = new List<WorkerStateData>();

        public readonly object _lock = new object();

        public Dictionary<string, StoreCell.StoreCellData> ingredientStateList = new Dictionary<string, StoreCell.StoreCellData>(StringComparer.Ordinal);

        public void Init()
        {
            ingredientStateList = ConvertStoreCellData();
        }

        public void SetLockIngredientAtAll(bool _switch)
        {
            var ingreds = ingredientStateList.Select(v => v.Key).ToArray();
            for (int i = 0; i < ingreds.Length; i++)
            {
                var ingredKind = ingreds[i];
                var data = ingredientStateList[ingredKind];
                data.isLock = _switch;
                ingredientStateList[ingredKind] = data;
            }
        }

        public void SetTransportedIngredientAtAll(bool _switch)
        {
            var ingreds = ingredientStateList.Select(v => v.Key).ToArray();
            for (int i = 0; i < ingreds.Length; i++)
            {
                var ingredKind = ingreds[i];
                var data = ingredientStateList[ingredKind];
                data.canTransport = _switch;
                ingredientStateList[ingredKind] = data;
            }
        }

        public void SetIngredientLockState(string itemId, bool _switch)
        {
            if (string.IsNullOrEmpty(itemId)) return;
            if (ingredientStateList.ContainsKey(itemId))
            {
                var newVal = ingredientStateList[itemId];
                newVal.isLock = _switch;
                ingredientStateList[itemId] = newVal;
            }
            else
            {
                ingredientStateList.Add(itemId, new StoreCell.StoreCellData
                {
                    kind = itemId,
                    isLock = _switch,
                    canTransport = true
                });
            }
        }

        public void SetIngredientTransportState(string itemId, bool _switch)
        {
            if (string.IsNullOrEmpty(itemId)) return;
            if (ingredientStateList.ContainsKey(itemId))
            {
                var newVal = ingredientStateList[itemId];
                newVal.canTransport = _switch;
                ingredientStateList[itemId] = newVal;
            }
            else
            {
                ingredientStateList.Add(itemId, new StoreCell.StoreCellData
                {
                    kind = itemId,
                    isLock = true,
                    canTransport = _switch
                });
            }
        }

        private Dictionary<string, StoreCell.StoreCellData> ConvertStoreCellData()
        {
            var list = new Dictionary<string, StoreCell.StoreCellData>(StringComparer.Ordinal);
            var ingreds = StaticDataStageQuery.GetAllUsedIngredients(kind);
            for (int i = 0; i < ingreds.Count; i++)
            {
                list[ingreds[i]] = new StoreCell.StoreCellData { kind = ingreds[i] };
            }
            return list;
        }

        public IngredientEnough JudgeIngredientReverseState(string itemId, int catchCount)
        {
            if (string.IsNullOrEmpty(itemId)) return IngredientEnough.UnEnough;
            var stock = GetRemainInventoryInStock();
            if (stock.TryGetValue(itemId, out int count))
            {
                return count >= catchCount
                    ? IngredientEnough.Enough
                    : IngredientEnough.UnEnoughButHaveIngredient;
            }
            return IngredientEnough.UnEnough;
        }

        private Dictionary<string, int> GetRemainInventoryInStock()
        {
            var remainInventory = new Dictionary<string, int>(Inventory.InventoryQuantity, StringComparer.Ordinal);
            var _workerDataList = MainGameManager.workerDataList;

            for (int i = 0; i < _workerDataList.Count; i++)
            {
                var workerData = _workerDataList[i];
                if (workerData.tarLandData == landData)
                {
                    var vac = workerData.curVac;
                    if (vac.count <= 0 || string.IsNullOrEmpty(vac.kind)) continue;

                    if (remainInventory.TryGetValue(vac.kind, out int existing) && existing >= vac.count)
                        remainInventory[vac.kind] = existing - vac.count;
                    else
                        Debug.LogWarning(
                            "資料庫與實際數據發生錯誤 " + kind +
                            "剩餘庫存=>" + existing +
                            "扣除庫存=>" + vac.count);
                }
            }

            return remainInventory;
        }

        public enum IngredientEnough
        {
            Enough,
            UnEnoughButHaveIngredient,
            UnEnough,
        }
    }

    /// <summary>
    /// 提升型建築返回效果的結果
    /// </summary>
    public struct EffectAdditionValue
    {
        public bool global;
        public ArchitectureType addType;
        public float value;
    }
}
