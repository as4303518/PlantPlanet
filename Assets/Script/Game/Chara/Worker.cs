using Common.Support;
using Cysharp.Threading.Tasks;
using System;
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
        /// 狀態數據
        /// </summary>
        private WorkerStateData aData;

        public ProductionAndConsumption Propose => aData.Propose;

        public WorkerState CurState=>aData.CurState;

        public override Move move => aData.move;
  

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="_data"></param>
        /// <returns></returns>
        public async UniTask Init(WorkerStateData _data)
        {   
            aData = _data;
            await _data.Init();
            SubscriptionEvent();
            
        }

        /// <summary>
        /// 設置工作給角色
        /// </summary>
        /// <param name="_propose"></param>
        public void SetProposeToWorker(PieceLand land, ProductionAndConsumption _propose)
        {
            var planet = MainGameManager.Instance.curPlanet;
            aData.SetProposeToWorker(planet,land,_propose);
        }
        /// <summary>
        /// 設置工作給角色
        /// 蓋房子，做農場類生產  腳色不用真正做事，只要到達目的，不能被使喚其他工作就好
        /// </summary>
        /// <param name="_propose"></param>
        public void SetProposeToWorker(PieceLand land, WorkerState state = WorkerState.GoToDestination)
        {
            var planet = MainGameManager.Instance.curPlanet;
            aData.SetProposeToWorker(planet,land,state);
        }

        /// <summary>
        /// 讓腳色進入休息狀態
        /// 角色在不同狀態下設置偷懶會有不同的處理事件
        /// </summary>
        /// <param name="_propose"></param>
        public void SetIdleToWorker(WorkerState state = WorkerState.Idle)
        {
            aData.SetIdleToWorker(state);
        }
        /// <summary>
        /// 狀態設定
        /// (透過狀態變化，設定角色的造型，動作等
        /// </summary>
        private void StateSetting(WorkerState state = WorkerState.Idle) 
        {

            //角色動畫製作
            switch (state) 
            {
                case WorkerState.None:
                    break;
                case WorkerState.WithdrawIngredient:
                    break;
                case WorkerState.Working:
                    break;
                case WorkerState.RunToGetThing:
                    break;
                case WorkerState.PlaceToThing:
                    break;
                case WorkerState.GoToDestination:
                    break;
            }
        
        
        }

        /// <summary>
        /// 處置格式化
        /// 方便下一個worker匯入
        /// </summary>
        protected override void Dispose() 
        {
            DeSubscription();
            aData = null;
        
        }
        /// <summary>
        /// 訂閱事件
        /// </summary>
        private void SubscriptionEvent() 
        {
            aData.OnStateChange += StateSetting;
        }
        /// <summary>
        /// 取消訂閱(與狀態切換數據脫離
        /// </summary>
        private void DeSubscription()
        {
            aData.OnStateChange -= StateSetting;
        }



    }

}//-----namespace
