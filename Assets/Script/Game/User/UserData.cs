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
        /// 獲得材料
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public void GetIngredient(IngredientKind kind,uint count)
        {
            if (depositary[MUser.curMode].ContainsKey(kind))
                 depositary[MUser.curMode][kind]+=count;
            else
                depositary[MUser.curMode].Add(kind,count);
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
                ArchitectureKind.Field,
                ArchitectureKind.DanceHall,
                ArchitectureKind.AmusementPark,
                ArchitectureKind.Nightclub,
                ArchitectureKind.DetectionMachine,
            };
            depositary = new Dictionary<GameMode, Dictionary<IngredientKind, uint>>()
            {
                { GameMode.Task,new Dictionary<IngredientKind, uint>(){ } },
                { GameMode.HomeLand,new Dictionary<IngredientKind, uint>(){ } }
            };
        }


    }
}
