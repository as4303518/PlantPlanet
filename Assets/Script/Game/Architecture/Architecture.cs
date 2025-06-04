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


        //部會在遊戲內被更改的資料
        //所需消耗的材料(字典
        //建築介紹(字典
        /// <summary>
        /// 條件列表
        /// </summary>
      //  public List<ArchitectureUnLockCondition<Enum>> conLIst = new List<ArchitectureUnLockCondition<Enum>>();

        //public List<ArchitectureUnLockCondition> 

        public float buildTime = 0;

        public List<Condition> conditionList=new List<Condition> ();
        
        /// <summary>
        /// 核對給予的消耗材料後,開始製作
        /// </summary>
        public virtual  void StartMake() 
        {
            conditionList.Add(new Condition(IngredientKind.Wood, 2));
        
        }

        /// <summary>
        /// 生產
        /// </summary>
        public virtual void Proudect()
        {



        }

        

    }


}