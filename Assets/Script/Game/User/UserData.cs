using System;
using System.Collections.Generic;
using PlantPlanet.Game;
using PlantPlanet.StaticData;
using UnityEngine;

namespace PlantPlanet.User
{
    /// <summary>
    /// 玩家庫存與解鎖資料（全面使用新版靜態資料字串 ID）
    /// </summary>
    public class UserData : Inventory
    {
        private Dictionary<GameMode, Dictionary<string, int>> depositary = new Dictionary<GameMode, Dictionary<string, int>>();

        protected override Dictionary<string, int> inventoryQuantity => depositary[MUser.curMode];

        /// <summary>
        /// 研究室已解鎖建築字串 ID 清單（對應 StaticDataStageBuildingIds）
        /// </summary>
        public List<string> researchRoomUnlockArchitectureKind;

        /// <summary>
        /// 目前任務(編號)進行的狀況
        /// </summary>
        public Dictionary<uint, bool> questNum;

        #region other setting 其他設定
        /// <summary>
        /// 是否在遊戲裡的建築簡介呈現縮寫
        /// </summary>
        public bool isAbbreviation;
        #endregion

        /// <summary>
        /// 開發用假資料（已移除舊版 StoreHouse，並納入新版 DrillingMachine / CultureRoom / FishHouse）
        /// </summary>
        public void SetFakeData()
        {
            researchRoomUnlockArchitectureKind = new List<string>
            {
                StaticDataStageBuildingIds.Sawmill,
                StaticDataStageBuildingIds.Quarry,
                StaticDataStageBuildingIds.TreePlantFarm,
                StaticDataStageBuildingIds.Field,
                StaticDataStageBuildingIds.DanceHall,
                StaticDataStageBuildingIds.AmusementPark,
                StaticDataStageBuildingIds.Nightclub,
                StaticDataStageBuildingIds.DrillingMachine,
                StaticDataStageBuildingIds.CultureRoom,
                StaticDataStageBuildingIds.FishHouse,
            };

            depositary = new Dictionary<GameMode, Dictionary<string, int>>
            {
                { GameMode.Task, new Dictionary<string, int>(StringComparer.Ordinal) },
                { GameMode.HomeLand, new Dictionary<string, int>(StringComparer.Ordinal) }
            };

            SaveIngredientToInventory(StaticDataStageItemIds.Board, 20);
            SaveIngredientToInventory(StaticDataStageItemIds.Wood, 20);
            SaveIngredientToInventory(StaticDataStageItemIds.LaminateBoard, 20);
            SaveIngredientToInventory(StaticDataStageItemIds.Slate, 20);
            SaveIngredientToInventory(StaticDataStageItemIds.Stone, 20);
        }
    }

    /// <summary>
    /// 倉庫取用系統基底（以物品字串 ID 為鍵）
    /// </summary>
    public abstract class Inventory
    {
        public event Action<Dictionary<string, int>> OnInventoryUpdate = null;

        protected abstract Dictionary<string, int> inventoryQuantity { get; }

        public Dictionary<string, int> InventoryQuantity
        {
            get
            {
                lock (_lock)
                {
                    return inventoryQuantity;
                }
            }
        }

        public static object _lock = new object();

        public int GetIngredientCount(string itemId)
        {
            if (string.IsNullOrEmpty(itemId)) return 0;
            return inventoryQuantity.TryGetValue(itemId, out int count) ? count : 0;
        }

        public void ProductAndConsume(ProductionAndConsumption pac)
        {
            CatchIngredientToIngredient(pac);
            SaveIngredientToInventory(pac);
        }

        public void SaveIngredientToInventory(ProductionAndConsumption pac)
        {
            if (pac.productIngredient == null) return;
            for (int i = 0; i < pac.productIngredient.Count; i++)
            {
                SaveIngredientToInventory(pac.productIngredient[i]);
            }
        }

        public void SaveIngredientToInventory(params VolumeAndCount[] vacArr)
        {
            if (vacArr == null) return;
            for (int i = 0; i < vacArr.Length; i++)
            {
                SaveIngredientToInventory(vacArr[i].kind, vacArr[i].count);
            }
        }

        public void SaveIngredientToInventory(string itemId, int count)
        {
            if (string.IsNullOrEmpty(itemId) || count <= 0) return;

            lock (_lock)
            {
                string saveId = StaticDataStageQuery.ResolveStorageItemId(itemId);
                if (string.IsNullOrEmpty(saveId)) saveId = itemId;

                Debug.Log("存入材料=>" + saveId + "數量=>" + count);

                int maxCap = StaticDataStageQuery.GetStageMainWarehouseCap();
                if (inventoryQuantity.ContainsKey(saveId))
                {
                    long next = (long)inventoryQuantity[saveId] + count;
                    inventoryQuantity[saveId] = (int)Math.Min(next, maxCap);
                }
                else
                {
                    inventoryQuantity.Add(saveId, Math.Min(count, maxCap));
                }

                OnInventoryUpdate?.Invoke(inventoryQuantity);
            }
        }

        public bool CatchIngredientToIngredient(ProductionAndConsumption pac)
        {
            return CatchIngredientToIngredient(pac.consumeExchange);
        }

        public bool CatchIngredientToIngredient(List<VolumeAndCount> vacList)
        {
            if (vacList == null || vacList.Count == 0) return true;

            for (int i = 0; i < vacList.Count; i++)
            {
                var vac = vacList[i];
                if (!HaveIngredientBool(vac.kind, vac.count))
                    return false;
            }

            bool state = true;
            for (int i = 0; i < vacList.Count; i++)
            {
                var vac = vacList[i];
                if (!CatchIngredientToIngredient(vac.kind, vac.count))
                    state = false;
            }
            return state;
        }

        public bool CatchIngredientToIngredient(VolumeAndCount vac)
        {
            return CatchIngredientToIngredient(vac.kind, vac.count);
        }

        public bool CatchIngredientToIngredient(string itemId, int count)
        {
            if (string.IsNullOrEmpty(itemId)) return false;
            lock (_lock)
            {
                if (HaveIngredientBool(itemId, count))
                {
                    inventoryQuantity[itemId] -= count;
                    OnInventoryUpdate?.Invoke(inventoryQuantity);
                    return true;
                }
                Debug.Log("材料不足");
                return false;
            }
        }

        private bool HaveIngredientBool(VolumeAndCount vac)
        {
            return HaveIngredientBool(vac.kind, vac.count);
        }

        private bool HaveIngredientBool(string itemId, int count)
        {
            return !string.IsNullOrEmpty(itemId) &&
                   inventoryQuantity.TryGetValue(itemId, out int current) &&
                   current >= count;
        }
    }
}
