using Common.StaticExpansion;
using Common.Support;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Newtonsoft.Json;
using PlantPlanet.Common;
using PlantPlanet.Expansion;
using PlantPlanet.User;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


namespace PlantPlanet.Game
{
    /// <summary>
    /// 建築資訊彈窗
    /// </summary>
    public class ArchitectureInfoPopup : BasePopup
    {
        /// <summary>
        /// 標題文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI titleText;
        /// <summary>
        /// 等級文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI levelText;
        /// <summary>
        /// 建築名稱
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI archNameText;
        /// <summary>
        /// 縮寫文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI abbreviationText;
        /// <summary>
        /// 縮寫按鈕
        /// </summary>
        [SerializeField]
        private CustomButton abbreviationBtn;
        /// <summary>
        /// 建築主視覺
        /// </summary>
        [SerializeField]
        private Image archMainVisualImg;

        /// <summary>
        /// 詳細介紹母物件
        /// </summary>
        [SerializeField]
        private Transform introductionParent;
        /// <summary>
        /// 詳細介紹文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI introductionText;
        /// <summary>
        /// 資訊cell 捲動
        /// </summary>
        [SerializeField]
        private ScrollRect ContentCellScrollRect;

        /// <summary>
        /// 建築資訊母物件
        /// </summary>
        [SerializeField]
        private RectTransform archInfoContent;
        /// <summary>
        /// 普遍的母物件 銷毀 升級
        /// </summary>
        [Header("BottomGroup")]
        
        [SerializeField]
        private Transform universalParent;

        [SerializeField]
        private CustomButton destoryBtn;

        [SerializeField]
        private ConditionCustomButton levelBtn;

        /// <summary>
        /// 加仔母物件 取消建造 調整工人數等
        /// </summary>
        [SerializeField]
        private Transform loadBarParent;
        /// <summary>
        /// 加載圖片
        /// </summary>
        [SerializeField]
        private Image loadBar;

        /// <summary>
        /// 剩餘可用人數
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI remainPopulationText;

        /// <summary>
        /// 時間顯示文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI timeText;
        /// <summary>
        /// 目前派遣工人數量
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI countText;
        /// <summary>
        /// 增加按鈕
        /// </summary>
        [SerializeField]
        private CustomButton addBtn;
        /// <summary>
        /// 減少按鈕
        /// </summary>
        [SerializeField]
        private CustomButton reduceBtn;
        /// <summary>
        /// 完成文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI completeText;


        /// <summary>
        /// 能力介紹cell
        /// </summary>
        [SerializeField]
        private GameObject archInfoCellPrefab;

        private ComponentPool<ArchitectureInfoCell> infoCellPool;

        private ArchitectureInfoPopupFunc mFunc;

        private ComponentPool<ArchitectureInfoCell> GetInfoCellPool()
        {
            if (infoCellPool == null || infoCellPool.IsDisposed)
            {
                infoCellPool = ComponentPool<ArchitectureInfoCell>.CreateLocal(
                    archInfoCellPrefab,
                    transform,
                    "ArchitectureInfoCell",
                    defaultCapacity: 4,
                    maxSize: 16,
                    onReturn: cell => cell.Dispose());
            }
            return infoCellPool;
        }

        public async UniTask Init(ArchitectureInfoPopupFunc _func) 
        {
            mFunc = _func;
            await UpdateUI();
            SetButtonSetting();
        }

        private void SetButtonSetting() 
        {
            ButtonDispose();
            OnClickAbbreviation(MUser.mUserData.isAbbreviation);
            abbreviationBtn.onClick.AddListener(() => OnClickAbbreviation(!MUser.mUserData.isAbbreviation));
            addBtn.onClick.AddListener(OnClickAddBtn);
            reduceBtn.onClick.AddListener(OnClickRecudeBtn);
            levelBtn.onClick.AddListener(OnClickLevelUpBtn);
            destoryBtn.onClick.AddListener(OnClickDestoryBtn);
            filterBtn.onClick.AddListener(() => OnClickCloseBtn().Forget());

        }

