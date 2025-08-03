using Cysharp.Threading.Tasks;
using PlantPlanet.User;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;


namespace PlantPlanet.Game
{
    /// <summary>
    /// 用來做主要調控與執行的MainGameManager  SingletonMonoBehaviour<MainGameManager>
    /// </summary>
    public partial class MainGameManager : SingletonMonoBehaviour<MainGameManager>
    {
        /// <summary>
        /// 整個遊戲執行的母物件
        /// </summary>
        [SerializeField] private Transform gameParent;
        /// <summary>
        /// 當前的行星
        /// </summary>
        public Planet curPlanet = null;
        /// <summary>
        /// UI控制管理員
        /// </summary>
        [SerializeField]
        private MainGameUIManager UIManager = null;



        void Start()
        {
            Init().Forget();
        }

        private new  async UniTask Init() 
        {
            MUser.Init();
            FakeParamData();
            UIManager.Init();
            CreatePlant();
            await UniTask.Yield();
        } 

        /// <summary>
        /// 生成星球
        /// </summary>
        private void CreatePlant()
        {
            
            curPlanet=new GameObject("",typeof(Planet)).GetComponent<Planet>();
            curPlanet.name = "Plant";
            curPlanet.transform.SetParent(gameParent);
            curPlanet.Init(new Planet.PlanetFunc() 
            {
                OpenCreateArchitectureListPopup=UIManager.OpenArchitectureListPopup 
            }
            ) .Forget();
        }

    }


}
