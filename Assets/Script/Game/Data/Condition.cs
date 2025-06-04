using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System;


namespace PlantPlanet.Game
{
    /// <summary>
    /// 發出需求的class
    /// 可能是任務需求,建築條件需求,製作需求等
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// 

    [Serializable]

    public class Condition
    {
        public ConditionType conditionType;

        /// <summary>
        /// 需要的事物(ex:木板,液體等
        /// </summary>
        ///     [JudgeEnum]
        ///     

      //  [JudgeEnum]
        public Enum needThing;
        /// <summary>
        /// 數量
        /// </summary>
        public uint count;

        public Condition( Enum need,uint _count)
        {
            needThing = need;
            count = _count;
            JudgeEnumClassification(need);
        }

        /// <summary>
        /// 判斷構造函數傳入的enum類別
        /// </summary>
        private void JudgeEnumClassification(Enum need)
        {
            
            switch (need.GetType().Name) {

                case "IngredientKind":
                    conditionType = ConditionType.Ingredient;
                    break;
                
            }
        }

    }

    /// <summary>
    /// 條件類型
    /// </summary>
    public enum ConditionType
    {
        Ingredient,//成份
        Stage//關卡
    }

}
