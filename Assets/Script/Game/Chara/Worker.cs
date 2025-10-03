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
            aData.SetProposeToWorker(land,_propose);
        }
        /// <summary>
        /// 設置工作給角色
        /// 蓋房子，做農場類生產  腳色不用真正做事，只要到達目的，不能被使喚其他工作就好
        /// </summary>
        /// <param name="_propose"></param>
        public void SetProposeToWorker(PieceLand land, WorkerState state = WorkerState.GoToDestination)
        {
            aData.SetProposeToWorker(land,state);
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
        /// </summary>
        private void StateSetting(WorkerState state = WorkerState.Idle) 
        {
        
        
        
        }

        /// <summary>
        /// 處置格式化
        /// </summary>
        private void Dispose() 
        {
            DeSubscription();
        
        }
        /// <summary>
        /// 訂閱事件
        /// </summary>
        private void SubscriptionEvent() 
        {
            aData.OnStateChange += StateSetting;
        }
        /// <summary>
        /// 取消訂閱
        /// </summary>
        private void DeSubscription()
        {
            aData.OnStateChange -= StateSetting;
        }



    }

}//-----namespace
