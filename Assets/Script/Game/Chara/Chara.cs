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
        public WorkerState curState;
        /// <summary>
        /// 腳色當前在執行的動作(如有中斷或暫停的需求可以調用
        /// </summary>
        public CancellationTokenSource curToken = null;
        [SerializeField]
        public Move move = null;


        //需要一個初始化的功能(中斷或暫停的需求







    }
}
