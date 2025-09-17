using Common.Support;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Newtonsoft.Json;
using PlantPlanet.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static PlantPlanet.Game.PacCell;


namespace PlantPlanet.Game
{

    public class LevelUpPopup:BasePopup
    {
        #region Common
        /// <summary>
        /// 標題文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI titleText;

        /// <summary>
        /// 消耗按鈕
        /// </summary>
        [SerializeField]
        private CustomButton consumeTab;
        /// <summary>
        /// 消耗tab文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI consumeTabText;
        /// <summary>
        /// 資訊按鈕
        /// </summary>
        [SerializeField]
        private CustomButton infoTab;
        /// <summary>
        /// 資訊tab文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI infoTabText;

        /// <summary>
        /// 升級確認按鈕
        /// </summary>
        [SerializeField]
        private CustomButton levelUpConfirmBtn;
        /// <summary>
        /// 升級確認文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI levelUpConfirmText;
        /// <summary>
        /// 取消按鈕
        /// </summary>
        [SerializeField]
        private CustomButton CancelBtn;
        /// <summary>
        /// 取消文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI cancelText;

        #endregion


        #region ConsumePage
        [Header("consumePage")]
        /// <summary>
        /// 升級消耗頁面
        /// </summary>
        [SerializeField]
        private Transform consumePage;

        /// <summary>
        /// 當前等級
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI curLevelText;

        /// <summary>
        /// 升級後等級
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI upgradeLevelUpText;
        /// <summary>
        /// 升級能力功能 母物件
        /// </summary>
        [SerializeField]
        private ScrollRect levelUpConsumeCellScrollRect;
        /// <summary>
        /// 升級材料母物件
        /// </summary>
        [SerializeField]
        private Transform levelUpConsumeCellParent;
        /// <summary>
        /// 升級後等級
        /// (多語言用
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI consumeTitleText;

        #endregion

        #region InfoPage
        [Header("infoPage")]
        /// <summary>
        /// 資訊頁面
        /// </summary>
        [SerializeField]
        private Transform infoPage;
        /// <summary>
        /// 升級能力功能 母物件
        /// </summary>
        [SerializeField]
        private ScrollRect levelUpPacCellScrollRect;
        /// <summary>
        /// 升級能力功能 母物件
        /// </summary>
        [SerializeField]
        private Transform levelUpPacCellParent;

        #endregion

        #region tween
        [Header("Tween")]
        /// <summary>
        /// tab滑動板塊
        /// </summary>
        [SerializeField]
        private RectTransform btnSwitch;

        /// <summary>
        /// 升級箭頭光暈
        /// </summary>
        [SerializeField]
        private RectTransform arrowHole;
        #endregion
        #region data  &  prefab
        [Header("prefab")]

        /// <summary>
        /// 消耗細項cell
        /// </summary>
        [SerializeField]
        private GameObject levelUpConsumeCellPrefab;

        /// <summary>
        /// 能力資訊cell
        /// </summary>
        [SerializeField]
        private GameObject infoPacCellPrefab;

        /// <summary>
        /// data
        /// </summary>
        private LevelUpPopupFunc mFunc;
        #endregion



        public async UniTask Init(LevelUpPopupFunc _func) 
        {
            mFunc=_func;
            await UpdateUI();
            SetButtonSetting();
            OnClickConsumeTab();
        }


        private async UniTask UpdateUI()
        { 
            List<UniTask>list=new List<UniTask>();
            list.Add(UICodeName.LevelUpPopup.eTranslate(str => titleText.text = str));
           list.Add( UICodeName.Consume.eTranslate(str => { consumeTabText.text = str; }));
            list.Add(UICodeName.Info.eTranslate(str => infoTabText.text = str));
            list.Add(UICodeName.ConsumeIngredients.eTranslate(str => { consumeTitleText.text = str; }));
            list.Add(UICodeName.ConfirmLevelUp.eTranslate(str => levelUpConfirmText.text = str));
            list.Add(UICodeName.Cancel.eTranslate(str => cancelText.text = str));

            curLevelText.text = "LV:" + mFunc.curLevel;
            upgradeLevelUpText.text = "LV:" + (mFunc.curLevel+1);

            list.Add(SetConsumePage());
            list.Add(SetInfoPage());
            await UniTask.WhenAll(list);
        }

