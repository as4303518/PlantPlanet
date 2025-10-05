using Common.Support;
using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace PlantPlanet.Game
{
    /// <summary>
    /// 用來做主要調控與執行的MainGameManager  SingletonMonoBehaviour<MainGameManager>
    /// </summary>
    public partial class MainGameManager : SingletonMonoBehaviour<MainGameManager>
    {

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
        /// 星球列表
        /// </summary>
        public List<Planet.PlanetData> planetDataList = new List<Planet.PlanetData>();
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
           await CreatePlant();
        }

        /// <summary>
        /// 生成星球
        /// </summary>
        private async UniTask CreatePlant()
        {
            var data=new Planet.PlanetData();
            curPlanet=this.Spawn(PoolObjectType.Planet).GetComponent<Planet>();
            curPlanet.transform.SetParentAndInit(gameParent);
            
            planetDataList.Add(data);
           await curPlanet.Init(
               new Planet.PlanetData
               (
                   (uint)planetDataList.Count,
                   Planet.PlanetSize.PieceOf8,
                   new List<PieceLand.PieceLandData>()
               ),
               new Planet.PlanetFunc() 
            {
                OpenCreateArchitectureListPopup=UIManager.OpenArchitectureListPopup ,
                OpenCorrespondArchitecturePopup=UIManager.OpenCorrespondArchitecturePopup,
                 OpenArchInfoPopup=UIManager.OpenArchInfoPopup,
            }
               );
        }


    }


}
