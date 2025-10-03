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
        /// <summary>
        /// 檢測是否可派人
        /// </summary>
        public bool CanDispatchWorker => GetWorkerStateCount(WorkerState.Idle) > 0;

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
            for (int i = 0; i < mFunc.workerCount; i++) workerList.Add(CreateWorker(new WorkerStateData()));
        }

        /// <summary>
        /// 生成角色
        /// </summary>
        /// <returns></returns>
        private Worker CreateWorker( WorkerStateData data)
        {
            Worker worker = (Worker)this.Spawn(PoolObjectType.Worker);
            worker.transform.SetParent(charaCreateParent);
            worker.Init(data).Forget();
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
            var work = FindNearWorkerOfIdle(land);
            if (work == null) return null;
            work.SetProposeToWorker(land,pac);//獲得工作
            //給工人工作=>
            return work;
        }
        /// <summary>
        /// 安排閒置的工作者工作
        /// 設置離地點最近的工作者去工作
        /// </summary>
        /// <returns></returns>
        public Worker SetWorkerToWork(PieceLand land, WorkerState workerState= WorkerState.GoToDestination)
        {
            var work = FindNearWorkerOfIdle(land);
            Debug.Log("工人=>"+work);
            if (work == null) return null;
            work.SetProposeToWorker(land,workerState);//獲得工作
            //給工人工作=>
            return work;
        }
        private Worker FindNearWorkerOfIdle(PieceLand land) 
        {
            var works = workerList.Where(v => v.CurState == WorkerState.Idle).ToList();
            return works.GetAngleDifferenceWorker(land.anglePosition);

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
