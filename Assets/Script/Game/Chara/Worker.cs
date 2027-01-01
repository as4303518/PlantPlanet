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
            DeSubscription();
            aData = _data;
            aData.skin = this;
            SubscriptionEvent();
            gameObject.SetActive(true);
            await UniTask.Yield();
            //生成皮膚
            
        }

      /*  /// <summary>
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
        }*/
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
                case WorkerState.JudgeWork:
                    break;
                case WorkerState.RunToGetThing:
                    break;
                case WorkerState.PutToThing:
                    break;
                case WorkerState.GoToDestination:
                    break;
            }
        
        
        }
        /// <summary>
        /// 設定角色角度
        /// </summary>
        /// <param name="posZ"></param>
        private void SetPosZ(float posZ) 
        {
            Debug.Log("顯示z軸=>"+posZ);
            charaFoot.localEulerAngles = new Vector3(0, 0, aData.zPos);
        }

        /// <summary>
        /// 處置格式化
        /// 方便下一個worker匯入
        /// </summary>
        protected override void Dispose() 
        {
            if (aData != null)
            {
                DeSubscription();
                if (aData.skin == this) aData.skin = null;
                aData = null;
            }
        }
        /// <summary>
        /// 訂閱事件
        /// </summary>
        private void SubscriptionEvent() 
        {
            aData.OnStateChange += StateSetting;
            move.OnCharaAngleCb += SetPosZ;
        }
        /// <summary>
        /// 取消訂閱(與狀態切換數據脫離
        /// </summary>
        private void DeSubscription()
        {
            if (aData == null) return;
            aData.OnStateChange -= StateSetting;
            if (move != null) move.OnCharaAngleCb -= SetPosZ;
        }



    }

}//-----namespace
