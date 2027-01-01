using Common.Support;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using PlantPlanet.Common;
using System;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 建築升級彈窗（純 View 樣板）：
    /// - 只負責多語言渲染、Addressables 載圖、物件池子元件、DOTween 動畫與事件轉發
    /// - 所有升級判斷與資訊組裝均由 LevelUpController 處理
    /// </summary>
    public class LevelUpPopup : BasePopup
    {
        #region View Events

        public event Action OnConfirmClicked;
        public event Action<ProductionAndConsumption> OnInfoPacClicked;
        public event Action OnClosed;

        #endregion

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
        private ConditionCustomButton levelUpConfirmBtn;
        /// <summary>
        /// 取消按鈕
        /// </summary>
        [SerializeField]
        private CustomButton CancelBtn;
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
        /// 升級材料滾動容器
        /// </summary>
        [SerializeField]
        private ScrollRect levelUpConsumeCellScrollRect;
        /// <summary>
        /// 升級材料母物件
        /// </summary>
        [SerializeField]
        private Transform levelUpConsumeCellParent;
        /// <summary>
        /// 消耗標題文字（多語言）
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
        /// 升級能力功能滾動容器
        /// </summary>
        [SerializeField]
        private ScrollRect levelUpPacCellScrollRect;
        /// <summary>
        /// 升級能力功能母物件
        /// </summary>
        [SerializeField]
        private Transform levelUpPacCellParent;
        #endregion

        #region Tween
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

        private CancellationTokenSource tabSwitchToken;
        private CancellationTokenSource levelArrowTweenToken;
        #endregion

        #region Prefab & Runtime State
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

        private readonly List<LevelUpConsumeCell> activeConsumeCells = new List<LevelUpConsumeCell>();
        private CancellationTokenSource lifecycleCts;
        private bool isDisposed;
        #endregion

        /// <summary>
        /// 依 Controller 組裝好的 ViewData 進行完整非同步渲染
        /// </summary>
        public async UniTask RenderAsync(LevelUpViewData viewData)
        {
            CancelLifecycleCts();
            lifecycleCts = new CancellationTokenSource();
            var ct = lifecycleCts.Token;
            isDisposed = false;

            curLevelText.text = "LV:" + viewData.CurLevel;
            upgradeLevelUpText.text = "LV:" + viewData.NextLevel;

            var tasks = new List<UniTask>
            {
                BindLocalizedTextsAsync(viewData, ct),
                BuildConsumePageAsync(viewData, ct),
                BuildInfoPageAsync(viewData, ct)
            };

            await UniTask.WhenAll(tasks);

            if (ct.IsCancellationRequested || this == null) return;

            SetButtonSetting();
            OnClickConsumeTab();
        }

        /// <summary>
        /// 由 Controller 在庫存變更時推播刷新各消耗項目顯示
        /// </summary>
        public void RefreshConsumeCounts(Func<IngredientKind, int> getPossessCount)
        {
            if (getPossessCount == null) return;

            for (int i = 0; i < activeConsumeCells.Count; i++)
            {
                var cell = activeConsumeCells[i];
                if (cell != null)
                    cell.UpdateCountDisplay(getPossessCount(cell.Kind));
            }
        }

        /// <summary>
        /// 對材料不足的項目播放抖動提示
        /// </summary>
        public void PlayInsufficientShake(HashSet<IngredientKind> insufficientKinds)
        {
            if (insufficientKinds == null || insufficientKinds.Count == 0) return;

            for (int i = 0; i < activeConsumeCells.Count; i++)
            {
                var cell = activeConsumeCells[i];
                if (cell != null && insufficientKinds.Contains(cell.Kind))
                    cell.ConsumeTextTween().Forget();
            }
        }

        #region Rendering Helpers

        private async UniTask BindLocalizedTextsAsync(LevelUpViewData viewData, CancellationToken ct)
        {
            var tasks = new List<UniTask>
            {
                UICodeName.LevelUpPopup.eTranslate(str => { if (!ct.IsCancellationRequested && titleText != null) titleText.text = str; }),
                UICodeName.Consume.eTranslate(str => { if (!ct.IsCancellationRequested && consumeTabText != null) consumeTabText.text = str; }),
                UICodeName.Info.eTranslate(str => { if (!ct.IsCancellationRequested && infoTabText != null) infoTabText.text = str; }),
                UICodeName.ConsumeIngredients.eTranslate(str => { if (!ct.IsCancellationRequested && consumeTitleText != null) consumeTitleText.text = str; }),
                UICodeName.Cancel.eTranslate(str => { if (!ct.IsCancellationRequested && CancelBtn != null) CancelBtn.SetChildBtnText(str); }),
                levelUpConfirmBtn.JudgeCondition(new ConditionCustomButton.ConditionCustomButtonFunc(
                    () => viewData.CanUpgradeByLevel,
                    "BlueSquare",
                    UICodeName.LevelUp,
                    "DarkGarySquare",
                    UICodeName.AchieveMaxLevel))
            };

            await UniTask.WhenAll(tasks);
        }

        private async UniTask BuildConsumePageAsync(LevelUpViewData viewData, CancellationToken ct)
        {
            activeConsumeCells.Clear();
            var tasks = new List<UniTask>();
            var activeObjects = new List<GameObject>();

            if (viewData.ConsumeItems != null)
            {
                for (int i = 0; i < viewData.ConsumeItems.Count; i++)
                {
                    var item = viewData.ConsumeItems[i];
                    GameObject cellObj = i < levelUpConsumeCellParent.childCount
                        ? levelUpConsumeCellParent.GetChild(i).gameObject
                        : Instantiate(levelUpConsumeCellPrefab);

                    cellObj.transform.SetParentAndInit(levelUpConsumeCellParent);
                    var cell = cellObj.GetComponent<LevelUpConsumeCell>();
                    activeConsumeCells.Add(cell);
                    activeObjects.Add(cellObj);
                    tasks.Add(cell.Init(item.Requirement, item.PossessCount, ct));
                }
            }

            LevelArrowTween();
            await UniTask.WhenAll(tasks);

            if (ct.IsCancellationRequested || this == null) return;

            for (int i = 0; i < activeObjects.Count; i++)
                activeObjects[i].SetActive(true);
        }

        private async UniTask BuildInfoPageAsync(LevelUpViewData viewData, CancellationToken ct)
        {
            if (viewData.InfoGroups == null || viewData.InfoGroups.Count == 0)
            {
                infoPage.gameObject.SetActive(false);
                return;
            }

            // 必須開啟 LayoutRebuilder.ForceRebuildLayoutImmediate 才會生效
            infoPage.gameObject.SetActive(true);

            var tasks = new List<UniTask>(viewData.InfoGroups.Count);
            for (int i = 0; i < viewData.InfoGroups.Count; i++)
            {
                var group = viewData.InfoGroups[i];
                GameObject sp = i < levelUpPacCellParent.childCount
                    ? levelUpPacCellParent.GetChild(i).gameObject
                    : Instantiate(infoPacCellPrefab);

                sp.transform.SetParentAndInit(levelUpPacCellParent);
                sp.SetActive(true);

                Action infoPopupCb = null;
                if (group.TargetPac.HasValue)
                {
                    var targetPac = group.TargetPac.Value;
                    infoPopupCb = () => OnInfoPacClicked?.Invoke(targetPac);
                }

                tasks.Add(sp.GetComponent<LevelUpInfoPacCell>().Init(new LevelUpInfoPacCell.LevelUpInfoPacCellFunc()
                {
                    mStyleList = group.StyleList,
                    InfoPopupCb = infoPopupCb,
                    tidyContentRect = TidyContentRect
                }));
            }

            await UniTask.WhenAll(tasks);

            if (ct.IsCancellationRequested || this == null) return;

            infoPage.gameObject.SetActive(false);
        }

        #endregion

        #region UI Input & Tabs

        private void SetButtonSetting()
        {
            ButtonDispose();
            filterBtn.onClick.AddListener(() => OnClickCloseBtn().Forget());
            CancelBtn.onClick.AddListener(() => OnClickCloseBtn().Forget());
            infoTab.onClick.AddListener(OnClickInfoTab);
            consumeTab.onClick.AddListener(OnClickConsumeTab);
            levelUpConfirmBtn.onClick.AddListener(() => OnConfirmClicked?.Invoke());
        }

        private void OnClickConsumeTab()
        {
            consumePage.gameObject.SetActive(true);
            infoPage.gameObject.SetActive(false);
            levelUpConsumeCellScrollRect.verticalNormalizedPosition = 1;
            SwitchTabTween(consumeTab.transform);
        }

        private void OnClickInfoTab()
        {
            consumePage.gameObject.SetActive(false);
            infoPage.gameObject.SetActive(true);
            levelUpPacCellScrollRect.verticalNormalizedPosition = 1;
            SwitchTabTween(infoTab.transform);
        }

        private void TidyContentRect()
        {
            if (levelUpConsumeCellParent != null)
                LayoutRebuilder.ForceRebuildLayoutImmediate(levelUpConsumeCellParent.GetComponent<RectTransform>());
        }

        #endregion

        #region Tween & Cleanup

        private void SwitchTabTween(Transform tarPos)
        {
            CancelToken(ref tabSwitchToken);
            tabSwitchToken = new CancellationTokenSource();
            btnSwitch.DOKill();
            btnSwitch.DOMove(tarPos.position, 0.25f)
                .WithCancellation(tabSwitchToken.Token)
                .SuppressCancellationThrow()
                .Forget();
        }

        private void LevelArrowTween()
        {
            CancelToken(ref levelArrowTweenToken);
            levelArrowTweenToken = new CancellationTokenSource();
            arrowHole.DOKill();
            arrowHole.anchoredPosition = new Vector2(-250, arrowHole.anchoredPosition.y);
            arrowHole.DOAnchorPosX(250, 1)
                .SetLoops(-1, LoopType.Restart)
                .WithCancellation(levelArrowTweenToken.Token)
                .SuppressCancellationThrow()
                .Forget();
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
            if (isDisposed) return;
            isDisposed = true;

            CancelLifecycleCts();
            CancelAllTweens();
            ButtonDispose();

            activeConsumeCells.Clear();
            levelUpConsumeCellParent.EveryChild<LevelUpConsumeCell>(c => c.OnDispose());
            levelUpPacCellParent.EveryChild<LevelUpInfoPacCell>(c => c.OnDispose());

            OnClosed?.Invoke();
        }

        private void CancelLifecycleCts()
        {
            CancelToken(ref lifecycleCts);
        }

        private void CancelAllTweens()
        {
            CancelToken(ref tabSwitchToken);
            CancelToken(ref levelArrowTweenToken);
            if (btnSwitch != null) btnSwitch.DOKill();
            if (arrowHole != null) arrowHole.DOKill();
        }

        private static void CancelToken(ref CancellationTokenSource cts)
        {
            if (cts != null)
            {
                cts.Cancel();
                cts.Dispose();
                cts = null;
            }
        }

        private void OnDestroy()
        {
            CancelLifecycleCts();
            CancelAllTweens();
        }

        #endregion
    }
}
