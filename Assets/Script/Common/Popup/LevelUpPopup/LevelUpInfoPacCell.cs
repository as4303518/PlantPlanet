using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlantPlanet.Game
{

    public class LevelUpInfoPacCell : MonoBehaviour
    {










        private ProductionStyle mStyle= ProductionStyle.None;




        private enum ProductionStyle
        {
            None,
            /// <summary>
            /// 人口增加
            /// </summary>
            Popuplation,
            /// <summary>
            /// 產能增加
            /// </summary>
            ProductionAdd,
            /// <summary>
            /// 產能消耗
            /// </summary>
            ProductionConsumeReduce,
            /// <summary>
            /// 產能時間減少
            /// </summary>
            ProductionReduceOfTime,
            /// <summary>
            /// 新詞條
            /// </summary>
            NewCondition,
            /// <summary>
            /// 增加效果(是其，搬運，速度)
            /// </summary>
            AddEffecience

        }



    }



}
