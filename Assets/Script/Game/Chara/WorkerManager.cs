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
        /// 工作者陣列
        /// </summary>
        public List<WorkerStateData> workerDataList = new List<WorkerStateData>();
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
            CreateEnvironment().Forget();
        }
        /// <summary>
        /// 生成環境
        /// </summary>
        private async UniTask CreateEnvironment()
        {
            List<UniTask> list= new List<UniTask>();
            for (int i = 0; i < mFunc.workerCount; i++) 
            { 
                WorkerStateData data= new WorkerStateData();
                workerDataList.Add(data);
                data.Init();
                list.Add(CreateWorker(data));
            }
            await UniTask .WhenAll(list);
        }
        /// <summary>
        /// 安排閒置的工作者工作
        /// 設置離地點最近的工作者去工作
        /// </summary>
        /// <returns></returns>
        public WorkerStateData SetWorkerToWorker(PieceLandData land,ProductionAndConsumption pac)
        {
            var workData = FindNearWorkerOfIdle(land);
            if (workData == null) return null;
            workData.SetProposeToWorker(land,pac);//獲得工作
          /*  if (workData.skin == null)
            {
                CreateWorker(workData).Forget();
            }*/
            //給工人工作=>
            return workData;
        }
        /// <summary>
        /// 安排閒置的工作者工作
        /// 設置離地點最近的工作者去工作
        /// </summary>
        /// <returns></returns>
        public WorkerStateData SetWorkerToWork(PieceLandData land, WorkerState workerState= WorkerState.GoToDestination)
        {
            var workData = FindNearWorkerOfIdle(land);
            if (workData == null) return null;
            workData.SetProposeToWorker(land,workerState);//獲得工作
            //給工人工作=>
            return workData;
        }
        /// <summary>
        /// 生成所有當前星球的角色
        /// </summary>
        /// <returns></returns>
        private async UniTask CreateWorkerAtCurPlanet() 
        {
            List<UniTask> list=new List<UniTask>();
            for (int i=0;i<workerDataList.Count;i++) 
            {
                var data =workerDataList[i];

                if (data.curPlanetData == MainGameManager.Instance.curPlanet.aData) 
                {
                    list.Add(CreateWorker(data));
                }
            
            }
            await UniTask .WhenAll(list);
        }

        /// <summary>
        /// 設置數據為顯示
        /// </summary>
        /// <returns></returns>
        private async UniTask CreateWorker(WorkerStateData data)
        {
            var pool = mFunc.levelPool != null ? mFunc.levelPool : MainGameManager.Instance.LevelPool;
            Worker work = pool.RentWorker(charaCreateParent, active: false);
            if (work == null) return;
            await work.Init(data);
            workerList.Add(work);
        }

        /// <summary>
        /// 將場上全部工作者歸還關卡物件池
        /// </summary>
        public void ReturnAllWorkers()
        {
            for (int i = workerList.Count - 1; i >= 0; i--)
            {
                workerList[i]?.ReturnToPool();
            }
            workerList.Clear();
        }
        /// <summary>
        /// 找最近的閒置工人
        /// </summary>
        /// <param name="land"></param>
        /// <returns></returns>
        private WorkerStateData FindNearWorkerOfIdle(PieceLandData land) 
        {
            if(!workerDataList.Any(v=>v.CurState== WorkerState.Idle))return null;

            var curPlanetData = MainGameManager.Instance.curPlanet.aData;
            var workDatas = workerDataList.Where(v => v.CurState == WorkerState.Idle);
            if (workDatas.Any(v=>v.curPlanetData==curPlanetData)) 
            {
                var works = workerDataList.Where(v => v.CurState == WorkerState.Idle).ToList();
                return works.GetAngleDifferenceWorker(land.angleToZ);
            }
            else
            {
                return workDatas.ToArray()[0];
            }
        }

        /// <summary>
        /// 獲得工作者對應狀態的數量
        /// </summary>
        /// <returns></returns>
        public byte GetWorkerStateCount(WorkerState state) 
        {
            return (byte)workerDataList.Where(v => v.CurState == state).Count();
        }




        public struct WorkerManagerFunc 
        {
            /// <summary>
            /// 初始工作人數
            /// </summary>
            public byte workerCount;

            /// <summary>
            /// 關卡物件池引用
            /// </summary>
            public LevelObjectPool levelPool;
        }





    }
}
