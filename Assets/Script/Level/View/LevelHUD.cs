using System;
using System.Collections.Generic;
using PlantPlanet.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 關卡星球 HUD 協調器：
    /// 負責 Canvas、頂部資訊列、Toast 提示與模擬事件訂閱，
    /// 並將關卡選擇、中央彈窗與下方檢查面板委派給專屬視圖類別管理
    /// </summary>
    public class LevelHUD : MonoBehaviour
    {
        /// <summary>點擊彈窗或下方檢查面板外部時是否自動關閉。</summary>
        [Header("彈窗互動設定")]
        [Tooltip("點擊彈窗／面板外部時是否自動關閉")]
        public bool closePopupOnClickOutside = true;

        private LevelGameController controller;
        private LevelGameDatabase db;
        private LevelUISkin skin;
        private RectTransform root;

        // 拆出的子視圖模組
        private LevelSelectView selectView;
        private LevelModalsView modalsView;
        private LevelInspectorView inspectorView;

        // 遊戲中頂部資訊列與 Toast
        private GameObject inGameGroup;
        private RectTransform topBarRect;
        private readonly Vector3[] uiCorners = new Vector3[4];
        private TextMeshProUGUI titleText;
        private TextMeshProUGUI timeText;
        private TextMeshProUGUI objectiveText;
        private TextMeshProUGUI moraleText;
        private TextMeshProUGUI workerText;
        private Button pauseBtn;
        private Button speed1Btn;
        private Button speed2Btn;

        private GameObject toastObj;
        private TextMeshProUGUI toastText;
        private float toastTimer;

        private LevelSession boundSession;
        private int lastDisplayedSecond = -1;

        /// <summary>連接控制器與資料庫，建立關卡介面。</summary>
        public void Init(LevelGameController ctrl, LevelGameDatabase database)
        {
            if (controller != null) controller.OnTimeScaleChanged -= HandleTimeScaleChanged;
            controller = ctrl;
            if (controller != null) controller.OnTimeScaleChanged += HandleTimeScaleChanged;

            db = database;
            skin = database != null ? database.skin : null;

            BuildCanvas();
            selectView = new LevelSelectView(root, db, skin, ShowBriefing, RequestResetProgress);
            BuildInGameTopAndToast();
            inspectorView = new LevelInspectorView(
                inGameGroup.GetComponent<RectTransform>(), controller, db, skin, ShowToast, ShowConfirm);
            modalsView = new LevelModalsView(root, controller, db, skin, () => closePopupOnClickOutside);

            ShowLevelSelect();
        }

        /// <summary>銷毀介面時解除所有資料事件訂閱並停止動畫。</summary>
        private void OnDestroy()
        {
            if (modalsView != null) modalsView.Dispose();
            if (inspectorView != null) inspectorView.Dispose();
            UnbindSession();
            if (controller != null) controller.OnTimeScaleChanged -= HandleTimeScaleChanged;
        }

        private void BuildCanvas()
        {
            var canvas = gameObject.GetComponent<Canvas>();
            if (canvas == null) canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            var scaler = gameObject.GetComponent<CanvasScaler>();
            if (scaler == null) scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(720f, 1280f);
            scaler.matchWidthOrHeight = 0f;

            if (gameObject.GetComponent<GraphicRaycaster>() == null)
                gameObject.AddComponent<GraphicRaycaster>();

            root = gameObject.GetComponent<RectTransform>();
        }

        private void BuildInGameTopAndToast()
        {
            var group = LevelUIHelper.CreateRect("InGameHUD", root);
            LevelUIHelper.Stretch(group);
            inGameGroup = group.gameObject;

            var topBar = LevelUIHelper.CreateBox("TopBar", group, new Color(0.14f, 0.21f, 0.24f, 0.92f));
            topBarRect = topBar.rectTransform;
            topBarRect.anchorMin = new Vector2(0f, 1f);
            topBarRect.anchorMax = new Vector2(1f, 1f);
            topBarRect.pivot = new Vector2(0.5f, 1f);
            topBarRect.sizeDelta = new Vector2(0f, 146f);

            var topVlg = topBar.gameObject.AddComponent<VerticalLayoutGroup>();
            topVlg.padding = new RectOffset(14, 14, 10, 8);
            topVlg.spacing = 6f;
            topVlg.childControlWidth = true;
            topVlg.childControlHeight = true;
            topVlg.childForceExpandWidth = true;
            topVlg.childForceExpandHeight = false;

            // 第一排：關卡名稱、時間、倍速、重玩、選單
            var row1 = LevelUIHelper.CreateRect("TopRow1", topBarRect);
            var row1Le = row1.gameObject.AddComponent<LayoutElement>();
            row1Le.preferredHeight = 46f;
            row1Le.flexibleHeight = 0f;
            var r1Hlg = row1.gameObject.AddComponent<HorizontalLayoutGroup>();
            r1Hlg.spacing = 8f;
            r1Hlg.childAlignment = TextAnchor.MiddleLeft;
            r1Hlg.childControlWidth = true;
            r1Hlg.childControlHeight = true;
            r1Hlg.childForceExpandWidth = false;
            r1Hlg.childForceExpandHeight = false;

            titleText = LevelUIHelper.CreateText("LevelTitle", row1, skin, "1-1", 22f, TextAlignmentOptions.MidlineLeft, Color.white, false);
            titleText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            timeText = LevelUIHelper.CreateText("Time", row1, skin, "00:00", 20f, TextAlignmentOptions.Center, new Color(1f, 0.93f, 0.6f), false);
            timeText.gameObject.AddComponent<LayoutElement>().preferredWidth = 96f;

            pauseBtn = LevelUIHelper.CreateButton("PauseBtn", row1, skin, "暫停", () => controller.SetTimeScale(0f), skin.buttonNeutral, null, skin.textDark, 16f, 62f, 38f);
            speed1Btn = LevelUIHelper.CreateButton("Speed1Btn", row1, skin, "1x", () => controller.SetTimeScale(1f), skin.buttonPrimary, null, Color.white, 16f, 48f, 38f);
            speed2Btn = LevelUIHelper.CreateButton("Speed2Btn", row1, skin, "2x", () => controller.SetTimeScale(2f), skin.buttonNeutral, null, skin.textDark, 16f, 48f, 38f);

            LevelUIHelper.CreateButton("RestartBtn", row1, skin, "重玩", () =>
            {
                ShowConfirm("確定要重新開始本關嗎？目前進度將會重設。", () => controller.RestartLevel());
            }, skin.buttonNeutral, null, skin.textDark, 16f, 64f, 38f);

            LevelUIHelper.CreateButton("MenuBtn", row1, skin, "選單", () =>
            {
                ShowConfirm("確定要返回關卡列表嗎？", () => controller.ReturnToLevelSelect());
            }, skin.buttonNeutral, null, skin.textDark, 16f, 64f, 38f);

            // 第二排：目標進度、士氣、人力、主倉庫按鈕
            var row2 = LevelUIHelper.CreateRect("TopRow2", topBarRect);
            var row2Le = row2.gameObject.AddComponent<LayoutElement>();
            row2Le.preferredHeight = 72f;
            row2Le.flexibleHeight = 0f;
            var r2Hlg = row2.gameObject.AddComponent<HorizontalLayoutGroup>();
            r2Hlg.spacing = 8f;
            r2Hlg.childAlignment = TextAnchor.MiddleLeft;
            r2Hlg.childControlWidth = true;
            r2Hlg.childControlHeight = true;
            r2Hlg.childForceExpandWidth = false;
            r2Hlg.childForceExpandHeight = false;

            objectiveText = LevelUIHelper.CreateText("Objectives", row2, skin, "目標", 17f, TextAlignmentOptions.MidlineLeft, Color.white, true);
            objectiveText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            var statusCol = LevelUIHelper.CreateRect("StatusCol", row2);
            statusCol.gameObject.AddComponent<LayoutElement>().preferredWidth = 128f;
            var sVlg = statusCol.gameObject.AddComponent<VerticalLayoutGroup>();
            sVlg.spacing = 2f;
            sVlg.childControlWidth = true;
            sVlg.childControlHeight = true;
            sVlg.childForceExpandHeight = false;

            moraleText = LevelUIHelper.CreateText("Morale", statusCol, skin, "士氣 +0", 17f, TextAlignmentOptions.MidlineRight, new Color(0.75f, 1f, 0.78f), false);
            workerText = LevelUIHelper.CreateText("Workers", statusCol, skin, "閒置 0/0", 17f, TextAlignmentOptions.MidlineRight, new Color(1f, 0.95f, 0.75f), false);

            LevelUIHelper.CreateButton("WarehouseBtn", row2, skin, "主倉庫", OpenWarehouseInspector,
                skin.buttonSecondary, null, Color.white, 18f, 94f, 46f);

            // 操作提示 Toast
            var toastBg = LevelUIHelper.CreateBox("Toast", group, new Color(0.12f, 0.14f, 0.16f, 0.88f));
            toastBg.rectTransform.anchorMin = new Vector2(0.5f, 1f);
            toastBg.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            toastBg.rectTransform.pivot = new Vector2(0.5f, 1f);
            toastBg.rectTransform.anchoredPosition = new Vector2(0f, -156f);
            toastBg.rectTransform.sizeDelta = new Vector2(560f, 40f);
            toastText = LevelUIHelper.CreateText("ToastText", toastBg.rectTransform, skin, "", 19f, TextAlignmentOptions.Center, new Color(1f, 0.95f, 0.72f), false);
            LevelUIHelper.Stretch(toastText.rectTransform, 10, 4, 10, 4);
            toastObj = toastBg.gameObject;
            toastObj.SetActive(false);
        }

        #region 對外畫面控制 API

        public void ShowLevelSelect()
        {
            CloseInspector(true);
            UnbindSession();
            if (modalsView != null) modalsView.HideAllImmediate();
            if (inGameGroup != null) inGameGroup.SetActive(false);
            if (selectView != null) selectView.SetVisible(true);
        }

        public void ShowBriefing(LevelConfig cfg)
        {
            if (modalsView != null) modalsView.ShowBriefing(cfg);
        }

        public void HideBriefing(bool immediate = false)
        {
            if (modalsView != null) modalsView.HideBriefing(immediate);
        }

        public void ShowInGame()
        {
            if (selectView != null) selectView.SetVisible(false);
            if (modalsView != null) modalsView.HideAllImmediate();
            if (inGameGroup != null) inGameGroup.SetActive(true);
            CloseInspector(true);
            BindSession(controller != null ? controller.Session : null);
            RefreshTopBarAll();
            ShowToast("點擊星球土地建造或管理建築，拖曳旋轉星球");
        }

        public void ShowToast(string message)
        {
            if (string.IsNullOrEmpty(message) || toastText == null || toastObj == null) return;
            toastText.text = message;
            toastObj.SetActive(true);
            toastTimer = 2.6f;
        }

        public void OpenLandInspector(int landIndex)
        {
            if (inspectorView != null) inspectorView.OpenLand(landIndex);
        }

        public void OpenWarehouseInspector()
        {
            if (inspectorView != null) inspectorView.OpenWarehouse();
        }

        public void CloseInspector(bool immediate = false)
        {
            if (inspectorView != null) inspectorView.Close(immediate);
        }

        public void ShowConfirm(string message, Action onConfirm)
        {
            if (modalsView != null) modalsView.ShowConfirm(message, onConfirm);
        }

        public void HideConfirm(bool immediate = false)
        {
            if (modalsView != null) modalsView.HideConfirm(immediate);
        }

        public void ShowResult(LevelOutcome outcome, LevelConfig cfg, float elapsed, bool firstClear, bool hasNextLevel)
        {
            CloseInspector();
            if (modalsView != null) modalsView.ShowResult(outcome, cfg, elapsed, firstClear, hasNextLevel);
        }

        /// <summary>回傳目前 HUD 在螢幕上方與下方占用的比例（0～1），供攝影機避開 UI 置中使用。</summary>
        public void GetSafeViewportInsets(out float topFraction, out float bottomFraction)
        {
            topFraction = 0f;
            bottomFraction = 0f;
            float screenH = Screen.height;
            if (screenH <= 1f || inGameGroup == null || !inGameGroup.activeInHierarchy) return;

            if (topBarRect != null && topBarRect.gameObject.activeInHierarchy)
            {
                topBarRect.GetWorldCorners(uiCorners);
                topFraction = Mathf.Clamp01(1f - (uiCorners[0].y / screenH));
            }

            if (inspectorView != null && inspectorView.IsVisible && inspectorView.IsActiveInHierarchy && inspectorView.PanelRect != null)
            {
                inspectorView.PanelRect.GetWorldCorners(uiCorners);
                bottomFraction = Mathf.Clamp01(uiCorners[1].y / screenH);
            }
        }

        public void OnSessionLandChanged(LandSlot slot)
        {
            if (inGameGroup != null && inGameGroup.activeSelf)
            {
                RefreshMoraleText();
                RefreshObjectives();
            }
            if (inspectorView != null) inspectorView.OnLandChanged(slot);
        }

        #endregion

        #region 模擬事件訂閱與頂部列更新

        private void BindSession(LevelSession session)
        {
            if (boundSession == session) return;
            UnbindSession();
            boundSession = session;
            if (boundSession == null) return;

            boundSession.OnWorkersChanged += HandleWorkersChanged;
            boundSession.OnProduced += HandleProduced;
            boundSession.OnBuildingStateChanged += HandleBuildingStateChanged;
            boundSession.MainStorage.OnChanged += HandleMainStorageChanged;
            boundSession.Food.OnChanged += HandleFoodPolicyChanged;
        }

        private void UnbindSession()
        {
            if (boundSession == null) return;
            boundSession.OnWorkersChanged -= HandleWorkersChanged;
            boundSession.OnProduced -= HandleProduced;
            boundSession.OnBuildingStateChanged -= HandleBuildingStateChanged;
            boundSession.MainStorage.OnChanged -= HandleMainStorageChanged;
            boundSession.Food.OnChanged -= HandleFoodPolicyChanged;
            boundSession = null;
        }

        private void RequestResetProgress()
        {
            ShowConfirm("確定要清除所有關卡的通關紀錄嗎？", () =>
            {
                LevelProgressStore.ResetAll();
                if (selectView != null) selectView.Refresh();
            });
        }

        private void HandleTimeScaleChanged(float scale)
        {
            if (inGameGroup != null && inGameGroup.activeSelf) RefreshSpeedButtons();
        }

        private void HandleWorkersChanged()
        {
            if (inGameGroup == null || !inGameGroup.activeSelf) return;
            RefreshWorkerText();
            if (inspectorView != null) inspectorView.OnWorkersChanged();
        }

        private void HandleProduced(LandSlot slot, IngredientKind kind, int amount)
        {
            if (inGameGroup != null && inGameGroup.activeSelf) RefreshObjectives();
        }

        private void HandleBuildingStateChanged(BuildingUnit building)
        {
            if (inspectorView != null) inspectorView.OnBuildingStateChanged(building);
        }

        private void HandleMainStorageChanged()
        {
            if (inGameGroup == null || !inGameGroup.activeSelf) return;
            RefreshObjectives();
            if (inspectorView != null) inspectorView.OnMainStorageChanged();
        }

        private void HandleFoodPolicyChanged()
        {
            if (inspectorView != null) inspectorView.OnFoodPolicyChanged();
        }

        private void RefreshTopBarAll()
        {
            var session = controller != null ? controller.Session : null;
            if (session == null) return;
            titleText.text = session.Config.levelId + " " + session.Config.displayName;
            lastDisplayedSecond = -1;
            RefreshTimeText();
            RefreshObjectives();
            RefreshMoraleText();
            RefreshWorkerText();
            RefreshSpeedButtons();
        }

        private void RefreshTimeText()
        {
            var session = controller != null ? controller.Session : null;
            if (session == null) return;
            float displaySeconds = session.Config.timeLimitSeconds > 0f
                ? Mathf.Max(0f, session.Config.timeLimitSeconds - session.Elapsed)
                : session.Elapsed;
            int wholeSec = Mathf.FloorToInt(displaySeconds);
            if (wholeSec == lastDisplayedSecond) return;
            lastDisplayedSecond = wholeSec;

            timeText.text = session.Config.timeLimitSeconds > 0f
                ? ("剩餘 " + LevelUIHelper.FormatTime(displaySeconds))
                : LevelUIHelper.FormatTime(displaySeconds);
        }

        private void RefreshObjectives()
        {
            var session = controller != null ? controller.Session : null;
            if (session == null) return;
            var parts = new List<string>();
            foreach (var o in session.Config.objectives)
            {
                int cur = session.ObjectiveCurrent(o);
                string mark = cur >= o.amount ? "✓ " : "• ";
                parts.Add(mark + session.ObjectiveLabel(o) + " (" + Mathf.Min(cur, o.amount) + "/" + o.amount + ")");
            }
            objectiveText.text = string.Join("   ", parts);
        }

        private void RefreshMoraleText()
        {
            var session = controller != null ? controller.Session : null;
            if (session == null) return;
            moraleText.text = "士氣 +" + Mathf.RoundToInt(session.PlanetMorale);
        }

        private void RefreshWorkerText()
        {
            var session = controller != null ? controller.Session : null;
            if (session == null) return;
            workerText.text = "閒置 " + session.WorkerCount(WorkerRole.Idle) + " / 總計 " + session.Workers.Count;
        }

        private void RefreshSpeedButtons()
        {
            if (controller == null) return;
            float ts = controller.TimeScale;
            SetSpeedBtnStyle(pauseBtn, ts <= 0.01f);
            SetSpeedBtnStyle(speed1Btn, ts > 0.01f && ts < 1.5f);
            SetSpeedBtnStyle(speed2Btn, ts >= 1.5f);
        }

        private void SetSpeedBtnStyle(Button btn, bool active)
        {
            if (btn == null || skin == null) return;
            var img = btn.GetComponent<Image>();
            img.sprite = active ? skin.buttonPrimary : skin.buttonNeutral;
            var tmp = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (tmp != null) tmp.color = active ? Color.white : skin.textDark;
        }

        private void Update()
        {
            if (toastObj != null && toastObj.activeSelf)
            {
                toastTimer -= Time.unscaledDeltaTime;
                if (toastTimer <= 0f) toastObj.SetActive(false);
            }

            if (inGameGroup == null || !inGameGroup.activeSelf || controller == null || controller.Session == null) return;

            RefreshTimeText();
            if (inspectorView != null) inspectorView.TickProgressText();
        }

        #endregion
    }
}