        private async UniTask UpdateUI()
        {
            List<UniTask> list = new List<UniTask>();
            ContentCellScrollRect.verticalNormalizedPosition = 1;
            completeText.gameObject.SetActive(false);
            if (MUser.mUserData.isAbbreviation)
                introductionParent.gameObject.SetActive(false);
            else
                introductionParent.gameObject.SetActive(true);

            if (mFunc.arch.Kind == ArchitectureKind.BuildingConstruction) 
            {
                BuildingUnderConstruction build = (BuildingUnderConstruction)mFunc.arch;

                mFunc.calc.OnComplete += CompleteBuild;
                mFunc.calc.OnDisplayProgress += DisplayTime;
                universalParent.gameObject.SetActive(false);
                loadBarParent.gameObject.SetActive(true);
                list.Add(build.preKind.GetArchitectureSpr(spr => archMainVisualImg.sprite = spr));

                list.Add(UpdateCanAssignPopulationText());
                list.Add(build.preKind.eTranslate(str => archNameText.text = str));
                list.Add(build.preKind.eTranslate(str => introductionText.text = EmjioOfResources.Emjio.Introduce.GetIngredientEmjio() + str, TranslateOfCsvExpansion.ArchitectureKindArticleStyle.Illustrate));
            }
            else
            {

                list.Add(mFunc.arch.Kind.GetArchitectureSpr(spr => archMainVisualImg.sprite = spr));
                if (mFunc.arch.Kind.GetArchitectureType() == ArchitectureType.Decorate)
                {
                    universalParent.gameObject.SetActive(false);
                    loadBarParent.gameObject.SetActive(false);
                }
                else
                {
                    universalParent.gameObject.SetActive(true);
                    loadBarParent.gameObject.SetActive(false);
                    list.Add(UICodeName.Destory.eTranslate(str => destoryBtn.SetChildBtnText(str)));

                    list.Add(levelBtn.JudgeCondition(new ConditionCustomButton.ConditionCustomButtonFunc
                        (
                        () => mFunc.landData.archData.Level < mFunc.landData.archData.Kind.MaxLevel(),
                        "BlueSquare",
                        UICodeName.LevelUp,
                        "DarkGarySquare",
                         UICodeName.AchieveMaxLevel
                        )));
                    //   list.Add(UICodeName.LevelUp.eTranslate(str => levelBtn.SetChildBtnText(str)));
                }
                list.Add(mFunc.arch.Kind.eTranslate(str => archNameText.text = str));
                list.Add(mFunc.arch.Kind.eTranslate(str => introductionText.text = EmjioOfResources.Emjio.Introduce.GetIngredientEmjio() + str, TranslateOfCsvExpansion.ArchitectureKindArticleStyle.Illustrate));
            }


            list.Add(UICodeName.ArchitectureInfoPopup.eTranslate(str => titleText.text = str));
            list.Add(UICodeName.IntorduceAbbreviation.eTranslate(str => abbreviationText.text = str));
            levelText.text = "LV:" + mFunc.arch.Level;
            list.Add(DisplayContent());

            await UniTask.WhenAll(list);
        }
        /// <summary>
        /// 更新可分派人數
        /// </summary>
        private async UniTask UpdateCanAssignPopulationText() 
        {
            countText.text = mFunc.workerCount().ToString();
            await UICodeName.RemainingAvailablePopuplation.eTranslate(str => 
           remainPopulationText.text = str + MainGameManager.Instance.workerManager.GetWorkerStateCount(WorkerState.Idle));
        }

        /// <summary>
        /// 顯示內容
        /// </summary>
        /// <returns></returns>
        private async UniTask DisplayContent() 
        {
          //  var arch = mFunc.land.GetCurArchitectureObject;

            List<UniTask> list = new List<UniTask>();
            ArchitectureInfoCell.ArchitectureInfoCellFunc[] dataList=new ArchitectureInfoCell.ArchitectureInfoCellFunc[0];
            var Kind = mFunc.arch.Kind ==
                ArchitectureKind.BuildingConstruction ?
                ((BuildingUnderConstruction)mFunc.arch).preKind
                : mFunc.arch.Kind;

            var extraInfo = Kind.GetArchitectureType() switch
            {
                ArchitectureType.ImproveMorale => Kind.GetInfo().extraAdditions,
                ArchitectureType.ImproveSpeed => Kind.GetInfo().extraAdditions,
                ArchitectureType.ImproveProduct => Kind.GetInfo().extraAdditions,
                _ =>null
            };

            switch (Kind.GetArchitectureType()) 
            {
                case ArchitectureType.Production:
                case ArchitectureType.Fabrication:
                    dataList = new ArchitectureInfoCell.ArchitectureInfoCellFunc[2];
                    var pacList = Kind.GetArchitectureProduceList(Kind.MaxLevel());
                    list.Add( LoadProductionIngredient(
                         UICodeName.Production,
                        pacList.Select(v => v.productIngredient).ToArray(), 
                        str => dataList[0]=new ArchitectureInfoCell.ArchitectureInfoCellFunc()
                        {
                             abbreviation=str,
                             content=str,
                        }));
                    list.Add(LoadProductionIngredient(
                        UICodeName.Consume,
                        pacList.Select(v => v.consumeExchange).ToArray(),
                        str => dataList[1] = new ArchitectureInfoCell.ArchitectureInfoCellFunc()
                        {
                            abbreviation = str,
                            content = str,
                        }));

                    break;
                case ArchitectureType.Consume:
                case ArchitectureType.Sale:
                case ArchitectureType.Store:
                    dataList = new ArchitectureInfoCell.ArchitectureInfoCellFunc[1];
                    list.Add(Kind.eTranslate(str => dataList[0] = new ArchitectureInfoCell.ArchitectureInfoCellFunc() 
                    {
                     abbreviation=str,
                     content=str,
                    }, TranslateOfCsvExpansion.ArchitectureKindArticleStyle.Effect));


                    break;
                case ArchitectureType.ImproveProduct:
                case ArchitectureType.ImproveMorale:
                case ArchitectureType.ImproveSpeed:
                    dataList = new ArchitectureInfoCell.ArchitectureInfoCellFunc[extraInfo.Length];
                    var valueList = EffectCalculator.GetEffectValueArray(
                        mFunc.landData,
                        Kind,
                        mFunc.arch.Level,
                        MainGameManager.Instance.curPlanet.aData,
                        MainGameManager.Instance.planetDataList);

                    for (int i=0;i<extraInfo.Length;i++)
                        list.Add(LoadImproveArch(extraInfo[i], valueList[i].value,data => dataList[i]=data ));
                    break;
            }

            await UniTask.WhenAll(list);

            CreateArchinfoCell(dataList);

        }