        private void SetButtonSetting() 
        {
            ButtonDispose();
            filterBtn.onClick.AddListener(()=>OnClickCloseBtn().Forget());
            CancelBtn.onClick.AddListener(()=>OnClickCloseBtn().Forget());
            infoTab.onClick.AddListener(OnClickInfoTab);
            consumeTab.onClick.AddListener(OnClickConsumeTab);
            levelUpConfirmBtn.onClick.AddListener(OnLevelUpBtn);
        }
        /// <summary>
        /// 設定ConsumePage頁面
        /// </summary>
        private async UniTask SetConsumePage() 
        {
            List<UniTask> list=new List<UniTask>();
            List<GameObject> activeList=new List<GameObject>();
            var condition = mFunc.kind.GetArchitectureConsumeInfo((byte)(mFunc.curLevel+1));

            if(condition.levelUpConsume!=null)
            for (int i=0;i<condition.levelUpConsume.Count;i++) 
            {
                GameObject cell = null;
                if (i < levelUpConsumeCellParent.childCount)
                    cell = levelUpConsumeCellParent.GetChild(i).gameObject;
                else
                    cell = Instantiate(levelUpConsumeCellPrefab);

                activeList.Add(cell);
                cell.transform.SetParentAndInit(levelUpConsumeCellParent);
              list.Add(  cell.GetComponent<LevelUpConsumeCell>().Init(condition.levelUpConsume[i]));

            }

            LevelArrowTween();
            await UniTask.WhenAll(list);
            for (int i = 0; i < activeList.Count; i++) activeList[i].SetActive(true);
           // levelUpConsumeCellParent.SetActiveChildObj(true);
        }

        /// <summary>
        /// 設定info頁面
        /// </summary>
        private async UniTask SetInfoPage()
        {
            switch (mFunc.kind.GetArchitectureType())
            {
                case ArchitectureType.Production:
                case ArchitectureType.Fabrication:
                    await ProductionArchInfo();
                    break;
                case ArchitectureType.ImproveMorale:
                case ArchitectureType.ImproveProduct:
                case ArchitectureType.ImproveSpeed:

                    break;
            
            }
        }
        #region 生產類型的資訊卡
        /// <summary>
        /// 占用的子物件
        /// 計算cell用(優化用
        /// </summary>
        private int isGetChild = 0;
        /// <summary>
        /// 生產條件建築資訊
        /// </summary>
        /// <returns></returns>
        private async UniTask ProductionArchInfo() 
        {
            //必須開啟 LayoutRebuilder.ForceRebuildLayoutImmediate(PacCellListBackgroundParent)才會有作用;
            infoPage.gameObject.SetActive(true); 
            List<UniTask> list = new List<UniTask>();
             isGetChild = 0;

            list.Add(CreatePopuplationCellInfo());
            list.Add(CreateProductionCellInfo());

          //  levelUpPacCellParent.SetActiveChildObj(true);
            await UniTask.WhenAll(list);
            infoPage.gameObject.SetActive(false);

        }
        /// <summary>
        /// 生產人口與欄位增加的資訊cell
        /// </summary>
        /// <returns></returns>
        private async UniTask CreatePopuplationCellInfo() 
        {
            var otherStyle = GetPopulationStyle();
            if (otherStyle.Count > 0)
            {

                GameObject sp = null;
                if (levelUpPacCellParent.childCount > 0)
                    sp = levelUpPacCellParent.GetChild(0).gameObject;
                else
                    sp = Instantiate(infoPacCellPrefab);

                isGetChild += 1;

                sp.transform.SetParentAndInit(levelUpPacCellParent);
                sp.SetActive(true);
                await sp.GetComponent<LevelUpInfoPacCell>().Init(new LevelUpInfoPacCell.LevelUpInfoPacCellFunc()
                {
                    mStyleList = otherStyle,
                    InfoPopupCb = null,
                    tidyContentRect = TidyContentRect

                });
            }}

        /// <summary>
        /// 生產欄位的資訊cell
        /// </summary>
        /// <returns></returns>
        private async UniTask CreateProductionCellInfo()
        {
            List<UniTask> list = new List<UniTask>();

            var levelUpProduction = mFunc.kind.GetArchitectureConsumeInfo((byte)(mFunc.curLevel + 1));
            for (int i = 0; i < levelUpProduction.productionAndConsumptionList.Count; i++)
            {
                var pac = levelUpProduction.productionAndConsumptionList[i];
                GameObject sp = null;

                if (levelUpPacCellParent.childCount > (i + isGetChild))
                    sp = levelUpPacCellParent.GetChild((i + isGetChild)).gameObject;
                else
                    sp = Instantiate(infoPacCellPrefab);

                sp.transform.SetParentAndInit(levelUpPacCellParent);
                sp.SetActive(true);

                list.Add(sp.GetComponent<LevelUpInfoPacCell>().Init(new LevelUpInfoPacCell.LevelUpInfoPacCellFunc()
                {
                    mStyleList = GetProductionStyle(pac),
                    InfoPopupCb = () => mFunc.InfoPopupCb(pac).Forget(),
                    tidyContentRect = TidyContentRect
                }));
            }
            await UniTask.WhenAll(list);
        }

