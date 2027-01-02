using Common.Support;
using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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

        public static List<WorkerStateData> workerDataList => Instance.workerManager.workerDataList;


        /// <summary>
        /// 關卡專屬物件池（直接引用，隨關卡建立與釋放）
        /// </summary>
        [SerializeField]
        private LevelObjectPool levelPool = null;

        public LevelObjectPool LevelPool => levelPool;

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
        /// 工作者管理員（掛載於同物件或由 Inspector 指派，不可對 MonoBehaviour 使用 new）
        /// </summary>
        public WorkerManager workerManager = null;

        #region data
        /// <summary>
        /// 星球列表
        /// </summary>
        public List<PlanetData> planetDataList = new List<PlanetData>();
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
            if (workerManager == null) workerManager = GetComponent<WorkerManager>();
            workerManager.Init(
                new WorkerManager.WorkerManagerFunc()
            {
                workerCount = 3,
                levelPool = levelPool
             }
                );
           await CreatePlant();
        }

        /// <summary>
        /// 回收關卡場上所有池化物件與特效（適合重開關卡或切換星球）
        /// </summary>
        public void ResetLevelObjects()
        {
            CommonFXPool.Instance?.ReturnAllActive();
            workerManager?.ReturnAllWorkers();
            if (curPlanet != null)
            {
                curPlanet.ReturnToPool();
                curPlanet = null;
            }
            levelPool?.ReturnAllActive();
        }

        /// <summary>
        /// 離開關卡時完整釋放關卡物件池與場景彈窗
        /// </summary>
        public void ReleaseLevel()
        {
            CommonFXPool.Instance?.ReturnAllActive();
            PlantPlanet.Common.PopupManager.Instance?.ReleaseScenePopups();
            workerManager?.ReturnAllWorkers();
            curPlanet = null;
            levelPool?.DisposeAll();
        }

        protected override void OnDestroy()
        {
            CommonFXPool.Instance?.ReturnAllActive();
            base.OnDestroy();
        }

        /// <summary>
        /// 生成星球
        /// </summary>
        private async UniTask CreatePlant()
        {
            var data = CreatePlanetData(Planet.PlanetSize.PieceOf8, TerrainKind.Snow,TerrainKind.Grass);

            curPlanet = levelPool.RentPlanet(gameParent, active: false);
            if (curPlanet == null) return;
            
           await curPlanet.Init(
               data,
               new Planet.PlanetFunc() 
            {
                levelPool = levelPool,
                OpenCreateArchitectureListPopup=UIManager.OpenArchitectureListPopup ,
                OpenCorrespondArchitecturePopup=UIManager.OpenCorrespondArchitecturePopup,
                 OpenArchInfoPopup=UIManager.OpenArchInfoPopup,
            });

        }

        /// <summary>
        /// 隨機生成星球數據(指定地形)
        /// </summary>
        private PlanetData CreatePlanetData(Planet.PlanetSize size, params TerrainKind[] terrains)
        {
            if (terrains.Contains(TerrainKind.All)) 
            {
                var arr = ((TerrainKind[])Enum.GetValues(typeof(TerrainKind))).ToList();
                arr.Remove(TerrainKind.All);
                arr.Remove(TerrainKind.None);
                terrains=arr.ToArray();
            }


            var planetData = new PlanetData
            (
               (uint)planetDataList.Count,
               size,
               terrains
            );

            planetDataList.Add(planetData);

            return planetData;
        }


        /// <summary>
        /// 生成星球數據
        /// </summary>
        private PlanetData CreatePlanetData(Planet.PlanetSize size, List<PieceLandData> pieceDatas) 
        {
            var planetData = new PlanetData
                (
                   (uint)planetDataList.Count,
                   size,
                   pieceDatas
                );

            planetDataList.Add(planetData);

            return planetData;
        }









    }


}
