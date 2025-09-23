using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Cysharp.Threading.Tasks;
using PlantPlanet.Support;
using Common.Support;
using static PlantPlanet.Game.Planet.PlanetFunc;
using PlantPlanet.Expansion;
using System.Linq;
using DG.Tweening;
using System.Threading;
using static PlantPlanet.Game.ImproveArch;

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
        /// <summary>
        /// 土地效果遮罩
        /// </summary>
        [SerializeField]
        private SpriteRenderer mRenderer;

        //建築資訊
        //由土地生成建築?



        #region prefab & data

        /// <summary>
        /// 當前的建築物
        /// </summary>
        public Architecture curArchitectureObj = default;

        /// <summary>
        /// 當前的建造
        /// </summary>
        public BuildingUnderConstruction curBuildingUnderConstructionObj = default;




        /// <summary>
        /// 獲得該土地的當前建築
        /// </summary>
        public Architecture GetCurArchitectureObject => curArchitectureObj;

        /// <summary>
        /// 獲得當前土地的建築類型
        /// </summary>
        public ArchitectureType GetCurArchType =>curArchitectureObj ? curArchitectureObj.Kind.GetArchitectureType() : ArchitectureType.None;
        /// <summary>
        /// 獲得弧度
        /// </summary>
        public float GetRadian => mFunc.radian;

        /// <summary>
        /// 自然資源(會被挖光 會以建築的形式做分類
        /// </summary>
        private IngredientData naturalSource;//到時候應該會是包含這個資料的建築

        public TerrainKind landType=>mFunc.landType;

        /// <summary>
        /// 土地位於的角度
        /// </summary>
        public float anglePosition { get { return mFunc.angleToZ; } }
        /// <summary>
        /// 是否會阻礙通行
        /// </summary>
        private bool obstacle = false;
        /// <summary>
        /// 是否為障礙物
        /// </summary>
        public bool getObstacle { get { return obstacle; } }
        /// <summary>
        /// UI控制
        /// </summary>
        [SerializeField]
        private PieceUIDisplay pieceUI = null;



        private LandState State
        {
            set
            {

                switch (value)
                {
                    case LandState.None:
                        ClearCurArchitecture();
                        ClearCurBuildArchitecture();
                        pieceUI.SetPieceBtn(() => mFunc.OpenCreateArchitectureListPopup(this).Forget());
                        break;
                    case LandState.BuildingConstruction:
                        //正在建造建築時的資訊視窗(分配工人，增加建造速度)
                        pieceUI.SetPieceBtn();
                        break;
                    case LandState.HaveArchitecture:
                        //已完成建築時，開啟建築面板
                        pieceUI.SetPieceBtn(()=> SetHaveArchitectureSetPieceUIBtn());
                        break;
                    case LandState.ArchitectureLevelUp:
                        //顯示新增的按鈕
                        
                        break;
                }

            }
        }

        private CancellationTokenSource tweenToken= new CancellationTokenSource();


        private PieceLandFunc mFunc;

        #endregion
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="_data"></param>
        /// <returns></returns>
        public async UniTask Init(PieceLandFunc _data)
        {
            mFunc = _data;
            UpdateData();
            await UpdateUI();
            pieceUI.Init(new PieceUIDisplayFunc(mFunc.angleToZ,mRenderer.sprite)) ;
            State = LandState.None;
            
        }

        /// <summary>
        /// 數據更新
        /// </summary>
        private void UpdateData()
        {
            //var modification = mFunc.landType ;
           //  landType = (TerrainKind)Enum.Parse(typeof(TerrainKind), Enum.GetNames(typeof(TerrainKind))[modification]);
        }
        /// <summary>
        /// UI更新
        /// (根據不同的星球大小，調整生成建築的大小與高度，攝影機zoom的大小也必須調整)
        /// </summary>
        /// <returns></returns>
        private async UniTask UpdateUI()
        {
            transform.eulerAngles = new Vector3(0, 0, mFunc.angleToZ);
            Sprite radianSpr = null;
            Color pieceCol = Color.white;

            await LoadAssetManager.LoadAsset<Sprite>
                (
                ResourcesPath.ImagePath + string.Format("Piece/Mask/Radian{0}.png",(360f/(uint)mFunc.size)), 
                res => radianSpr = res
                );
            mRenderer.sprite = radianSpr;

            await SetPieceTerrain(mFunc.landType);
        }
        /// <summary>
        /// 設置當前土地的地形
        /// </summary>
        /// <param name="kind"></param>
        /// <param name="style"></param>
        /// <returns></returns>
        public async UniTask SetPieceTerrain(TerrainKind kind,MaskObj.MaskObjStyle style= MaskObj.MaskObjStyle.None) 
        {
            if(tweenToken!=null)tweenToken.Cancel();
            tweenToken = new CancellationTokenSource();
            Color pieceCol = Color.white;
            switch (kind)
            {
                case TerrainKind.Wild:
                    pieceCol = Color.yellow;
                    break;
                case TerrainKind.Grass:
                    pieceCol = Color.green;
                    break;
                case TerrainKind.Forest:
                    pieceCol = new Color(0, 0.55f, 0, 1);
                    break;
                case TerrainKind.RockyGround:
                    obstacle = true;
                    pieceCol = Color.gray;
                    break;
            }

            if (style!= MaskObj.MaskObjStyle.None)
            {
                mRenderer.tSpriteMaterialEffect(style,token:tweenToken,dur:1.6f).Forget();
                mRenderer.color = pieceCol;
                await UniTask.WaitForSeconds(1);
            }
            else
            {
                mRenderer.color = pieceCol;
            }
        }
        /// <summary>
        ///  ///生成建造建築中
        /// </summary>
        public void CreateBuildingConstruction(ArchitectureKind kind,byte _level)
        {
            
            // var sp = Instantiate(buildingConstructionPrefab,transform);
            var sp = this.Spawn( PoolObjectType.BuildingConstruction);
            sp.transform.SetParentAndInit(architecturePoint);
            curBuildingUnderConstructionObj = sp.GetComponent<BuildingUnderConstruction>();
            var maxValue = kind.GetArchitectureBuildTime(_level);
            sp.GetComponent<BuildingUnderConstruction>()
                .Init(new BuildingUnderConstruction.BuildingUnderConstructionFunc() 
                {
                     preBuildArch=kind,
                      level=_level,
                    calcDateTime = new CalculateTime(maxValue),
                     buildingComplete=()=>CreateArchitecture(kind,_level).Forget(),
                      
                });
            sp.gameObject.SetActive(true);
            State = LandState.BuildingConstruction;
        }
        /// <summary>
        /// 生成建築
        /// </summary>
        /// <param name="kind"></param>
        private async UniTask CreateArchitecture(ArchitectureKind kind,byte level) 
        {
            //根據類型生成建築prefab
            //調整星球大小調整建築大小
            if (curArchitectureObj != null) ClearCurArchitecture();
            if (curBuildingUnderConstructionObj != null) ClearCurBuildArchitecture();
            //var type = ArchitectureFixedData.GetArchitectureType(kind);
            var type = kind.GetArchitectureType();
            switch (type)
            {
                case ArchitectureType.Production:
                case ArchitectureType.Fabrication:

                    if (ArchitectureFixedData.SpecialProductionArchitecture.Contains(kind))
                    curArchitectureObj = (Architecture)this.Spawn(PoolObjectType.FarmProductionArch);
                    else
                    curArchitectureObj =(Architecture)this.Spawn(PoolObjectType.ProductionArch);

                    curArchitectureObj.transform.SetParentAndInit(architecturePoint);
                    await curArchitectureObj.GetComponent<ProductionArch>()
                        .Init(
                        new ProductionArch.ProductionArchFunc(this,kind,level,mFunc.OpenCorrespondArchitecturePopup)
                        );
                    break;
                case ArchitectureType.Consume:
                    curArchitectureObj = (Architecture)this.Spawn(PoolObjectType.ConsumeArch);
                    curArchitectureObj.transform.SetParentAndInit(architecturePoint);
                    curArchitectureObj.GetComponent<ConsumeArch>().Init(new ConsumeArch.ConsumeArchFunc(this, kind, level)).Forget();
                    break;
                case ArchitectureType.ImproveProduct:
                case ArchitectureType.ImproveSpeed:
                case ArchitectureType.ImproveMorale:

                    curArchitectureObj = (Architecture)this.Spawn(PoolObjectType.ImproveArch);
                    curArchitectureObj.transform.SetParentAndInit(architecturePoint);
                    curArchitectureObj.GetComponent<ImproveArch>().Init(new ImproveArchFunc(
                        this,
                        kind,
                        level,
                        mFunc.OpenCorrespondArchitecturePopup,
                        MainGameManager.Instance.GetEffectTotalValue,
                        MainGameManager.Instance.RefreshEffectValue
                        )).Forget();

                    break;
                case ArchitectureType.Store:
                    curArchitectureObj = (Architecture)this.Spawn(PoolObjectType.StoreArch);
                    break;
                case ArchitectureType.Decorate:
                    break;
                default:
                    Debug.Log("規格外的建築=>"+kind);
                    break;
            }
            State = LandState.HaveArchitecture;
            Debug.Log("生成建築=>"+kind.ToString());
        
        }

        private void StopBuild(byte level) 
        {
            ClearCurBuildArchitecture();
            if (level <= 1)RecycleArchitecture();
        }



        /// <summary>
        /// 設定當有建築時，點選土地UI的反饋
        /// </summary>
        private void SetHaveArchitectureSetPieceUIBtn()
        {
            if (curArchitectureObj == null) 
            {
                Debug.LogWarning("Theoretically, it is impossible to have no buildings=>"+curArchitectureObj);
                return;
            }
            mFunc.OpenCorrespondArchitecturePopup(curArchitectureObj);
        
        }

        /// <summary>
        /// 獲得當前建築的影響值
        /// 因為其他非當前星球的只需要拿全域
        /// </summary>
        public EffectAdditionValue[] GetCurArchEffectValue(bool justGlobal=false) 
        {
            if (curArchitectureObj == null) return null;
            if (curArchitectureObj.Kind.GetArchitectureType() switch
            {
                ArchitectureType.ImproveProduct => true,
                ArchitectureType.ImproveMorale => true,
                ArchitectureType.ImproveSpeed => true,
                _ => false
            })
                return !justGlobal?
                    curArchitectureObj.GetComponent<ImproveArch>().GetEffectValueArray():
                    curArchitectureObj.GetComponent<ImproveArch>().GetEffectValueArray().
                    Where(v=>v.global==true).ToArray();
            else
                return null;
        }

        public void SetRecycleState(LandState state = LandState.None) 
        {
            switch (state) 
            {
            case LandState.None:
                    curArchitectureObj?.ReturnToPool();
                    curBuildingUnderConstructionObj?.ReturnToPool();
                    curArchitectureObj = null;
                    curBuildingUnderConstructionObj = null;
                    break;
            
            }
        
        
        }


        /// <summary>
        /// 回收建築
        /// </summary>
        public void RecycleArchitecture() 
        {
            State= LandState.None;
        }

        private void ClearCurArchitecture() 
        {
            curArchitectureObj?.ReturnToPool();
            curArchitectureObj = null;
        }

        /// <summary>
        /// 回收建造建築
        /// </summary>
        public void ClearCurBuildArchitecture()
        {
            curBuildingUnderConstructionObj?.OnClickDestoryArchitecture();
            curBuildingUnderConstructionObj = null;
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
            public TerrainKind landType;
            /// <summary>
            /// 材料種類
            /// </summary>
            public IngredientData naturalSource;
            /// <summary>
            /// z軸角度
            /// </summary>
            public float angleToZ;
            /// <summary>
            /// 弧度 10片
            /// </summary>
            public PlanetSize size;
            /// <summary>
            /// 弧度 45 36
            /// </summary>
            public float radian;
            /// <summary>
            /// 點選土地
            /// </summary>
            public Func<PieceLand, UniTask> OpenCreateArchitectureListPopup;
            /// <summary>
            /// 開啟對應的建築功能彈窗
            /// </summary>
            public Func<Architecture, UniTask> OpenCorrespondArchitecturePopup;


            public PieceLandFunc(
                int _landType, IngredientData _naturalSource, float _angle,float _radian,
                PlanetSize _size, Func<PieceLand, UniTask> _OpenCreateArchitectureListPopup,
                Func<Architecture, UniTask> _OpenCorrespondArchitecturePopup
                )
            {
                landType = (TerrainKind)Enum.ToObject(typeof(TerrainKind), _landType);
                naturalSource = _naturalSource;
                angleToZ = _angle;
                radian = _radian;
                size = _size;
                OpenCreateArchitectureListPopup = _OpenCreateArchitectureListPopup;
                OpenCorrespondArchitecturePopup=_OpenCorrespondArchitecturePopup;
             }

        }


    }
    /// <summary>
    /// 土地種類
    /// </summary>
    public enum TerrainKind
    {
        None,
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
    public enum LandState 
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
        HaveArchitecture,
        /// <summary>
        /// 建築升等
        /// 維持原建築功能，新增按鈕給玩家派遣工人與查看建築升等情況
        /// </summary>
        ArchitectureLevelUp
    
    }
   


}//-- PlantPlanet.Game
