using System.Collections.Generic;
using System.Linq;
using PlantPlanet.User;
using UnityEngine;

namespace PlantPlanet.Game
{
    public interface IArchitectureData
    {
        PieceLandData LandData { get; set; }

        /// <summary>
        /// 個別建築種類
        /// </summary>
        ArchitectureKind Kind { get; set; }

        /// <summary>
        /// 建築等級
        /// </summary>
        byte Level { get; set; }
    }

    public abstract class ArchitectureData : IArchitectureData
    {
        /// <summary>
        /// 所屬土地資料
        /// </summary>
        public PieceLandData LandData { get { return landData; } set { landData = value; } }
        protected PieceLandData landData;

        /// <summary>
        /// 個別建築種類
        /// </summary>
        public ArchitectureKind Kind { get { return kind; } set { kind = value; } }
        protected ArchitectureKind kind;

        /// <summary>
        /// 等級
        /// </summary>
        public byte Level { get { return level; } set { level = value; } }
        protected byte level = 0;
    }

    /// <summary>
    /// 帶倉庫的建築資料基底
    /// </summary>
    public abstract class InventoryArchitectureData : ArchitectureData
    {
        /// <summary>
        /// 倉庫系統
        /// </summary>
        public abstract Inventory Inventory { get; }

        public virtual Dictionary<IngredientKind, int> InventoryQuantity => Inventory.InventoryQuantity;

        /// <summary>
        /// 普通生產紀錄哪些人在甚麼崗位 ex: {2 4 4 }兩個人在排序4的崗位
        /// 農莊與農場 紀錄正在生產幾號商品 ex: 田地{2 4 4} 假如一個2是小麥，4是番茄，那就是一個小麥跟兩個番茄
        /// </summary>
        public List<WorkerStateData> workerDataList = new List<WorkerStateData>();

        /// <summary>
        /// 倉庫上鎖
        /// </summary>
        public readonly object _lock = new object();

        /// <summary>
        /// 道具狀態
        /// </summary>
        public Dictionary<IngredientKind, StoreCell.StoreCellData> ingredientStateList = new Dictionary<IngredientKind, StoreCell.StoreCellData>();

        /// <summary>
        /// 初始化
        /// </summary>
        public void Init()
        {
            ingredientStateList = ConvertStoreCellData();
        }

        /// <summary>
        /// 統一設定所有材料儲存在這棟建築物品的bool
        /// </summary>
        public void SetLockIngredientAtAll(bool _switch)
        {
            var ingreds = ingredientStateList.Select(v => v.Key).ToArray();

            for (int i = 0; i < ingredientStateList.Count; i++)
            {
                var ingredKind = ingreds[i];
                var data = ingredientStateList[ingredKind];
                data.isLock = _switch;
                ingredientStateList[ingredKind] = data;
            }
        }

        /// <summary>
        /// 統一設定所有材料是否運輸這棟建築物品的bool
        /// </summary>
        public void SetTransportedIngredientAtAll(bool _switch)
        {
            var ingreds = ingredientStateList.Select(v => v.Key).ToArray();

            for (int i = 0; i < ingredientStateList.Count; i++)
            {
                var ingredKind = ingreds[i];
                var data = ingredientStateList[ingredKind];
                data.canTransport = _switch;
                ingredientStateList[ingredKind] = data;
            }
        }

        /// <summary>
        /// 設置材料狀態(鎖住移出或不鎖住)
        /// </summary>
        public void SetIngredientLockState(IngredientKind kind, bool _switch)
        {
            if (ingredientStateList.ContainsKey(kind))
            {
                var newVal = ingredientStateList[kind];
                newVal.isLock = _switch;
                ingredientStateList[kind] = newVal;
            }
            else
            {
                ingredientStateList.Add(kind,
                    new StoreCell.StoreCellData()
                    {
                        kind = kind,
                        isLock = _switch,
                        canTransport = true
                    });
            }
        }

        /// <summary>
        /// 設置材料狀態(可否運輸)
        /// </summary>
        public void SetIngredientTransportState(IngredientKind kind, bool _switch)
        {
            if (ingredientStateList.ContainsKey(kind))
            {
                var newVal = ingredientStateList[kind];
                newVal.canTransport = _switch;
                ingredientStateList[kind] = newVal;
            }
            else
            {
                ingredientStateList.Add(kind,
                    new StoreCell.StoreCellData()
                    {
                        kind = kind,
                        isLock = true,
                        canTransport = _switch
                    });
            }
        }

        /// <summary>
        /// 獲得倉庫所有道具顯示狀態
        /// </summary>
        private Dictionary<IngredientKind, StoreCell.StoreCellData> ConvertStoreCellData()
        {
            Dictionary<IngredientKind, StoreCell.StoreCellData> list = new Dictionary<IngredientKind, StoreCell.StoreCellData>();
            var ingreds = kind.GetInfo().TidyUseIngredientAtAll();
            for (int i = 0; i < ingreds.Count; i++)
            {
                list.Add(ingreds[i], new StoreCell.StoreCellData()
                {
                    kind = ingreds[i]
                });
            }
            return list;
        }

        /// <summary>
        /// 判斷是否足夠數量被預約
        /// </summary>
        public IngredientEnough JudgeIngredientReverseState(IngredientKind kind, int catchCount)
        {
            var stock = GetRemainInventoryInStock();
            if (stock.ContainsKey(kind))
            {
                var count = stock[kind];
                if (count >= catchCount)
                    return IngredientEnough.Enough;
                else
                    return IngredientEnough.UnEnoughButHaveIngredient;
            }

            return IngredientEnough.UnEnough;
        }

        /// <summary>
        /// 獲得實際可用庫存（把被預約的剔除掉）
        /// </summary>
        private Dictionary<IngredientKind, int> GetRemainInventoryInStock()
        {
            Dictionary<IngredientKind, int> remainInventory = new Dictionary<IngredientKind, int>(Inventory.InventoryQuantity);

            var _workerDataList = MainGameManager.workerDataList;

            for (int i = 0; i < _workerDataList.Count; i++)
            {
                var workerData = _workerDataList[i];
                if (workerData.tarLandData == landData)
                {
                    var vac = workerData.curVac;
                    if (vac.count <= 0) continue;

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

        /// <summary>
        /// 偵測材料的獲得狀態
        /// </summary>
        public enum IngredientEnough
        {
            /// <summary>
            /// 足夠
            /// </summary>
            Enough,
            /// <summary>
            /// 不足夠，但有道具
            /// </summary>
            UnEnoughButHaveIngredient,
            /// <summary>
            /// 不足夠
            /// </summary>
            UnEnough,
        }
    }

    /// <summary>
    /// 提升型建築返回效果的結果
    /// </summary>
    public struct EffectAdditionValue
    {
        /// <summary>
        /// 是否為全域加成
        /// </summary>
        public bool global;

        /// <summary>
        /// 加成類型
        /// </summary>
        public ArchitectureType addType;

        /// <summary>
        /// 總加成值
        /// </summary>
        public float value;
    }
}
