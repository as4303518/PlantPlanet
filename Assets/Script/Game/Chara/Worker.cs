using Common.Support;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace PlantPlanet.Game
{
    /// <summary>
    /// 工人
    /// </summary>
    public class Worker : Chara
    {

        /// <summary>
        /// 目標
        /// </summary>
        private ProductionAndConsumption propose;

        /// <summary>
        /// 角色士氣值
        /// </summary>
        private float moraleValue=100;




        /// <summary>
        /// 角色工作狀態
        /// </summary>
        public enum WorkerState 
        { 
            /// <summary>
            /// 無 (初始化用)
            /// </summary>
            None,
            /// <summary>
            /// 閒置
            /// </summary>
            Idle,
            /// <summary>
            /// 跑去取材料
            /// </summary>
            RunToGetThing,
            /// <summary>
            /// 工作
            /// </summary>
            Working,
            /// <summary>
            /// 跑去放材料
            /// </summary>
            PlaceToThing,
            /// <summary>
            /// 休息
            /// </summary>
            Break
        
        }


    }



}//-----namespace
