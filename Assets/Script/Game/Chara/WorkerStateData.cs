using Common.Support;
using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Rendering.InspectorCurveEditor;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 工人狀態數據
    /// </summary>
    public class WorkerStateData 
    {
        /// <summary>
        /// 切換狀態時的回調
        /// </summary>

        public event Action<WorkerState> OnStateChange = null;


        /// <summary>
        /// 顯示目標
        /// </summary>
        public ProductionAndConsumption Propose { get { return data.propose; } }

        /// <summary>
        /// 角色在星球上的位置(角色在z軸的位置)
        /// </summary>
        public float zPos => move.zPos;
        /// <summary>
        /// 當前星球
        /// </summary>
        public Planet.PlanetData curPlanetData => data.curPlanetData;

        /// <summary>
        /// 個人 工作，休息進度
        /// </summary>
        private CalculateTime workProcess = null;
        /// <summary>
        /// 走路
        /// </summary>
        public Move move = null;

        /// <summary>
        /// 角色當前狀態
        /// </summary>
        [SerializeField]
        protected WorkerState curState = WorkerState.None;
        /// <summary>
        /// 角色待動作的狀態
        /// 通常是動作優先及較低，先暫存的位置
        /// 通常角色正在休息時，優先級最高
        /// </summary>
        [SerializeField]
        protected WorkerState instructionState = WorkerState.None;

        /// <summary>
        /// 角色當前狀態
        /// </summary>
        public WorkerState CurState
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
                        data = default;
                        break;
                    case WorkerState.RunToGetThing:
                        break;
                    case WorkerState.Working:
                        //檢查材料是否足夠任務目標
                        //工作地點尚未被
                        break;
                    case WorkerState.PlaceToThing:
                        break;
                    case WorkerState.Break:
                        instructionState = value;
                        break;
                    case WorkerState.GoToDestination:
                        break;
                }
                if (curState != WorkerState.Break)
                {
                    curState = value;
                    Debug.Log("設置狀態=>" + value);
                }
                OnStateChange?.Invoke(value);
            }
            get
            {
                return curState;
            }
        }
        #region data

        /// <summary>
        /// 角色當前的目標地點 
        /// </summary>
        public PieceLand tarPlace;
        /// <summary>
        /// 當前需求道具
        /// </summary>
        public VolumeAndCount curRequestIngredient ;
        /// <summary>
        /// 需求道具(已獲得
        /// </summary>
        public List<VolumeAndCount> requestIngredientList=new List<VolumeAndCount>();
        /// <summary>
        /// 角色顯示在遊戲中的的實體皮膚
        /// </summary>
        public Worker skin;
        /// <summary>
        /// 玩家工作的數據
        /// </summary>
        public WorkerData data;

        /// <summary>
        /// 角色士氣值
        /// </summary>
        private float moraleValue = 100;
        #endregion

        #region public function
        public async UniTask Init()
        {
            CurState = WorkerState.Idle;
        }

        public async UniTask MoveChara(float angle) 
        {
            await move.MoveChara(angle);

        }

        /// <summary>
        /// 設置工作給角色
        /// </summary>
        /// <param name="_propose"></param>
        public void SetProposeToWorker(PieceLand.PieceLandData land, ProductionAndConsumption _propose, Planet.PlanetData workPlanet=null)
        {

            if (workPlanet == null) workPlanet = MainGameManager.Instance.curPlanet.aData;

            data = new WorkerData()
            {
                 curPlanetData=workPlanet,
                workPlaceData = land,
                propose = _propose
            };
            CurState = WorkerState.Working;
        }
        /// <summary>
        /// 設置工作給角色
        /// 蓋房子，做農場類生產  腳色不用真正做事，只要到達目的，不能被使喚其他工作就好
        /// </summary>
        /// <param name="_propose"></param>
        public void SetProposeToWorker(PieceLand.PieceLandData land, WorkerState state = WorkerState.GoToDestination, Planet.PlanetData workPlanet = null)
        {
            if (workPlanet == null) workPlanet = MainGameManager.Instance.curPlanet.aData;

            data = new WorkerData()
            {
                curPlanetData = workPlanet,
                workPlaceData = land,
            };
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
                case WorkerState.GoToDestination:
                    CurState = state;
                    break;
            }
            data = default;
        }

        #endregion





        /// <summary>
        /// 偵測目標地點是否更換
        /// 玩家刪除建築或蓋新建築會用到，需要更換目標地點
        /// </summary>
        private void DetectProposePlace() 
        {
            if (tarPlace == null)
            {
                
            }
        }


    }//------------class



    /// <summary>
    /// 玩家工作的基本資訊
    /// 換工作前基本不會變
    /// </summary>
    public struct WorkerData 
    {
        /// <summary>
        /// 角色當前所屬的星球
        /// </summary>
        public Planet.PlanetData curPlanetData ;
        /// <summary>
        /// 工作地點
        /// 會根據不同的建築會有不同的應對(農場類的到達地點就會結束)
        /// </summary>
        public PieceLand.PieceLandData workPlaceData;

        /// <summary>
        /// 目標
        /// </summary>
        public ProductionAndConsumption propose;

        

    }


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



}//-----------------namespace


