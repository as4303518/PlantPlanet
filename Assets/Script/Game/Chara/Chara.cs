using Common.Support;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using static PlantPlanet.Game.Worker;

namespace PlantPlanet.Game
{

    /// <summary>
    /// 紀錄角色數據,特性,目標,持有物等
    /// </summary>
    public abstract class Chara : PoolObject
    {
        /// <summary>
        /// 角色皮膚
        /// </summary>
        [SerializeField]
        protected CharaSkin skin;

        /// <summary>
        /// 角色當前狀態
        /// </summary>
        protected WorkerState curState= WorkerState.None;

        /// <summary>
        /// 角色當前狀態
        /// </summary>
        public virtual WorkerState CurState { get { return curState; } set { curState = value; } }


        /// <summary>
        /// 腳色當前在執行的動作(如有中斷或暫停的需求可以調用
        /// </summary>
        public CancellationTokenSource curToken = null;
        [SerializeField]
        public Move move = null;


        //需要一個初始化的功能(中斷或暫停的需求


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
            Break,
            /// <summary>
            /// 撤回物品
            /// </summary>
            WithdrawIngredient

        }




    }
}