        /// <summary>
        /// 檢查是否有人口與欄位或者特效變化
        /// </summary>
        /// <param name="pac"></param>
        /// <returns></returns>
        private List<PacCellFunc> GetPopulationStyle()
        {
            List<PacCellFunc> pacCellList = new List<PacCellFunc>();

            var originePop = mFunc.kind.GetArchitecturePopulationFormLevelOfKind(mFunc.curLevel);
            var newPop = mFunc.kind.GetArchitecturePopulationFormLevelOfKind((byte)(mFunc.curLevel + 1));

            if (originePop < newPop)
            {
                if (ArchitectureFixedData.SpecialProductionArchitecture.Contains(mFunc.kind))
                    pacCellList.Add(new PacCellFunc()
                    {
                        mStyle = LevelUpInfoPacCell.ProductionStyle.AddField,
                        curCount = originePop,
                        newCount = newPop
                    });
                else
                    pacCellList.Add(new PacCellFunc()
                    {
                        mStyle = LevelUpInfoPacCell.ProductionStyle.Population,
                        curCount = originePop,
                        newCount = newPop
                    });
            }

            var archInfo = mFunc.kind.GetInfo();

            return pacCellList;
        }
        /// <summary>
        /// 獲得產能建築的生產條件變化
        /// </summary>
        /// <param name="pac"></param>
        /// <returns></returns>
        private List<PacCellFunc> GetProductionStyle(ProductionAndConsumption pac)
        {
            List<PacCellFunc> pacCellList = new List<PacCellFunc>();
            var accumulateCondition = mFunc.kind.GetArchitectureProduceList(mFunc.curLevel);

            if (!accumulateCondition.Contains(pac))
            {
                pacCellList.Add(new PacCellFunc()
                {
                    mStyle = LevelUpInfoPacCell.ProductionStyle.NewProductionCondition,
                    newPac = pac
                });
            }
            else
            {
                var condition = accumulateCondition.First(c => c == pac);

                if (pac.consumeTime < condition.consumeTime)
                {
                    IngredientKind mKind = pac.GetMainProduct();


                    pacCellList.Add(new PacCellFunc()
                    {
                        mStyle = LevelUpInfoPacCell.ProductionStyle.ProductionReduceOfTime,
                        kind = mKind,
                        newCount = pac.consumeTime,
                        curCount = condition.consumeTime
                    });
                }

                if (pac.productIngredient != null)
                    for (int i = 0; i < pac.productIngredient.Count; i++)
                    {
                        var vac = pac.productIngredient[i];
                        var conditionKind = condition.productIngredient.First(c => vac.kind == c.kind);
                        if (conditionKind.count < vac.count)
                            pacCellList.Add(new PacCellFunc()
                            {
                                mStyle = LevelUpInfoPacCell.ProductionStyle.ProductionAdd,
                                kind = vac.kind,
                                newCount = vac.count,
                                curCount = conditionKind.count
                            });
                    }
                if (pac.consumeExchange != null)
                    for (int i = 0; i < pac.consumeExchange.Count; i++)
                    {
                        var vac = pac.consumeExchange[i];
                        var conditionKind = condition.consumeExchange.First(c => vac.kind == c.kind);
                        if (conditionKind.count > vac.count)
                            pacCellList.Add(new PacCellFunc()
                            {
                                mStyle = LevelUpInfoPacCell.ProductionStyle.ProductionConsumeReduce,
                                kind = vac.kind,
                                newCount = vac.count,
                                curCount = conditionKind.count
                            });
                    }

            }
            

            return pacCellList;

        }


        #endregion

        #region 效果類型的資訊卡

        private async UniTask CreateEffectCellInfo()
        {
            List<UniTask> list = new List<UniTask>();
            var effcetCellList = GetEffectStyle();
            for (int i = 0; i < effcetCellList.Count; i++)
            {
                var cellData = effcetCellList[i];
                GameObject sp = null;
                if (levelUpPacCellParent.childCount > (i + isGetChild))
                    sp = levelUpPacCellParent.GetChild((i + isGetChild)).gameObject;
                else
                    sp = Instantiate(infoPacCellPrefab);

                sp.transform.SetParentAndInit(levelUpPacCellParent);
                sp.SetActive(true);

                list.Add(sp.GetComponent<LevelUpInfoPacCell>().Init(new LevelUpInfoPacCell.LevelUpInfoPacCellFunc()
                {
                    mStyleList = new List<PacCellFunc>() { cellData},
                    InfoPopupCb = null,
                    tidyContentRect = TidyContentRect
                }));

                await UniTask.WhenAll(list);
            }
        }


