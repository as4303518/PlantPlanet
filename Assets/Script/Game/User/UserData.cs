using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlantPlanet.Game;

namespace PlantPlanet.User
{
    /// <summary>
    /// 角色庫存資料
    /// </summary>
    public struct UserData 
    {
        /// <summary>
        /// 物件倉庫(大倉庫)
        /// </summary>
        private Dictionary<GameMode, Dictionary<IngredientKind, uint>> depositary;
        /// <summary>
        /// 研究室(藍圖解鎖狀況)
        /// </summary>
        public ArchitectureKind[] researchRoomUnlockArchitectureKind;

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


        /// <summary>
        /// 獲得材料數量
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public uint GetIngredientCount(IngredientKind kind) 
        {
            if (depositary[MUser.curMode].ContainsKey(kind))
                return depositary[MUser.curMode][kind];
            else
            return 0;
        }

        /// <summary>
        /// 確認材料是否足夠
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public bool ConfirmIngredientCountSufficient(VolumeAndCount vac)
        {
            return ConfirmIngredientCountSufficient(vac.kind, vac.count);
        }

        /// <summary>
        /// 確認材料是否足夠
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public bool ConfirmIngredientCountSufficient(IngredientKind kind,int count)
        {
            if (depositary[MUser.curMode].ContainsKey(kind))
                return depositary[MUser.curMode][kind]>=count;
            else
                return false;
        }
        /// <summary>
        /// 生產pac的條件
        /// </summary>
        /// <returns></returns>
        public bool ProductPacCondition(ProductionAndConsumption pac)
        {
            return ProductPacCondition(pac.consumeExchange);
        }
        /// <summary>
        /// 生產pac的條件
        /// </summary>
        /// <returns></returns>
        public bool ProductPacCondition(List<VolumeAndCount> vacList)
        {
            if (vacList != null && vacList.Count > 0)
            {
                for (int i = 0; i < vacList.Count; i++)
                {
                    var consume = vacList[i];
                    if (!ConfirmIngredientCountSufficient(consume))
                    {
                        Debug.Log("材料不足=>" + consume.kind);
                        return false;
                    }
                }
                //到這裡代表材料充足
                TakeOutIngredient(vacList);
            }
            return true;
        }

        /// <summary>
        /// 存入材料入材料庫
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public void DepositIngredient(ProductionAndConsumption pac)
        {
            for (int i = 0; i < pac.productIngredient.Count; i++)
            {
                var vac = pac.productIngredient[i];
                DepositIngredient(vac);
            }
        }

        /// <summary>
        /// 存入材料入材料庫
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public void DepositIngredient(params VolumeAndCount[] vacArr)
        {
            for (int i = 0; i < vacArr.Length; i++)
            { 
                var vac=vacArr[i];
                DepositIngredient(vac.kind, (uint)vac.count);
            }
        }

        /// <summary>
        /// 存入材料入材料庫
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public void DepositIngredient(IngredientKind kind,uint count)
        {
            IngredientKind saveKind = kind;
            if (kind.CheckIngredientIsHaveByProduction()) 
            {
                saveKind= kind.GetIngredientByProductionInfo().mainIngredient;
            }

            Debug.Log("存入材料=>"+ saveKind + "數量=>" +count);

            if (depositary[MUser.curMode].ContainsKey(saveKind))
                 depositary[MUser.curMode][saveKind] += count;
            else
                depositary[MUser.curMode].Add(saveKind, count);
        }

        /// <summary>
        /// 取出材料
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        private void TakeOutIngredient(ProductionAndConsumption pac)
        {
            for (int i=0;i<pac.consumeExchange.Count;i++)
            {
                var vac = pac.consumeExchange[i];
                TakeOutIngredient(vac.kind, (uint)vac.count);
            }
        }
        /// <summary>
        /// 取出材料
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        private void TakeOutIngredient(List<VolumeAndCount> vacList)
        {
            for (int i = 0; i < vacList.Count; i++)
            {
                var vac = vacList[i];
                TakeOutIngredient(vac.kind, (uint)vac.count);
            }
        }

        /// <summary>
        /// 取出材料
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        private void TakeOutIngredient(VolumeAndCount vac)
        {
             TakeOutIngredient(vac.kind, (uint)vac.count);
        }
        /// <summary>
        /// 取出材料
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        private bool TakeOutIngredient(IngredientKind kind, uint count)
        {
            if (depositary[MUser.curMode].ContainsKey(kind) && depositary[MUser.curMode][kind] >= count)
            {
                depositary[MUser.curMode][kind] -= count;
                return true;
            }
            else 
            {
                Debug.Log("材料不足");
                return false;
            }
        }

        //玩家設定的資料
        /// <summary>
        /// 假資料
        /// </summary>
        public void SetFakeData()
        {
            researchRoomUnlockArchitectureKind = new ArchitectureKind[]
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
            depositary = new Dictionary<GameMode, Dictionary<IngredientKind, uint>>()
            {
                { GameMode.Task,new Dictionary<IngredientKind, uint>(){ } },
                { GameMode.HomeLand,new Dictionary<IngredientKind, uint>(){ } }
            };

            DepositIngredient(IngredientKind.Board, 20);
            DepositIngredient(IngredientKind.Wood, 20);
            DepositIngredient(IngredientKind.LaminateBoard, 20);
            DepositIngredient(IngredientKind.Slate, 20);
            DepositIngredient(IngredientKind.Stone, 20);
        }


    }
}
