using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Cysharp.Threading.Tasks;
using UnityEngine.Playables;
using PlantPlanet.Support;
using Common.Support;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 每片土地的腳本
    /// </summary>
    /// 
    public class PieceLand : PoolObject
    {
        /// <summary>
        /// 建造建築點
        /// </summary>
        [SerializeField]
        private Transform architecturePoint;

        //建築資訊
        //由土地生成建築?

        /// <summary>
        /// 土地種類(可改變
        /// </summary>
        public LandKind landType;

        /// <summary>
        /// 自然資源(會被挖光 會以建築的形式做分類
        /// </summary>
        private IngredientData naturalSource;//到時候應該會是包含這個資料的建築
        /// <summary>
        /// 土地位於的角度
        /// </summary>
        public float anglePosition { get { return aData.angleToZ; } }
        /// <summary>
        /// 是否會阻礙通行
        /// </summary>
        private bool obstacle = false;

        public bool getObstacle { get { return obstacle; } }
        /// <summary>
        /// UI控制
        /// </summary>
        [SerializeField]
        private PieceUIDisplay pieceUI = null;

        private LandState state{
            set{

                switch (value) 
                {
                case LandState.None:
                        break;
                case LandState.BuildingConstruction:
                        break;
                 case LandState.HaveArchitecture:
                        break;

                }
            
            }
        }



        #region prefab
        [SerializeField]
        private GameObject buildingConstructionPrefab = null;

        private PieceLandFunc aData;

        #endregion
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="_data"></param>
        /// <returns></returns>
        public async UniTask Init(PieceLandFunc _data)
        {
            aData = _data;
            UpdateData();
            await UpdateUI();
            await pieceUI.Init(new PieceUIDisplayFunc(aData.radian,aData.angleToZ,OpenArchitectureListPopup)) ;
        }

        /// <summary>
        /// 數據更新
        /// </summary>
        private void UpdateData()
        {
            var modification = aData.landType ;
            landType = (LandKind)Enum.Parse(typeof(LandKind), Enum.GetNames(typeof(LandKind))[modification]);
        }
        /// <summary>
        /// UI更新
        /// </summary>
        /// <returns></returns>
        private async UniTask UpdateUI()
        {
            Sprite whiteCircle = null;
            Sprite resQuestMask = null;
            Color pieceCol = Color.white;

            await LoadAssetManager.LoadAsset<Sprite>
                (
                ResourcesPath.ImagePath + string.Format("Piece/Mask/Radian{0}.png",aData.radian), 
                res => resQuestMask = res
                );
            await LoadAssetManager.LoadAsset<Sprite>
                (
                ResourcesPath.ImagePath + "Piece/Mask/Circle.png", 
                res => whiteCircle = res
                );

            var modification = aData.landType ;

            switch (modification)
            {
                case (int)LandKind.Wild:
                    pieceCol = Color.yellow;
                    break;
                case (int)LandKind.Grass:
                    pieceCol = Color.green;
                    break;
                case (int)LandKind.Forest:
                    pieceCol = new Color(0,0.55f,0,1);
                    break;
                case (int)LandKind.RockyGround:
                    obstacle = true;
                    pieceCol = Color.gray;
                    break;
            }

            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            sr.sprite = whiteCircle;
            sr.color = pieceCol;
            sr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;

            SpriteMask sm = GetComponent<SpriteMask>();
            sm.sprite = resQuestMask;
            sm.alphaCutoff = 0.273f;


        }

        /// <summary>
        ///  ///生成建造建築中
        /// </summary>
        public void CreateBuildingConstruction(ArchitectureKind kind)
        {
            // var sp = Instantiate(buildingConstructionPrefab,transform);
            var sp = ObjectPoolManager.Instance.Spawn( ObjectPoolManager.PoolObjectType.BuildingConstruction);
            var maxValue = ArchitectureFixedData.GetArchitectureBuildTime(kind, 1);
            sp.GetComponent<BuildingUnderConstruction>()
                .Init(new BuildingUnderConstruction.BuildingUnderConstructionFunc() 
                {
                    calcDateTime = new CalculateTime(maxValue),
                     buildingComplete=()=>CreateArchitecture(kind)
                });


        }
        /// <summary>
        /// 生成建築
        /// </summary>
        /// <param name="kind"></param>
        private void CreateArchitecture(ArchitectureKind kind) 
        { 
            //根據類型生成建築prefab
        
        
        }


        /// <summary>
        /// 生成建築到土地上
        /// </summary>
        /// <returns></returns>
        public void OpenArchitectureListPopup()
        {
            //部分土地無法點擊，無法使用，出現彈窗
            //如果已經有房子了，那就是房屋資訊
            
            aData.OpenCreateArchitectureListPopup(this).Forget();
        }

        //必須做ingredient的硬資料 分類哪些是障礙物,哪些是甚麼種類之類


        //建築或資源樣貌(可能是自然資源的石頭之類或樹


        /// <summary>
        /// 土地加載后所需的資料
        /// </summary>
        public struct PieceLandFunc
        {
            /// <summary>
            /// 土地種類(含顏色跟enum
            /// </summary>
            public int landType;
            /// <summary>
            /// 材料種類
            /// </summary>
            public IngredientData naturalSource;
            /// <summary>
            /// z軸角度
            /// </summary>
            public float angleToZ;
            /// <summary>
            /// 弧度 45 36
            /// </summary>
            public float radian;
            /// <summary>
            /// 點選土地
            /// </summary>
            public Func<PieceLand, UniTask> OpenCreateArchitectureListPopup;


            public PieceLandFunc(int _landType, IngredientData _naturalSource, float _angle,float _radian, Func<PieceLand, UniTask> _OpenCreateArchitectureListPopup)
            {
                landType = _landType;
                naturalSource = _naturalSource;
                angleToZ = _angle;
                radian = _radian;
                OpenCreateArchitectureListPopup = _OpenCreateArchitectureListPopup;
             }

        }


    }
    /// <summary>
    /// 土地種類
    /// </summary>
    public enum LandKind
    {
        /// <summary>
        /// 全部都適合
        /// </summary>
        All,
        /// <summary>
        /// 草原(農場，畜牧業)
        /// </summary>
        Grass,
        /// <summary>
        /// 荒野(適合開採石頭，做製造類建築)
        /// </summary>
        Wild,
        /// <summary>
        /// 森林(砍樹，做製造類建築)
        /// </summary>
        Forest,
        /// <summary>
        /// 礦洞(開採進階礦場)
        /// </summary>
        RockyGround,
        /// <summary>
        /// 雪地(適合做倉庫，可以存放特別多東西，特殊建築也有加乘)
        /// </summary>
        Snow,
        /// <summary>
        /// 阻礙
        /// </summary>
        Obstacle
    }
    /// <summary>
    /// 土地狀態
    /// </summary>
    enum LandState 
    { 
        /// <summary>
        /// 無
        /// </summary>
        None,
        /// <summary>
        /// 建造中
        /// </summary>
        BuildingConstruction,
        /// <summary>
        /// 有建築
        /// </summary>
        HaveArchitecture
    
    }
   


}//-- PlantPlanet.Game
