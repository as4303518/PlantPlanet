using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.User;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Pool;


namespace PlantPlanet.Game
{
    /// <summary>
    /// 用來做主要調控與執行的MainGameManager  SingletonMonoBehaviour<MainGameManager>
    /// </summary>
    public partial class MainGameManager : SingletonMonoBehaviour<MainGameManager>
    {
        /// <summary>
        /// 星球列表
        /// </summary>
        public List<Planet> planetList = new List<Planet>();

        /// <summary>
        /// 當前的行星
        /// </summary>
        public Planet curPlanet = null;
        [SerializeField]
        /// <summary>
        /// 關注管理員
        /// </summary>
        private FocusManager focusManager = null;

        public Action<PieceLand> GetFocus=>focusManager.GetFocus;

        public PieceLand focusLand => focusManager.land;

        /// <summary>
        /// 整個遊戲執行的母物件
        /// </summary>
        [SerializeField] private Transform gameParent;
        /// <summary>
        /// UI控制管理員
        /// </summary>
        [SerializeField]
        private MainGameUIManager UIManager = null;
        /// <summary>
        /// 工作者管理員
        /// </summary>
        public WorkerManager workerManager = new WorkerManager();

        #region data

        /// <summary>
        /// 攝影機旋轉視角的角度 
        /// 顯示土地UI正確角度用
        /// </summary>
        public Transform perspectiveObj => UIManager.rotatePlanetUI.perspectiveObj;

        #endregion


        public new  async UniTask Init() 
        {

            FakeParamData();
            UIManager.Init();
            focusManager.Init();
            workerManager.Init(new WorkerManager.WorkerManagerFunc()
            {
                workerCount=3
            });
        }

        private async UniTask CalcTime(string str) 
        {
            while (true) 
            {
                await UniTask.Yield();
                Debug.Log("測試結果=>"+str);
            }
        } 


        /// <summary>
        /// 生成星球
        /// </summary>
        private async UniTask CreatePlant()
        {
            curPlanet=this.Spawn(PoolObjectType.Planet).GetComponent<Planet>();
            curPlanet.transform.SetParentAndInit(gameParent);
            planetList.Add(curPlanet);
           await curPlanet.Init(new Planet.PlanetFunc() 
            {
                size= Planet.PlanetFunc.PlanetSize.PieceOf8,
                OpenCreateArchitectureListPopup=UIManager.OpenArchitectureListPopup ,
                OpenCorrespondArchitecturePopup=UIManager.OpenCorrespondArchitecturePopup,
                 OpenArchInfoPopup=UIManager.OpenArchInfoPopup,

            });
        }


    }


}
