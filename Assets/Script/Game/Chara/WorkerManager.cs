using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Expansion;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace PlantPlanet.Game
{
    /// <summary>
    /// 管理工作者的管理器
    /// </summary>
    public class WorkerManager:MonoBehaviour
    {
        /// <summary>
        /// 放置角色的母物件
        /// </summary>
        [SerializeField]
        private Transform charaCreateParent;
        /// <summary>
        /// 工作者陣列
        /// </summary>
        public List<Worker> workerList = new List<Worker>();



        private WorkerManagerFunc mFunc=default;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <returns></returns>
        public void Init(WorkerManagerFunc  _func)
        { 
            mFunc = _func;
            CreateEnvironment();
        }
        /// <summary>
        /// 生成環境
        /// </summary>
        private void CreateEnvironment()
        {
            for (int i = 0; i < mFunc.workerCount; i++) workerList.Add(CreateWorker());
        }

        /// <summary>
        /// 生成角色
        /// </summary>
        /// <returns></returns>
        private Worker CreateWorker()
        {
            Worker worker = (Worker)this.Spawn(PoolObjectType.Worker);
            worker.transform.SetParent(charaCreateParent);
            worker.Init().Forget();
            //後續要附上造型
            return worker;
        }
        /// <summary>
        /// 安排閒置的工作者工作
        /// 設置離地點最近的工作者去工作
        /// </summary>
        /// <returns></returns>
        public Worker SetWorkerToWorker(PieceLand land,ProductionAndConsumption pac)
        {
            var works=workerList.Where(v => v.CurState == WorkerState.Idle).ToList();
            var work = works.GetAngleDifferenceWorker(land.anglePosition);
            
            work.SetProposeToWorker(land,pac);//獲得工作
            //給工人工作=>
            return work;
        }
        /// <summary>
        /// 安排閒置的工作者工作
        /// 設置離地點最近的工作者去工作
        /// </summary>
        /// <returns></returns>
        public Worker SetWorkerToWorker(PieceLand land, WorkerState workerState= WorkerState.GoToDestination)
        {
            var works = workerList.Where(v => v.CurState == WorkerState.Idle).ToList();
            var work = works.GetAngleDifferenceWorker(land.anglePosition);

            work.SetProposeToWorker(land,workerState);//獲得工作
            //給工人工作=>
            return work;
        }
        /// <summary>
        /// 安排工作者休息
        /// 設置離工作進度最慢的工作者休息
        /// </summary>
        /// <returns></returns>
        public async UniTask SetWorkerToIdleState(Worker worker)
        {
            //讓工作者進入休息
            worker.CurState = WorkerState.Idle;
            await UniTask.Yield();
        }
        /// <summary>
        /// 獲得工作者對應狀態的數量
        /// </summary>
        /// <returns></returns>
        public byte GetWorkerStateCount(WorkerState state) 
        {
            return (byte)workerList.Where(v => v.CurState == state).Count();
        }


        public struct WorkerManagerFunc 
        {
            /// <summary>
            /// 初始工作人數
            /// </summary>
            public byte workerCount;
        }





    }
}
