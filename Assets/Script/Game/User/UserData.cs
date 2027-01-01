using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlantPlanet.Game;
using System;

namespace PlantPlanet.User
{
    /// <summary>
    /// 角色庫存資料
    /// </summary>
    public class UserData :Inventory
    {
        /// <summary>
        /// 物件倉庫(大倉庫)
        /// </summary>
        private Dictionary<GameMode, Dictionary<IngredientKind, int>> depositary = new Dictionary<GameMode, Dictionary<IngredientKind, int>>();
        /// <summary>
        /// 倉庫調用(查看數據用)
        /// </summary>
        protected override Dictionary<IngredientKind, int> inventoryQuantity => depositary[MUser.curMode];



        /// <summary>
        /// 研究室(藍圖解鎖狀況)
        /// </summary>
        public List< ArchitectureKind> researchRoomUnlockArchitectureKind;

        //農場星球DataList(自己各個星球的Data)

        //任務星球Data(目前小戰略經營的星球(只能一個,可和大世界互相交換,如想要破其他的星球,必須放棄原本的)

        /// <summary>
        /// 目前任務(編號)進行的狀況
        /// </summary>
        public Dictionary<uint,bool> questNum;


        #region other setting 其他設定
        /// <summary>
        /// 是否在遊戲裡的建築簡介呈現縮寫
        /// Ex:通過條件，建築建造在右手是草原的土地上，當前星球每個森林增加0.5士氣 (目前總共增加:2.5)  括弧為簡寫呈現的
        /// </summary>
        public bool isAbbreviation ;

        #endregion


            //玩家設定的資料
            /// <summary>
            /// 假資料
            /// </summary>
            public void SetFakeData()
        {
            researchRoomUnlockArchitectureKind = new List<ArchitectureKind> 
            {
                ArchitectureKind.Sawmill,
                ArchitectureKind.Quarry,
                ArchitectureKind.StoreHouse,
                ArchitectureKind.TreePlantFarm,
                ArchitectureKind.Field,
                ArchitectureKind.DanceHall,
                ArchitectureKind.AmusementPark,
                ArchitectureKind.Nightclub,
            };
            depositary = new Dictionary<GameMode, Dictionary<IngredientKind, int>>()
            {
                { GameMode.Task,new Dictionary<IngredientKind, int>(){ } },
                { GameMode.HomeLand,new Dictionary<IngredientKind, int>(){ } }
            };

            SaveIngredientToInventory(IngredientKind.Board, 20);
            SaveIngredientToInventory(IngredientKind.Wood, 20);
            SaveIngredientToInventory(IngredientKind.LaminateBoard, 20);
            SaveIngredientToInventory(IngredientKind.Slate, 20);
            SaveIngredientToInventory(IngredientKind.Stone, 20);
        }

    }




    /// <summary>
    /// 倉庫取用系統
    /// </summary>
    public abstract class Inventory 
    {

        public event Action<Dictionary<IngredientKind, int>> OnInventoryUpdate = null;


        /// <summary>
        /// 物件倉庫(大倉庫)
        /// </summary>
        protected abstract Dictionary<IngredientKind, int> inventoryQuantity { get; }

        /// <summary>
        /// 物件倉庫(大倉庫)
        /// </summary>
        public  Dictionary<IngredientKind, int> InventoryQuantity { get 
        {
                lock (_lock) 
                {
                    return inventoryQuantity;
                }
            }
        }
        /// <summary>
        /// 鎖
        /// </summary>
        public static object _lock = new object();

        /// <summary>
        /// 獲得材料數量
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public int GetIngredientCount(IngredientKind kind)
        {
            if (inventoryQuantity.ContainsKey(kind))
                return inventoryQuantity[kind];
            else
                return 0;
        }

        /// <summary>
        /// 生產出成品
        /// </summary>
        public void ProductAndConsume(ProductionAndConsumption pac)
        {
            CatchIngredientToIngredient(pac);
            SaveIngredientToInventory(pac);
        }
        /// <summary>
        /// 存入材料入材料庫
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public void SaveIngredientToInventory(ProductionAndConsumption pac)
        {
            if (pac.productIngredient == null) return;
            for (int i = 0; i < pac.productIngredient.Count; i++)
            {
                var vac = pac.productIngredient[i];
                SaveIngredientToInventory(vac);
            }
        }

        /// <summary>
        /// 存入材料入材料庫
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public void SaveIngredientToInventory(params VolumeAndCount[] vacArr)
        {
            for (int i = 0; i < vacArr.Length; i++)
            {
                var vac = vacArr[i];
                SaveIngredientToInventory(vac.kind, vac.count);
            }
        }

        /// <summary>
        /// 存入材料入材料庫
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public void SaveIngredientToInventory(IngredientKind kind, int count)
        {
            lock (_lock)
            {
                IngredientKind saveKind = kind;
                if (kind.CheckIngredientIsHaveByProduction())
                {
                    saveKind = kind.GetIngredientByProductionInfo().mainIngredient;
                }

                Debug.Log("存入材料=>" + saveKind + "數量=>" + count);

                if (inventoryQuantity.ContainsKey(saveKind))
                {
                    if (inventoryQuantity[saveKind] < int.MaxValue)
                        inventoryQuantity[saveKind] += count;
                }
                else
                    inventoryQuantity.Add(saveKind, count);

                OnInventoryUpdate?.Invoke(inventoryQuantity);
            }
        }

        /// <summary>
        /// 取出材料
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public bool CatchIngredientToIngredient(ProductionAndConsumption pac)
        {
            return CatchIngredientToIngredient(pac.consumeExchange);
        }
        /// <summary>
        /// 取出材料
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public bool CatchIngredientToIngredient(List<VolumeAndCount> vacList)
        {
            if (vacList == null || vacList.Count == 0) return true;

            bool state = true;
            for (int i = 0; i < vacList.Count; i++)
            {
                var vac = vacList[i];
                if (!HaveIngredientBool(vac.kind, vac.count))//先確認 避免有材料拿了中間才發現失敗又不能退回去
                {
                    return false;
                }
            }

            for (int i = 0; i < vacList.Count; i++)
            {
                var vac = vacList[i];
                if (!CatchIngredientToIngredient(vac.kind, vac.count))
                {
                    state = false;
                }
            }
            return state;
        }

        /// <summary>
        /// 取出材料
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public bool CatchIngredientToIngredient(VolumeAndCount vac)
        {
            return CatchIngredientToIngredient(vac.kind, vac.count);
        }
        /// <summary>
        /// 取出材料
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
       public bool CatchIngredientToIngredient(IngredientKind kind, int count)
        {
            lock (_lock)
            {
                if (HaveIngredientBool(kind, count))
                {
                    inventoryQuantity[kind] -= count;
                    OnInventoryUpdate?.Invoke(inventoryQuantity);
                    return true;
                }
                else
                {
                    Debug.Log("材料不足");
                    return false;
                }
            }
        }
        /// <summary>
        /// 確認材料是否足夠
        /// </summary>
        /// <param name="kind"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        private bool HaveIngredientBool(VolumeAndCount vac)
        {
            return HaveIngredientBool(vac.kind, vac.count);
        }
        /// <summary>
        /// 確認材料是否足夠
        /// </summary>
        /// <param name="kind"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        private bool HaveIngredientBool(IngredientKind kind, int count)
        {
            if (inventoryQuantity.ContainsKey(kind))
                return inventoryQuantity[kind] >= count;
            else
                return false;
        }
    }

}//----------namespace