        /// <summary>
        /// 加載生產材料
        /// </summary>
        /// <param name="productIngredient"></param>
        /// <returns></returns>
        private async UniTask LoadProductionIngredient(UICodeName titleName,List<VolumeAndCount>[] productIngredient,Action<string> cb ) 
        {
            List<UniTask> list = new List<UniTask>();
            string[] strArr = new string[0];
            StringBuilder build = new StringBuilder();
            
            var productList = productIngredient.Where(v=>v!=null).Select(v => v.Select(c => c.kind).ToArray()).ToArray();

            int count = 0;
            for (int i = 0; i < productList.Length; i++) 
                count += productList[i].Length;

            strArr = new string[count + 2];
            strArr[0] = EmjioOfResources.Emjio.Effect.GetIngredientEmjio();
            list.Add(titleName.eTranslate(str => strArr[1] = str));

            for (int i = 0; i < productList.Length; i++)
                for (int a = 0; a < productList[i].Length; a++)
                    list.Add(productList[i][a].eTranslate(str => strArr[i + 2] =","+ str));

            await UniTask.WhenAll(list);
            for (int i = 0; i < strArr.Length; i++)build.Append(strArr[i]);
            cb(build.ToString());

        }

        /// <summary>
        /// 加載提升建築物的介紹
        /// </summary>
        /// <param name="data"></param>
        /// <param name="cb"></param>
        /// <returns></returns>
        private async UniTask LoadImproveArch(ExtraAddition data ,float totalValue,Action<ArchitectureInfoCell.ArchitectureInfoCellFunc> cb) 
        {
            List<UniTask> list=new List<UniTask>();
            StringBuilder builder = new StringBuilder();
            string [] strArr=new string[3];
            string detail = "";
            string _abbreviation= "";

            list.Add( data.Introduce(mFunc.landData.archData.Level,str=>detail=str));
            strArr[0] = EmjioOfResources.Emjio.Effect.GetIngredientEmjio();
            list.Add(UICodeName.Total.eTranslate(str => strArr[1] =str));
            list.Add(data.addType.eTranslate(str => strArr[2] = str));

            await UniTask.WhenAll(list);

            for(int i=0;i<strArr.Length;i++)builder.Append(strArr[i]);
            builder.Append(totalValue.ToString().SetColorGradientLabel( ColorGradient.LToDBlueVer));

            detail+= "\n\n"+ builder.ToString(); 

            _abbreviation =builder.ToString();
            //builder.Append()
            cb(new ArchitectureInfoCell.ArchitectureInfoCellFunc() 
            {
                 content=detail,
                  abbreviation=_abbreviation
            });
            //詳細的寫在Extraaddition
        //簡介的寫在這裡
        
        }

        /// <summary>
        /// 生成info cell
        /// </summary>
        /// <param name="dataArr"></param>
        private void CreateArchinfoCell(params ArchitectureInfoCell.ArchitectureInfoCellFunc[] dataArr)
        {
            var pool = GetInfoCellPool();
            if (pool == null) return;
            pool.ReturnAllActive();

            for (int i = 0; i < dataArr.Length; i++)
            {
                var data = dataArr[i];
                var cell = pool.Rent(archInfoContent, active: true, resetLocalTransform: true);
                if (cell != null)
                    cell.Init(data, MUser.mUserData.isAbbreviation);
            }
        }

