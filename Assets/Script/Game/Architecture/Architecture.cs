using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace PlantPlanet.Game
{

    public class Architecture : MonoBehaviour
    {


        //建築做成prefab(每個房子有細節要做微調

        //建造時間
        //圖檔路徑?
        //解鎖的條件 等級?材料?任務進度?
        //建築等級
        //可點擊，點擊會跳出版面

        //生產或合成所產生的物件(還未放倉庫，留在建築的，後面如果有角色要去拿，會提前先對該建築做判斷，沒材料的角色會原地等待材料)

        //部會在遊戲內被更改的資料
        //所需消耗的材料(字典
        //建築介紹(字典



        /// <summary>
        /// 剩餘建造時間
        /// </summary>
        public float remainingBuildTime = 0;
        
        /// <summary>
        /// 核對給予的消耗材料後,開始製作
        /// </summary>
        public virtual  void StartMake() 
        {
            //conditionList.Add(new Condition(IngredientKind.Wood, 2));
        }

        /// <summary>
        /// 生產
        /// </summary>
        public virtual void Proudect()
        {
          


        }

        /// <summary>
        /// 消耗
        /// </summary>
        public virtual void Consume()
        {



        }


    }


}