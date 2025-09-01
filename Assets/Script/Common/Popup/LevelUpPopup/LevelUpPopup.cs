using Common.Support;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using PlantPlanet.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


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
        /// 能力資訊cell
        /// </summary>
        [SerializeField]
        private GameObject levelUpConsumeCell;

        /// <summary>
        /// 能力資訊cell
        /// </summary>
        [SerializeField]
        private GameObject infoPacCell;

        /// <summary>
        /// data
        /// </summary>
        private LevelUpPopupFunc aData;
        #endregion



        public async UniTask Init(LevelUpPopupFunc _data) 
        {
            ButtonDispose();
            aData=_data;
            await UpdateUI();
            SetButtonSetting();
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

            curLevelText.text = "LV:" + aData.curLevel;
            upgradeLevelUpText.text = "LV:" + (aData.curLevel+1);

            list.Add(SetConsumePage());
            list.Add(SetInfoPage());
            await UniTask.WhenAll(list);
        }

        private void SetButtonSetting() 
        {
            filterBtn.onClick.AddListener(OnClickCloseBtn);
            CancelBtn.onClick.AddListener(OnClickCloseBtn);
            consumeTab.onClick.AddListener(OnClickConsumeTab);
            infoTab.onClick.AddListener(OnClickInfoTab);
        }
        /// <summary>
        /// 設定ConsumePage頁面
        /// </summary>
        private async UniTask SetConsumePage() 
        {
            List<UniTask> list=new List<UniTask>();
            for (int i=0;i<aData.condition.levelUpConsume.Count;i++) 
            {
                GameObject cell = null;
                if (i < levelUpConsumeCellParent.childCount)
                    cell = levelUpConsumeCellParent.GetChild(i).gameObject;
                else
                    cell = Instantiate(levelUpConsumeCell);

                cell.transform.SetParentAndInit(levelUpConsumeCellParent);
                cell.SetActive(true);
              list.Add(  cell.GetComponent<LevelUpConsumeCell>().Init(aData.condition.levelUpConsume[i]));

            }
            LevelArrowTween();
            await UniTask.WhenAll(list);
        }

        /// <summary>
        /// 設定info頁面
        /// </summary>
        private async UniTask SetInfoPage()
        {
            List<UniTask> list = new List<UniTask>();




            await UniTask.WhenAll(list);
        }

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

        private void OnLevelUpBtn()
        {
            Debug.Log("進入升級=>"+aData.curLevel);
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void ButtonDispose()
        {
            levelUpConsumeCellParent.EveryChild(v => v.GetComponent<LevelUpConsumeCell>().OnDispose());
        }

        protected override void OnClickCloseBtn()
        {
            ButtonDispose();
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

            btnSwitch.DOMoveX(tarPos.position.x, 0.25f).ToUniTask().
                AttachExternalCancellation(tabSwitchToken.Token).Forget();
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

            arrowHole.DOAnchorPosX(250,0.4f).SetLoops(-1, LoopType.Restart)
            .ToUniTask().AttachExternalCancellation(LevelArrowTweenToken.Token);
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
            /// 生產與消耗條件
            /// </summary>
            public ConsumeCondition condition;
            /// <summary>
            /// 確定升級
            /// </summary>
            public Action levelUpCb;
        }








    }//----------class




}//--------namespace