        /// <summary>
        /// 是否縮寫按鈕
        /// 主要變化在提升效果功能的建築
        /// </summary>
        /// <param name="_switch"></param>
        private void OnClickAbbreviation(bool _switch) 
        {
            MUser.mUserData.isAbbreviation = _switch;
            string reserveBtnPath = MUser.mUserData.isAbbreviation ? "OnBtn" : "OffBtn";
            abbreviationBtn.SetBtnImg(reserveBtnPath).Forget();
            introductionParent.gameObject.SetActive(!_switch);
            archMainVisualImg.gameObject.SetActive(!_switch);
            archInfoContent.EveryChild<ArchitectureInfoCell>(c => c.SetDisplayText(_switch));
            LayoutRebuilder.ForceRebuildLayoutImmediate(archInfoContent);
        }

        private void OnClickAddBtn() 
        {
            if (mFunc.buildMaxPopulation <= mFunc.workerCount()
                ||mFunc.calc.GetLoadingPercent()>=1
                || !MainGameManager.Instance.workerManager.CanDispatchWorker
                ) return;
            mFunc.addBuildWorkerCb?.Invoke();
            UpdateCanAssignPopulationText().Forget();
        }
        private void OnClickRecudeBtn()
        {
            if ( mFunc.workerCount()<=0 || mFunc.calc.GetLoadingPercent() >=1) return;
            mFunc.reduceBuildWorkerCb?.Invoke();
            UpdateCanAssignPopulationText().Forget();
        }
        /// <summary>
        /// 提升等級按鈕
        /// </summary>
        private void OnClickLevelUpBtn() 
        {
            mFunc.levelUpCb?.Invoke();
        }
        private void OnClickDestoryBtn()
        {
            mFunc.destoryCb?.Invoke();
        }



        /// <summary>
        /// 縮放動畫的key
        /// </summary>
        private CancellationTokenSource scaleToken=new CancellationTokenSource();

        /// <summary>
        /// 完成建造的顯示
        /// </summary>
        private void CompleteBuild() 
        {
            scaleToken?.Cancel();
            scaleToken = new CancellationTokenSource();
            if (mFunc.landData.isLevelUp)
                UICodeName.LevelComplete.eTranslate(str => completeText.text = str).Forget();
            else
                UICodeName.BuildingComplete.eTranslate(str => completeText.text = str).Forget();

            completeText.transform.localScale = Vector3.one;

            completeText.transform.DOScale(new Vector3(1.3f,1.3f,1.3f),0.4f)
                .SetEase( Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .WithCancellation(scaleToken.Token);

            completeText.gameObject.SetActive(true);
            loadBarParent.gameObject.SetActive(false);
            countText.text = "0";

            mFunc.calc.OnComplete -= CompleteBuild;

        }

        private void DisplayTime(string time,float percent) 
        {
            timeText.text = time;
            loadBar.fillAmount = percent;
        
        }

        protected override void ButtonDispose()
        {
            levelBtn.onClick.RemoveAllListeners();
            destoryBtn.onClick.RemoveAllListeners();
            addBtn.onClick.RemoveAllListeners();
            reduceBtn.onClick.RemoveAllListeners();
            filterBtn.onClick.RemoveAllListeners();
            abbreviationBtn.onClick.RemoveAllListeners();
        }


        protected override void Dispose()
        {
            infoCellPool?.ReturnAllActive();
            if (scaleToken != null)
            {
                scaleToken.Cancel();
                scaleToken.Dispose();
                scaleToken = null;
            }
            if (mFunc.calc != null)
            {
                mFunc.calc.OnDisplayProgress -= DisplayTime;
                mFunc.calc.OnComplete -= CompleteBuild;
            }
        }

        private void OnDestroy()
        {
            if (scaleToken != null)
            {
                scaleToken.Cancel();
                scaleToken.Dispose();
                scaleToken = null;
            }
            infoCellPool?.Dispose();
            infoCellPool = null;
        }

        public struct ArchitectureInfoPopupFunc 
        {
            /// <summary>
            /// 點選的土地
            ///  含建築 種類 等級 土地種類  跟土地的判斷等
            /// </summary>
            public PieceLandData landData;
            /// <summary>
            /// 資料中的建築
            /// </summary>
            public Architecture arch;

            #region building state
            /// <summary>
            /// 進度條
            /// </summary>
            public CalculateTime calc;
            /// <summary>
            /// 建造人口上限
            /// </summary>
            public int buildMaxPopulation;

            /// <summary>
            /// 工人數量
            /// </summary>
            public Func<int> workerCount;

            /// <summary>
            /// 增加建築工人
            /// </summary>
            public Action addBuildWorkerCb;
            /// <summary>
            /// 減少建築工人
            /// </summary>
            public Action reduceBuildWorkerCb;
            #endregion


            #region 升級狀態
            /// <summary>
            /// 升級建築
            /// </summary>
            public Func<UniTask> levelUpCb;
            /// <summary>
            /// 銷毀建築
            /// </summary>
            public Action destoryCb;
            #endregion
        }


    }//--------class
}//-----------namespace