        private List<PacCellFunc> GetEffectStyle()
        {
            List<PacCellFunc> pacCellList = new List<PacCellFunc>();
            var extraDataList = mFunc.kind.GetInfo().extraAdditions;
            if (extraDataList == null) return pacCellList;

            var origineValueList = mFunc.kind.GetArchitectureEffectTotalFormLevelOfKind(mFunc.curLevel);
            var newValueList = mFunc.kind.GetArchitectureEffectTotalFormLevelOfKind((byte)(mFunc.curLevel+1));

            for (int i=0;i<extraDataList.Length;i++)
            {
                var newVal = newValueList[i];
                var curVal=origineValueList[i];
                if (curVal>= newVal) continue;

                var extraData=extraDataList[i];
                pacCellList.Add(new PacCellFunc() 
                {
                 mStyle= LevelUpInfoPacCell.ProductionStyle.AddEffecience,
                  addStyle= extraData.addStyle,
                  typeName= extraData.addType,
                  newCount=newVal,
                  curCount=curVal,
                });
            }

            return pacCellList;
        }

        #endregion
        /// <summary>
        /// 點擊消耗tab
        /// </summary>
        private void OnClickConsumeTab()
        { 
            consumePage.gameObject.SetActive(true);
            infoPage.gameObject.SetActive(false);
            levelUpConsumeCellScrollRect.verticalNormalizedPosition = 1;
            SwitchTabTween(consumeTab.transform);
        }
        /// <summary>
        /// 點擊資訊tab
        /// </summary>
        private void OnClickInfoTab()
        {
            consumePage.gameObject.SetActive(false);
            infoPage.gameObject.SetActive(true);
            levelUpPacCellScrollRect.verticalNormalizedPosition = 1;
            SwitchTabTween(infoTab.transform);

        }
        /// <summary>
        /// 升級按鈕
        /// </summary>
        private void OnLevelUpBtn()
        {
            var condition = mFunc.kind.GetArchitectureConsumeInfo((byte)(mFunc.curLevel + 1));
            if (condition.CanLevelUp)
            {
                mFunc.levelUpCb();
                Dispose();
                PopupManager.Instance.CloseAllPopup().Forget();
            }
            else
            {
                levelUpConsumeCellParent.EveryChild<LevelUpConsumeCell>(c => 
                {
                    if(c.isCountInsufficient)
                    c.ConsumeTextTween().Forget();
                });
            }
        }

        /// <summary>
        /// 重新整理cell content 以符合該有的高度
        /// </summary>
        private void TidyContentRect() 
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(levelUpConsumeCellParent.GetComponent<RectTransform>());
        }
        protected override void ButtonDispose()
        {
            filterBtn.onClick.RemoveAllListeners();
            CancelBtn.onClick.RemoveAllListeners();
            levelUpConfirmBtn.onClick.RemoveAllListeners();
            consumeTab.onClick.RemoveAllListeners();
            infoTab.onClick.RemoveAllListeners();   
        }

        protected override void Dispose()
        {
            levelUpConsumeCellParent.EveryChild<LevelUpConsumeCell>(c => c.OnDispose());
            levelUpPacCellParent.EveryChild<LevelUpInfoPacCell>(c => c.OnDispose());
            
        }

        #region Tween
        /// <summary>
        /// tab switch 色塊 token
        /// </summary>
        private CancellationTokenSource tabSwitchToken=new CancellationTokenSource();
        /// <summary>
        /// 位移tab的背景色塊
        /// </summary>
        /// <param name="tarPos"></param>
        private void SwitchTabTween(Transform tarPos) 
        {
            tabSwitchToken?.Cancel();
            tabSwitchToken = new CancellationTokenSource();
            
            btnSwitch.DOMove(tarPos.position, 0.25f).WithCancellation(tabSwitchToken.Token).Forget();
        }

        /// <summary>
        /// 綠色箭頭特效token
        /// </summary>
        private CancellationTokenSource LevelArrowTweenToken = new CancellationTokenSource();
        /// <summary>
        /// 等級綠色箭頭的特效tween
        /// </summary>
        private void LevelArrowTween()
        {
            LevelArrowTweenToken?.Cancel();
            LevelArrowTweenToken = new CancellationTokenSource();
            arrowHole.anchoredPosition = new Vector2(-250, arrowHole.anchoredPosition.y);
            arrowHole.DOAnchorPosX(250,1).SetLoops(-1, LoopType.Restart)
            .WithCancellation(LevelArrowTweenToken.Token).Forget();
        }


        #endregion


        /// <summary>
        /// LevelUpPopup的傳入資料
        /// </summary>
        public struct LevelUpPopupFunc 
        {
            /// <summary>
            /// 當前等級
            /// </summary>
            public byte curLevel;

            /// <summary>
            /// 當前建築
            /// </summary>
            public ArchitectureKind kind;

            /// <summary>
            /// 詳細資訊視窗
            /// </summary>
            public Func<ProductionAndConsumption,UniTask> InfoPopupCb;

            /// <summary>
            /// 確定升級
            /// </summary>
            public Action levelUpCb;
        }

    }//----------class




}//--------namespace
