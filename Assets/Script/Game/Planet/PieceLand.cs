using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Cysharp.Threading.Tasks;
using Common.Support;
using PlantPlanet.Expansion;
using System.Linq;
using System.Threading;
using static PlantPlanet.Game.ImproveArch;
using PlantPlanet.User;
using Unity.VisualScripting;
using static PlantPlanet.Game.ExtraAddition;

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
        ///  計算加乘類型
        /// </summary>
        public ArchitectureType GetCurArchType =>curArchitectureObj ? curArchitectureObj.Kind.GetArchitectureType() : ArchitectureType.None;

        /// <summary>
        /// 獲得弧度
        /// </summary>
        public float GetRadian => aData.radian;
        /// <summary>
        /// 當前土地
        /// </summary>
        public TerrainKind landType=>aData.landType;

        /// <summary>
        /// 土地位於的角度
        /// </summary>
        public float anglePosition { get { return aData.angleToZ; } }
        /// <summary>
        /// 是否會阻礙通行
        /// </summary>
        private bool obstacle = false;
        /// <summary>
        /// 是否為障礙物
        /// </summary>
        public bool getObstacle { get { return obstacle; } }
        /// <summary>
        /// 被關注
        /// 展開隱藏的UI
        /// </summary>
        private bool isFocus;

        #region data


        /// <summary>
        /// 建築資訊按鈕設定
        /// </summary>
        private ButtonFunctionPackage ArchInfoBtnSetting(Architecture curArch)
        { 
            return new  ButtonFunctionPackage()
            {
               // displayStr = UICodeName.ArchitectureInfo,
                displayStr = UICodeName.None,
                btnSprPath = "ExclamationMarkSquareBtn",
                OnClickCb = () =>
                {
                    mFunc.OpenArchInfoPopup(this, curArch).Forget();
                }
            };
        }
        /// <summary>
        /// 建築功能按鈕設定
        /// </summary>
        private ButtonFunctionPackage ArchFunctionBtnSetting => new ButtonFunctionPackage()
        {
            //displayStr = UICodeName.ArchFunction,
            displayStr = UICodeName.None,
            btnSprPath = "FunctionBtn",
            OnClickCb = () => mFunc.OpenCorrespondArchitecturePopup(curArchitectureObj).Forget()
        };

        /// <summary>
        /// 建築資訊按鈕設定
        /// </summary>
        private ButtonFunctionPackage CancelBuildBtnSetting => new ButtonFunctionPackage()
        {
            //displayStr = UICodeName.CancelBuilding,
            displayStr = UICodeName.None,
            btnSprPath = "CancelBtn",
            OnClickCb = () => StopBuild()
        };
        #endregion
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
                        MainGameManager.Instance.GetFocus(null);
                        pieceUI.SetPieceBtn(() =>
                        {
                            MainGameManager.Instance.GetFocus(null);
                            mFunc.OpenCreateArchitectureListPopup(this).Forget(); 
                        });
                        break;
                    case LandState.BuildingConstruction:
                        //正在建造建築時的資訊視窗(分配工人，增加建造速度)
                        SetBuildingConstructionStateBtn();
                        pieceUI.SetPieceBtn(() => MainGameManager.Instance.GetFocus(this));
                        break;
                    case LandState.HaveArchitecture:
                        //已完成建築時，開啟建築面板
                        ClearCurBuildArchitecture();
                        SetHaveArchitectureStateBtn();
                        pieceUI.SetPieceBtn(()=> MainGameManager.Instance.GetFocus(this));
                        break;
                    case LandState.ArchitectureLevelUp:
                        SetArchitectureLevelUpStateBtn();
                        pieceUI.SetPieceBtn(() => MainGameManager.Instance.GetFocus(this));
                        //顯示新增的按鈕
                        //SetArchitectureLevelUpSetPieceUIBtn();
                        break;
                }

            }
        }

        private CancellationTokenSource tweenToken= new CancellationTokenSource();
        /// <summary>
        /// 數據類型
        /// </summary>
        public PieceLandData aData;

        private PieceLandFunc mFunc;

        #endregion

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="mFunc"></param>
        /// <returns></returns>
        public async UniTask Init(PieceLandData data,PieceLandFunc mFunc)
        {
            
            aData = data;
            this.mFunc = mFunc;
            await UpdateUI();
            await JudgeState();
            pieceUI.Init(new PieceUIDisplayFunc(aData.angleToZ, mRenderer.sprite)) ;
            State = LandState.None;
            
        }
        /// <summary>
        /// UI更新
        /// (根據不同的星球大小，調整生成建築的大小與高度，攝影機zoom的大小也必須調整)
        /// </summary>
        /// <returns></returns>
        private async UniTask UpdateUI()
        {
            transform.eulerAngles = new Vector3(0, 0, aData.angleToZ);

            await SetPieceTerrain(aData.landType);
        }
        /// <summary>
        /// 判斷土地預設狀態
        /// </summary>
        private async UniTask JudgeState() 
        {
            switch (aData.archKind) 
            {
                case ArchitectureKind.None:
                    State = LandState.None;
                    break;
                default:
                    await CreateArchitecture(aData.archKind, aData.archData.Level,false);
                    State = LandState.HaveArchitecture;
                    break;
            }
        
        }

        /// <summary>
        /// 設置當前土地的地形
        /// </summary>
        /// <param name="kind"></param>
        /// <param name="style">如果不要效果直接設置的話 就none (星球生成時會用到)</param>
        /// <returns></returns>
        public async UniTask SetPieceTerrain(TerrainKind kind,MaskObj.MaskObjStyle style= MaskObj.MaskObjStyle.None) 
        {

            if(tweenToken!=null)tweenToken.Cancel();
            tweenToken = new CancellationTokenSource();
            Sprite origineSpr = mRenderer.sprite;
            await kind.GetTerrainLandPiece((int)aData.radian, spr => mRenderer.sprite=spr);

            aData.landType= kind;

            if (style!= MaskObj.MaskObjStyle.None)
            {
                await mRenderer.tDissolve(origineSpr,token:tweenToken,dur:1.6f);
            }
        }

        #region 設定土地的生成 

        /// <summary>
        ///  生成建造建築中
        /// </summary>
        public async UniTask CreateBuildingConstruction(bool isLevelUp,ArchitectureKind kind,byte _level)
        {

            await CreateBuildingConstruction(isLevelUp,kind, _level,()=>CreateArchitecture(kind, _level).Forget());
        }
        /// <summary>
        ///  ///生成建造建築中
        /// </summary>
        public async UniTask CreateBuildingConstruction(bool isLevelUp,ArchitectureKind kind, byte _level,Action _buildComplete)
        {
            var maxValue = kind.GetArchitectureBuildTime(_level);
            var levelUpConsume = kind.GetArchitectureConsumeInfo(_level).levelUpConsume;

            //####open
           /* if (!MUser.mUserData.ProductPacCondition(levelUpConsume))
            {
                TipManager.Instance.Release(UICodeName.BuildFail);
                return;
            }*/

            var sp = this.Spawn(PoolObjectType.BuildingConstruction);
            sp.transform.SetParentAndInit(architecturePoint);
            curBuildingUnderConstructionObj = sp.GetComponent<BuildingUnderConstruction>();

            await sp.GetComponent<BuildingUnderConstruction>() .Init(
                new BuildingUnderConstruction.BuildingUnderConstructionData() 
                {
                  Kind= kind,
                  Level=_level
                },
                
                
                new BuildingUnderConstruction.BuildingUnderConstructionFunc()
                {
                    isLevelUp = isLevelUp,
                    preBuildArch = kind,
                    level = _level,
                    requestIngredient = levelUpConsume,
                    calcDateTime = new CalculateTime(maxValue),
                    buildingComplete = _buildComplete,
                    openPieceLandFunctionBtnPopup = () => MainGameManager.Instance.GetFocus(this)

                });
            sp.gameObject.SetActive(true);

            if(curArchitectureObj!=null)
            State = LandState.ArchitectureLevelUp;
            else
            State = LandState.BuildingConstruction;
        }
        /// <summary>
        /// 生成建築
        /// </summary>
        /// <param name="kind"></param>
        /// <param name="level"></param>
        /// <param name="tweenIn">是否讓建築加載動畫(如果是預設 則不用</param>
        /// <returns></returns>
        private async UniTask CreateArchitecture(ArchitectureKind kind,byte level,bool tweenIn=true) 
        {
            //根據類型生成建築prefab
            //調整星球大小調整建築大小
            if (curArchitectureObj != null) ClearCurArchitecture();
            if (curBuildingUnderConstructionObj != null) ClearCurBuildArchitecture();

            pieceUI.ClearPieceDisplayState();
            var type = kind.GetArchitectureType();
            var data = aData.CreateArchitectureData(kind, level);
            switch (type)
            {
                case ArchitectureType.Production:
                case ArchitectureType.Fabrication:

                    if (ArchitectureFixedData.SpecialProductionArchitecture.Contains(kind))
                    {
                        curArchitectureObj = (Architecture)this.Spawn(PoolObjectType.FarmProductionArch);
                        curArchitectureObj.transform.SetParentAndInit(architecturePoint);
                        await curArchitectureObj.GetComponent<FarmProductionArch>()
                            .Init(data as FarmProductionArch.FarmProductionArchData,
                            new ProductionArch.ProductionArchFunc(
                                this,
                                () => MainGameManager.Instance.GetFocus(this),
                                tweenIn
                                )
                            );
                    }
                    else
                    {
                        curArchitectureObj = (Architecture)this.Spawn(PoolObjectType.ProductionArch);
                        curArchitectureObj.transform.SetParentAndInit(architecturePoint);
                        await curArchitectureObj.GetComponent<ProductionArch>()
                            .Init(data as ProductionArch.ProductionArchData,
                            new ProductionArch.ProductionArchFunc(
                                this,
                                () => MainGameManager.Instance.GetFocus(this),
                                tweenIn
                                )
                            );
                    }

                    break;
                case ArchitectureType.Consume:
                    curArchitectureObj = (Architecture)this.Spawn(PoolObjectType.ConsumeArch);
                    curArchitectureObj.transform.SetParentAndInit(architecturePoint);
                    curArchitectureObj.GetComponent<ConsumeArch>().Init(
                        data as ConsumeArch.ConsumeArchData,
                        new ConsumeArch.ConsumeArchFunc(this, tweenIn)
                        ).Forget();
                    break;
                case ArchitectureType.ImproveProduct:
                case ArchitectureType.ImproveSpeed:
                case ArchitectureType.ImproveMorale:

                    curArchitectureObj = (Architecture)this.Spawn(PoolObjectType.ImproveArch);
                    curArchitectureObj.transform.SetParentAndInit(architecturePoint);
                    curArchitectureObj.GetComponent<ImproveArch>().Init(
                        data as ImproveArchData,
                        new ImproveArchFunc(
                        this,
                        () => MainGameManager.Instance.GetFocus(this),
                        MainGameManager.Instance.RefreshEffectValue,
                        tweenIn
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
        
            if(type!= ArchitectureType.Consume)
            State = LandState.HaveArchitecture;

            Debug.Log("生成建築=>"+kind.ToString());
        
        }

        #endregion

        #region 設定土地狀態遷換後的按鈕

        /// <summary>
        /// 當前建築的升級
        /// </summary>
        /// <returns></returns>
        public void CurArchitectureLevelUp(Action levelUpCb) 
        {
            CreateBuildingConstruction(
                true,
                curArchitectureObj.Kind,
                (byte)(curArchitectureObj.Level + 1),
                () => 
                {
                    levelUpCb?.Invoke();
                    State = LandState.HaveArchitecture;
                }
                ).Forget();
           // State = LandState.ArchitectureLevelUp;
        }

        /// <summary>
        /// 設置建造時的按鈕選項
        /// </summary>
        private void SetBuildingConstructionStateBtn() 
        {
            ButtonFunctionPackage[] btnFuncArr = new ButtonFunctionPackage[]
            {
                ArchInfoBtnSetting(curBuildingUnderConstructionObj),
                CancelBuildBtnSetting,
            };
            pieceUI.SetButtonFunction(btnFuncArr).Forget();

        }
        /// <summary>
        /// 設定當有建築時，點選土地UI的反饋
        /// </summary>
        private void SetHaveArchitectureStateBtn()
        {
            if (curArchitectureObj == null) 
            {
                Debug.LogWarning("Theoretically, it is impossible to have no buildings=>"+curArchitectureObj);
                return;
            }

            List<ButtonFunctionPackage> btnFuncList=new List<ButtonFunctionPackage>();

            btnFuncList.Add(ArchInfoBtnSetting(curArchitectureObj));
            switch (curArchitectureObj.Kind.GetArchitectureType())
            {
                case ArchitectureType.Production:
                case ArchitectureType.Fabrication:
                case ArchitectureType.Store:
                case ArchitectureType.Sale:

                    btnFuncList.Add(ArchFunctionBtnSetting);
                    break;
            }
            pieceUI.SetButtonFunction(btnFuncList.ToArray()).Forget();
        }
        /// <summary>
        /// 設置升級建造中的建築狀態
        /// </summary>
        private void SetArchitectureLevelUpStateBtn() 
        {
            List<ButtonFunctionPackage> btnFuncList = new List<ButtonFunctionPackage>();

            btnFuncList.Add(ArchInfoBtnSetting(curBuildingUnderConstructionObj));
            switch (curArchitectureObj.Kind.GetArchitectureType())
            {
                case ArchitectureType.Production:
                case ArchitectureType.Fabrication:
                case ArchitectureType.Store:
                case ArchitectureType.Sale:

                    btnFuncList.Add(ArchFunctionBtnSetting);
                    break;
            }
            btnFuncList.Add(CancelBuildBtnSetting);
            pieceUI.SetButtonFunction(btnFuncList.ToArray()).Forget();



        }

        #endregion

      /*  /// <summary>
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
                    GetEffectValueArray(curArchitectureObj.Kind,curArchitectureObj.Level) :
                    GetEffectValueArray(curArchitectureObj.Kind, curArchitectureObj.Level).
                    Where(v=>v.global==true).ToArray();
            else
                return null;
        }
       
        /// <summary>
        /// 獲得所有相應加成的數值
        /// 寫在這裡也可以方便預演(未蓋建築前先看數值)
        /// </summary>
        /// <returns></returns>
        public EffectAdditionValue[] GetEffectValueArray(ArchitectureKind kind,byte level)
        {
            var effects = kind.GetInfo().extraAdditions;
         //   var valueList = mFunc.GetEffectTotalValue(mFunc.Land, Kind, mFunc.level);
            var valueList = MainGameManager.Instance.GetEffectTotalValue(this,kind,level);

            EffectAdditionValue[] arr = new EffectAdditionValue[effects.Length];
            for (int i = 0; i < arr.Length; i++)
            {

                arr[i] = new EffectAdditionValue()
                {
                    global = effects[i].addStyle switch
                    {
                        additionStyle.Global => true,
                        additionStyle.GlobalLand => true,
                        additionStyle.GlobalArchType => true,
                        _ => false
                    },
                    addType = effects[i].addType,
                    value = valueList[i]
                };
            }

            return arr;
        }*/

        /// <summary>
        /// 開啟UI
        /// 根據不同狀態有不同反應
        /// ex:有建築的狀態下出現按鈕
        /// </summary>
        /// <param name="isFocus"></param>
        public void SetPieceLandUIState(bool _isFocus) 
        {
            if (isFocus == _isFocus) return;
            isFocus = _isFocus;
            pieceUI.StartFocusUI(_isFocus);
        }

        /// <summary>
        /// 回收建築
        /// </summary>
        public void RecycleArchitecture() 
        {
            State= LandState.None;
            MainGameManager.Instance.RefreshEffectValue();
        }
        /// <summary>
        /// 停止建造
        /// </summary>
        /// <param name="level"></param>
        /// <param name="requestIngredient"></param>
        private void StopBuild()
        {
            MUser.mUserData.DepositIngredient(curBuildingUnderConstructionObj.RequestIngredient.ToArray());
            ClearCurBuildArchitecture();
            MainGameManager.Instance.GetFocus(null);
            if (curArchitectureObj==null)
                State = LandState.None;
            else
                State = LandState.HaveArchitecture;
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
            curBuildingUnderConstructionObj?.DestoryArchitecture();
            curBuildingUnderConstructionObj = null;
        }



        //必須做ingredient的硬資料 分類哪些是障礙物,哪些是甚麼種類之類


        //建築或資源樣貌(可能是自然資源的石頭之類或樹
        /// <summary>
        /// 土地數據
        /// </summary>
        public struct PieceLandData
        {
            #region param 參數類
            public PieceLand land;
            /// <summary>
            /// 土地種類(含顏色跟enum
            /// </summary>
            public TerrainKind landType;
            /// <summary>
            /// z軸角度
            /// </summary>
            public float angleToZ;
            /// <summary>
            /// 所屬的星球
            /// </summary>
            public Planet.PlanetData planetData;

            /// <summary>
            /// 弧度 45 36
            /// </summary>
            public float radian;
            /// <summary>
            /// 當前的建築
            /// </summary>
            public ArchitectureKind archKind;
            /// <summary>
            /// 建築的數據
            /// (主要紀錄建築的庫存
            /// </summary>
            public ArchitectureData archData;

            #endregion

            /// <summary>
            /// 獲得建築類型
            /// </summary>
            public ArchitectureType GetCurArchType => archKind.GetArchitectureType();
            /// <summary>
            /// 不適升級建造跟無的話 通常都是建築升級
            /// </summary>
            public bool isLevelUp => archKind !=  ArchitectureKind.None && archKind != ArchitectureKind.BuildingConstruction;

            /// <summary>
            /// 生成建築
            /// </summary>
            /// <param name="kind"></param>
            /// <param name="level"></param>
            /// <param name="tweenIn">是否讓建築加載動畫(如果是預設 則不用</param>
            /// <returns></returns>
            public ArchitectureData CreateArchitectureData(ArchitectureKind kind, byte level) 
            {

                var type = kind.GetArchitectureType();
                ArchitectureData data = null;

                switch (type)
                {
                    case ArchitectureType.Production:
                    case ArchitectureType.Fabrication:

                        if (ArchitectureFixedData.SpecialProductionArchitecture.Contains(kind))
                        {
                            data = new FarmProductionArch.FarmProductionArchData()
                            {
                                Level = level,
                                Kind = kind,
                                LandData = this,
                                 
                            };
                        }
                        else
                        {
                            data = new ProductionArch.ProductionArchData()
                            {
                                Level = level,
                                Kind = kind,
                                LandData = this,
                            };
                        }

                        break;
                    case ArchitectureType.Consume:

                        data = new ConsumeArch.ConsumeArchData()
                        {
                            Kind = kind,
                            Level = level,
                            LandData = this,
                        };
                        break;
                    case ArchitectureType.ImproveProduct:
                    case ArchitectureType.ImproveSpeed:
                    case ArchitectureType.ImproveMorale:
                        data = new ImproveArchData()
                        {
                            Kind = kind,
                            Level = level,
                            LandData = this,
                        };

                        break;
                    case ArchitectureType.Store:
                       // curArchitectureObj = (Architecture)this.Spawn(PoolObjectType.StoreArch);
                        break;
                    case ArchitectureType.Decorate:
                        break;
                    default:
                        Debug.Log("規格外的建築=>" + kind);
                        break;
                }
                archKind = kind;
                archData= data;
                Debug.Log("生成建築資料=>" + kind.ToString());
                return data;
            }





            /// <summary>
            /// 獲得當前建築的影響值
            /// 因為其他非當前星球的只需要拿全域
            /// </summary>
            public EffectAdditionValue[] GetCurArchEffectValue(bool justGlobal = false)
            {
                if (archKind == ArchitectureKind.None) return null;
                if (archKind.GetArchitectureType() switch
                {
                    ArchitectureType.ImproveProduct => true,
                    ArchitectureType.ImproveMorale => true,
                    ArchitectureType.ImproveSpeed => true,
                    _ => false
                })
                    return !justGlobal ?
                        GetEffectValueArray(archKind, archData.Level) :
                        GetEffectValueArray(archKind, archData.Level).
                        Where(v => v.global == true).ToArray();
                else
                    return null;
            }

            /// <summary>
            /// 獲得所有相應加成的數值
            /// 寫在這裡也可以方便預演(未蓋建築前先看數值)
            /// </summary>
            /// <returns></returns>
            public EffectAdditionValue[] GetEffectValueArray(ArchitectureKind kind, byte level)
            {
                var effects = kind.GetInfo().extraAdditions;
                //   var valueList = mFunc.GetEffectTotalValue(mFunc.Land, Kind, mFunc.level);
                var valueList = MainGameManager.Instance.GetEffectTotalValue(this, kind, level);

                EffectAdditionValue[] arr = new EffectAdditionValue[effects.Length];
                for (int i = 0; i < arr.Length; i++)
                {

                    arr[i] = new EffectAdditionValue()
                    {
                        global = effects[i].addStyle switch
                        {
                            additionStyle.Global => true,
                            additionStyle.GlobalLand => true,
                            additionStyle.GlobalArchType => true,
                            _ => false
                        },
                        addType = effects[i].addType,
                        value = valueList[i]
                    };
                }

                return arr;
            }



        }

        /// <summary>
        /// 土地加載后所需的資料
        /// </summary>
        public struct PieceLandFunc
        {
            /// <summary>
            /// 點選土地
            /// </summary>
            public Func<PieceLand, UniTask> OpenCreateArchitectureListPopup;
            /// <summary>
            /// 開啟對應的建築功能彈窗
            /// </summary>
            public Func<Architecture, UniTask> OpenCorrespondArchitecturePopup;

            /// <summary>
            /// 土地資訊彈窗
            /// 建造與提升型建築時顯示用
            /// </summary>
            public Func<PieceLand, Architecture, UniTask> OpenArchInfoPopup;


            public PieceLandFunc(
                Func<PieceLand, UniTask> _OpenCreateArchitectureListPopup,
                Func<Architecture, UniTask> _OpenCorrespondArchitecturePopup,
                Func<PieceLand, Architecture, UniTask> _OpenArchInfoPopup
                )
            {
                OpenCreateArchitectureListPopup = _OpenCreateArchitectureListPopup;
                OpenCorrespondArchitecturePopup=_OpenCorrespondArchitecturePopup;
                OpenArchInfoPopup = _OpenArchInfoPopup;
             }

        }

    }//---------class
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
