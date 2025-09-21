using Common.Support;
using Cysharp.Threading.Tasks;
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
        /// 顯示目標
        /// </summary>
        public ProductionAndConsumption Propose { get { return propose; }}
        /// <summary>
        /// 工作地點
        /// 會根據不同的建築會有不同的應對(農場類的到達地點就會結束)
        /// </summary>
        public PieceLand workPlace;

        /// <summary>
        /// 角色當前狀態
        /// </summary>
        protected WorkerState curState = WorkerState.None;

        /// <summary>
        /// 角色當前狀態
        /// </summary>
        public  WorkerState CurState
        {
            set
            {
                switch (value)
                {
                    case WorkerState.None:
                        break;
                    case WorkerState.Idle:
                        //取消動畫
                        //放回材料到原位
                        propose = default;
                        break;
                    case WorkerState.RunToGetThing:
                        break;
                    case WorkerState.Working:
                        break;
                    case WorkerState.PlaceToThing:
                        break;
                    case WorkerState.Break:
                        break;
                    case WorkerState.GoToDestination:
                        break;
                }
                curState = value;
            }
            get { return curState; }
        }

        /// <summary>
        /// 角色士氣值
        /// </summary>
        private float moraleValue=100;
        /// <summary>
        /// 當前製作的執行時間
        /// </summary>
        private float curExecuteTime = 0;


        /// <summary>
        /// 當前 工作 進度0~1
        /// </summary>
        public float CurProgressRateBar { get { return curExecuteTime / propose.consumeTime; } }


        public async UniTask Init() 
        {
            CurState = WorkerState.Idle;
            await UniTask.Yield();
        }
        /// <summary>
        /// 設置工作給角色
        /// </summary>
        /// <param name="_propose"></param>
        public void SetProposeToWorker(PieceLand land,ProductionAndConsumption _propose) 
        { 
            workPlace = land;
            propose = _propose;
            CurState = WorkerState.Working;
        }
        /// <summary>
        /// 設置工作給角色
        /// 蓋房子，做農場類生產  腳色不用真正做事，只要到達目的，不能被使喚其他工作就好
        /// </summary>
        /// <param name="_propose"></param>
        public void SetProposeToWorker(PieceLand land,WorkerState state= WorkerState.GoToDestination)
        {
            workPlace=land;
            propose = default;
            CurState = state;
        }
        /// <summary>
        /// 讓腳色進入休息狀態
        /// 角色在不同狀態下設置偷懶會有不同的處理事件
        /// </summary>
        /// <param name="_propose"></param>
        public void SetIdleToWorker(WorkerState state = WorkerState.Idle)
        {
            switch (curState) 
            {
                case WorkerState.WithdrawIngredient:
                    Debug.Log("瞬間把角色手上的材料歸還回取物的建築");
                    CurState = state;
                    break;
                case WorkerState.Break:
                    Debug.Log("休息完再回到閒置，記得偵測propose或工作地是否還有");
                    break;
                case WorkerState.Working:
                    Debug.Log("丟下做到一半的工作");
                    CurState = state;
                    break;
            }
            propose = default;
            workPlace = null;
            curExecuteTime = 0;
        }
    }//------------class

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
        WithdrawIngredient,
        /// <summary>
        /// 前往目的
        /// 蓋房子，做農場類生產  腳色不用真正做事，只要到達目的，不能被使喚其他工作就好
        /// </summary>
        GoToDestination

    }

}//-----namespace
