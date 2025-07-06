using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;


namespace PlantPlanet.Game
{

    public class MainGameManager : MonoBehaviour
    {
        /// <summary>
        /// 存放遊戲obj的母物件
        /// </summary>
        [SerializeField] private Transform gameParent;
        /// <summary>
        /// 遊戲執行的實例
        /// </summary>
        public static MainGameManager Instance = null;
        /// <summary>
        /// 當前遊戲的展示星球
        /// </summary>
        public Planet curPlanet = null;
        /// <summary>
        /// 管理整個遊戲UI運作
        /// </summary>
        [SerializeField]
        private MainGameUIManager UIManager = null;



        void Start()
        {
            DontDestoryInstance();
            UIManager.Init();
            CreatePlant();

        }
        /// <summary>
        /// 生成星球並初始化
        /// </summary>
        private void CreatePlant()
        {
            
            curPlanet=new GameObject("",typeof(Planet)).GetComponent<Planet>();
            curPlanet.name = "Plant";
            curPlanet.transform.SetParent(gameParent);
            curPlanet.Init(new Planet.PlanetFunc()).Forget();
        }

        /// <summary>
        /// 判斷實例狀態
        /// </summary>
        private void DontDestoryInstance()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(this);
            }
        }

    }
    /// <summary>
    /// 遊戲模式
    /// </summary>
    public enum GameMode
    {
        /// <summary>
        /// npc聊天，解鎖東西，遊戲互動
        /// </summary>
        None,
        /// <summary>
        /// 家園模式
        /// </summary>
        HomeLand,
        /// <summary>
        /// 任務模式
        /// </summary>
        Task,



    }

}
