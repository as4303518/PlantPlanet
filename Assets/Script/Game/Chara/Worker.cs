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
        /// 角色士氣值
        /// </summary>
        private float moraleValue=100;
        /// <summary>
        /// 當前製作的執行時間
        /// </summary>
        private float curExecuteTime = 0;

        /// <summary>
        /// 角色當前狀態
        /// </summary>
        public override WorkerState CurState { set {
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
                }
                curState = value; 
            } 
        }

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
        public void SetProposeToWorker(ProductionAndConsumption _propose) 
        { 
            propose = _propose;
            CurState = WorkerState.Working;
        }






    }//------------class
}//-----namespace
