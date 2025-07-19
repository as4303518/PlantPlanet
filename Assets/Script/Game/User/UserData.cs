using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlantPlanet.Game;
using DG.Tweening;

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
        public Dictionary<GameMode, Dictionary<IngredientKind, uint>> depositary;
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


        

        //玩家設定的資料

    }
}
