using System;
using System.Collections.Generic;
using System.Linq;
using PlantPlanet.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 關卡星球完整介面：
    /// 1. 關卡選擇列表（進入關卡）
    /// 2. 關卡說明確認（確定目標與條件）
    /// 3. 關卡內 HUD（目標進度、時間／暫停／倍速、士氣、人力、主倉庫、土地／建築操作面板）
    /// 4. 確認視窗與通關／失敗結算
    /// </summary>
    public class LevelHUD : MonoBehaviour
    {
        /// <summary>提供關卡流程與時間控制的控制器。</summary>
        private LevelGameController controller;
        /// <summary>目前關卡使用的資料庫。</summary>
        private LevelGameDatabase db;
        /// <summary>關卡畫面使用的圖片、字型與配色。</summary>
        private LevelUISkin skin;

        /// <summary>關卡介面的根矩形容器。</summary>
        private RectTransform root;

        // 畫面群組
        /// <summary>關卡選擇畫面的根物件。</summary>
        private GameObject levelSelectScreen;
        /// <summary>放置關卡選項的捲動內容容器。</summary>
        private RectTransform levelListContent;

        /// <summary>關卡簡報視窗的根物件。</summary>
        private GameObject briefingOverlay;
        /// <summary>放置關卡簡報內容的容器。</summary>
        private RectTransform briefingBody;
        /// <summary>目前正在顯示簡報的關卡。</summary>
        private LevelConfig briefingConfig;

        /// <summary>遊戲中介面的根物件。</summary>
        private GameObject inGameGroup;
        /// <summary>目前關卡名稱的文字元件。</summary>
        private TextMeshProUGUI titleText;
        /// <summary>關卡時間的文字元件。</summary>
        private TextMeshProUGUI timeText;
        /// <summary>通關目標進度的文字元件。</summary>
        private TextMeshProUGUI objectiveText;
        /// <summary>星球士氣的文字元件。</summary>
        private TextMeshProUGUI moraleText;
        /// <summary>工人人力統計的文字元件。</summary>
        private TextMeshProUGUI workerText;
        /// <summary>暫停模擬的按鈕。</summary>
        private Button pauseBtn;
        /// <summary>切換至正常速度的按鈕。</summary>
        private Button speed1Btn;
        /// <summary>切換至加速模擬的按鈕。</summary>
        private Button speed2Btn;

        /// <summary>短暫提示訊息的根物件。</summary>
        private GameObject toastObj;
        /// <summary>短暫提示的文字元件。</summary>
        private TextMeshProUGUI toastText;
        /// <summary>提示剩餘顯示秒數。</summary>
        private float toastTimer;

        /// <summary>土地或倉庫資訊面板的根物件。</summary>
        private GameObject inspectorPanel;
        /// <summary>資訊面板的標題文字。</summary>
        private TextMeshProUGUI inspectorTitle;
        /// <summary>放置資訊面板內容的容器。</summary>
        private RectTransform inspectorBody;
        /// <summary>目前檢視的土地索引，負值代表未選取。</summary>
        private int inspectedLandIndex = -1;
        /// <summary>資訊面板是否正在顯示主倉庫。</summary>
        private bool inspectorShowingWarehouse;

        /// <summary>確認視窗的根物件。</summary>
        private GameObject confirmOverlay;
        /// <summary>確認視窗的訊息文字。</summary>
        private TextMeshProUGUI confirmMessage;
        /// <summary>使用者確認後執行的動作。</summary>
        private Action confirmAction;

        /// <summary>關卡結算視窗的根物件。</summary>
        private GameObject resultOverlay;
        /// <summary>關卡結算的標題文字。</summary>
        private TextMeshProUGUI resultTitle;
        /// <summary>結算時間、獎勵或失敗原因的文字。</summary>
        private TextMeshProUGUI resultDetail;
        /// <summary>進入下一關的按鈕。</summary>
        private Button resultNextBtn;

        /// <summary>目前已訂閱事件的關卡模擬。</summary>
        private LevelSession boundSession;
        /// <summary>目前已訂閱庫存變更事件的建築本地倉庫。</summary>
        private LevelStorage inspectedBuildingStorage;
        /// <summary>上次顯示在頂部時間列的整數秒數。</summary>
        private int lastDisplayedSecond = -1;

        /// <summary>空地建造按鈕的元件快取。</summary>
        private struct BuildOptionBinding
        {
            public BuildingDef def;
            public bool terrainOk;
            public Button button;
            public Image image;
            public TextMeshProUGUI label;
        }

        /// <summary>生產配方列的動態元件快取。</summary>
        private struct RecipeRowBinding
        {
            public int recipeIndex;
            public Image emergencyImg;
            public TextMeshProUGUI emergencyLabel;
            public Button minusBtn;
            public TextMeshProUGUI countText;
            public Button plusBtn;
            public Image plusImg;
            public TextMeshProUGUI plusLabel;
        }

        /// <summary>供應食物切換按鈕的元件快取。</summary>
        private struct FoodToggleBinding
        {
            public IngredientKind kind;
            public string displayName;
            public Image image;
            public TextMeshProUGUI label;
        }

        private readonly List<BuildOptionBinding> buildOptionBindings = new List<BuildOptionBinding>();
        private readonly List<RecipeRowBinding> recipeRowBindings = new List<RecipeRowBinding>();
        private readonly List<FoodToggleBinding> foodToggleBindings = new List<FoodToggleBinding>();

        private BuildingUnit upgradeBindingBuilding;
        private Button upgradeBtn;
        private Image upgradeBtnImage;
        private TextMeshProUGUI upgradeBtnLabel;

        private BuildingUnit progressBindingBuilding;
        private TextMeshProUGUI progressBindingText;
        private bool progressBindingIsUpgrade;
        private int lastProgressTenth = -1;

        private BuildingUnit productionBindingBuilding;
        private TextMeshProUGUI localStockText;

        private bool storageInspectorActive;
        private BuildingUnit storageBindingBuilding;
        private TextMeshProUGUI haulerLabelText;
        private Button haulerMinusBtn;
        private TextMeshProUGUI haulerCountText;
        private Button haulerPlusBtn;
        private Image haulerPlusImg;
        private TextMeshProUGUI haulerPlusLabel;
        private TextMeshProUGUI mainStockText;
        private TextMeshProUGUI foodModeLabel;
        private TextMeshProUGUI minStaminaText;
        private Button stamDownBtn;
        private Button stamUpBtn;

        /// <summary>連接控制器與資料庫，建立關卡介面。</summary>
        /// <param name="ctrl">負責關卡流程的控制器。</param>
        /// <param name="database">提供關卡、建築、材料與介面資料的資料庫。</param>
        public void Init(LevelGameController ctrl, LevelGameDatabase database)
        {
            if (controller != null) controller.OnTimeScaleChanged -= HandleTimeScaleChanged;
            controller = ctrl;
            if (controller != null) controller.OnTimeScaleChanged += HandleTimeScaleChanged;

            db = database;
            skin = database != null ? database.skin : null;

            BuildCanvas();
            BuildLevelSelect();
            BuildBriefing();
            BuildInGameHUD();
            BuildConfirmModal();
            BuildResultOverlay();

            ShowLevelSelect();
        }

        /// <summary>銷毀介面時解除所有資料事件訂閱。</summary>
        private void OnDestroy()
        {
            UnbindSession();
            if (controller != null) controller.OnTimeScaleChanged -= HandleTimeScaleChanged;
        }

        /// <summary>訂閱指定關卡模擬的資料變更事件。</summary>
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

        /// <summary>解除目前關卡模擬與建築倉庫的事件訂閱。</summary>
        private void UnbindSession()
        {
            ClearInspectorBindings();
            if (boundSession == null) return;

            boundSession.OnWorkersChanged -= HandleWorkersChanged;
            boundSession.OnProduced -= HandleProduced;
            boundSession.OnBuildingStateChanged -= HandleBuildingStateChanged;
            boundSession.MainStorage.OnChanged -= HandleMainStorageChanged;
            boundSession.Food.OnChanged -= HandleFoodPolicyChanged;
            boundSession = null;
        }

        /// <summary>清除資訊面板的動態元件快取並解除建築本地倉庫訂閱。</summary>
        private void ClearInspectorBindings()
        {
            if (inspectedBuildingStorage != null)
            {
                inspectedBuildingStorage.OnChanged -= HandleLocalStorageChanged;
                inspectedBuildingStorage = null;
            }

            buildOptionBindings.Clear();
            recipeRowBindings.Clear();
            foodToggleBindings.Clear();

            upgradeBindingBuilding = null;
            upgradeBtn = null;
            upgradeBtnImage = null;
            upgradeBtnLabel = null;

            progressBindingBuilding = null;
            progressBindingText = null;
            progressBindingIsUpgrade = false;
            lastProgressTenth = -1;

            productionBindingBuilding = null;
            localStockText = null;

            storageInspectorActive = false;
            storageBindingBuilding = null;
            haulerLabelText = null;
            haulerMinusBtn = null;
            haulerCountText = null;
            haulerPlusBtn = null;
            haulerPlusImg = null;
            haulerPlusLabel = null;
            mainStockText = null;
            foodModeLabel = null;
            minStaminaText = null;
            stamDownBtn = null;
            stamUpBtn = null;
        }

        /// <summary>建立關卡介面的 Canvas 與根容器。</summary>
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

        #region 1. 關卡選擇

        /// <summary>建立關卡選擇畫面。</summary>
        private void BuildLevelSelect()
        {
            var bg = LevelUIHelper.CreateBox("LevelSelectScreen", root, new Color(0.14f, 0.25f, 0.28f, 0.96f));
            LevelUIHelper.Stretch(bg.rectTransform);
            levelSelectScreen = bg.gameObject;

            var panel = LevelUIHelper.CreatePanel("MainCard", bg.rectTransform, skin);
            LevelUIHelper.Stretch(panel.rectTransform, 24, 28, 24, 28);

            var vlg = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(22, 22, 26, 20);
            vlg.spacing = 12f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // 標題列
            var header = LevelUIHelper.CreateRect("Header", panel.rectTransform);
            var hlg = header.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.spacing = 10f;
            var headerLe = header.gameObject.AddComponent<LayoutElement>();
            headerLe.preferredHeight = 56f;
            headerLe.flexibleHeight = 0f;

            var hTitle = LevelUIHelper.CreateText("Title", header, skin, "殖米星球 — 關卡選擇", 30f, TextAlignmentOptions.MidlineLeft);
            hTitle.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            LevelUIHelper.CreateButton("ResetBtn", header, skin, "重置進度", () =>
            {
                ShowConfirm("確定要清除所有關卡的通關紀錄嗎？", () =>
                {
                    LevelProgressStore.ResetAll();
                    RefreshLevelSelect();
                });
            }, skin != null ? skin.buttonNeutral : null, null, skin != null ? skin.textDark : Color.black, 18f, 128f, 44f);

            // 副標說明
            var sub = LevelUIHelper.CreateText("Sub", panel.rectTransform, skin, "選擇星球開始挑戰：建造建築 → 指派工人採集與搬運 → 升級解鎖合成 → 達成目標通關", 18f, TextAlignmentOptions.MidlineLeft);
            var subLe = sub.gameObject.AddComponent<LayoutElement>();
            subLe.preferredHeight = 46f;
            subLe.flexibleHeight = 0f;

            // 關卡捲動清單
            var (scroll, content) = LevelUIHelper.CreateScrollView("LevelList", panel.rectTransform, true);
            var sle = scroll.gameObject.AddComponent<LayoutElement>();
            sle.flexibleHeight = 1f;
            levelListContent = content;
        }

        /// <summary>顯示關卡選擇畫面並更新清單。</summary>
        public void ShowLevelSelect()
        {
            CloseInspector();
            UnbindSession();
            levelSelectScreen.SetActive(true);
            briefingOverlay.SetActive(false);
            inGameGroup.SetActive(false);
            resultOverlay.SetActive(false);
            confirmOverlay.SetActive(false);
            RefreshLevelSelect();
        }

        /// <summary>依關卡進度重新建立選擇清單。</summary>
        private void RefreshLevelSelect()
        {
            LevelUIHelper.ClearChildren(levelListContent);
            if (db == null || db.levels == null) return;

            for (int i = 0; i < db.levels.levels.Count; i++)
            {
                var cfg = db.levels.levels[i];
                if (cfg == null) continue;
                int idx = i;
                bool unlocked = LevelProgressStore.IsUnlocked(db.levels, i);
                bool cleared = LevelProgressStore.IsCleared(cfg.levelId);
                float best = LevelProgressStore.BestTime(cfg.levelId);

                var card = LevelUIHelper.CreateBox("Card_" + cfg.levelId, levelListContent,
                    unlocked ? new Color(1f, 0.98f, 0.92f, 1f) : new Color(0.84f, 0.84f, 0.82f, 0.85f),
                    skin != null ? skin.slot : null, 4f);
                var cardLe = card.gameObject.AddComponent<LayoutElement>();
                cardLe.preferredHeight = 138f;
                cardLe.flexibleHeight = 0f;

                var row = card.gameObject.AddComponent<HorizontalLayoutGroup>();
                row.padding = new RectOffset(22, 18, 12, 12);
                row.spacing = 12f;
                row.childAlignment = TextAnchor.MiddleLeft;
                row.childControlWidth = true;
                row.childControlHeight = true;
                row.childForceExpandWidth = false;
                row.childForceExpandHeight = false;

                // 左側資訊
                var info = LevelUIHelper.CreateRect("Info", card.rectTransform);
                info.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
                var infoVlg = info.gameObject.AddComponent<VerticalLayoutGroup>();
                infoVlg.spacing = 6f;
                infoVlg.childControlWidth = true;
                infoVlg.childControlHeight = true;
                infoVlg.childForceExpandHeight = false;

                string stars = new string('★', Mathf.Clamp(cfg.difficulty, 1, 5));
                string status = cleared ? ("  [已通關 " + LevelUIHelper.FormatTime(best) + "]") : (unlocked ? "  [可挑戰]" : "  [未解鎖]");
                LevelUIHelper.CreateText("Name", info, skin, cfg.levelId + " " + cfg.displayName + " " + stars + status, 22f, TextAlignmentOptions.MidlineLeft,
                    cleared ? skin.positive : (unlocked ? skin.textDark : new Color(0.45f, 0.45f, 0.45f)));

                string objSummary = string.Join(" ｜ ", cfg.objectives.Select(o => LevelSession.BuildObjectiveLabel(o, db)));
                LevelUIHelper.CreateText("Obj", info, skin, "目標：" + objSummary + (cfg.timeLimitSeconds > 0 ? "（限時 " + LevelUIHelper.FormatTime(cfg.timeLimitSeconds) + "）" : ""), 16f, TextAlignmentOptions.MidlineLeft);

                // 右側進入按鈕
                var btn = LevelUIHelper.CreateButton("EnterBtn", card.rectTransform, skin, unlocked ? "進入關卡" : "未解鎖",
                    () => ShowBriefing(cfg),
                    unlocked ? skin.buttonPrimary : skin.buttonNeutral,
                    null,
                    unlocked ? skin.textLight : new Color(0.4f, 0.4f, 0.4f),
                    20f, 132f, 58f);
                btn.interactable = unlocked;
            }
        }

        #endregion

        #region 2. 關卡說明確認

        /// <summary>建立關卡簡報視窗。</summary>
        private void BuildBriefing()
        {
            var dim = LevelUIHelper.CreateBox("BriefingOverlay", root, new Color(0f, 0f, 0f, 0.65f));
            LevelUIHelper.Stretch(dim.rectTransform);
            briefingOverlay = dim.gameObject;

            var card = LevelUIHelper.CreatePanel("BriefingCard", dim.rectTransform, skin);
            card.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            card.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            card.rectTransform.sizeDelta = new Vector2(640f, 640f);

            var vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(30, 30, 30, 26);
            vlg.spacing = 12f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandHeight = false;

            var body = LevelUIHelper.CreateRect("Body", card.rectTransform);
            body.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;
            var bodyVlg = body.gameObject.AddComponent<VerticalLayoutGroup>();
            bodyVlg.spacing = 10f;
            bodyVlg.childControlWidth = true;
            bodyVlg.childControlHeight = true;
            bodyVlg.childForceExpandHeight = false;
            briefingBody = body;

            var actions = LevelUIHelper.CreateRect("Actions", card.rectTransform);
            actions.gameObject.AddComponent<LayoutElement>().preferredHeight = 56f;
            var ahlg = actions.gameObject.AddComponent<HorizontalLayoutGroup>();
            ahlg.spacing = 16f;
            ahlg.childAlignment = TextAnchor.MiddleRight;
            ahlg.childControlWidth = true;
            ahlg.childControlHeight = true;
            ahlg.childForceExpandWidth = false;

            LevelUIHelper.CreateButton("BackBtn", actions, skin, "返回", () => briefingOverlay.SetActive(false),
                skin != null ? skin.buttonNeutral : null, null, skin != null ? skin.textDark : Color.black, 22f, 150f, 50f);
            LevelUIHelper.CreateButton("StartBtn", actions, skin, "開始關卡", () =>
            {
                if (briefingConfig != null) controller.StartLevel(briefingConfig);
            }, skin != null ? skin.buttonPrimary : null, null, skin != null ? skin.textLight : Color.white, 22f, 180f, 50f);
        }

        /// <summary>顯示指定關卡的故事、目標及開始選項。</summary>
        /// <param name="cfg">要填入或顯示的關卡設定。</param>
        public void ShowBriefing(LevelConfig cfg)
        {
            briefingConfig = cfg;
            LevelUIHelper.ClearChildren(briefingBody);

            LevelUIHelper.CreateText("Title", briefingBody, skin, cfg.levelId + "  " + cfg.displayName, 30f, TextAlignmentOptions.MidlineLeft);
            if (!string.IsNullOrEmpty(cfg.story))
                LevelUIHelper.CreateText("Story", briefingBody, skin, cfg.story, 20f, TextAlignmentOptions.TopLeft);

            string modeLabel = cfg.objectiveMode == ObjectiveMode.All ? "（全部達成）" : "（達成任一項）";
            LevelUIHelper.CreateText("ObjHeader", briefingBody, skin, "通關目標" + modeLabel + "：", 22f, TextAlignmentOptions.MidlineLeft, skin.positive);
            foreach (var o in cfg.objectives)
            {
                LevelUIHelper.CreateText("Obj", briefingBody, skin, "  • " + LevelSession.BuildObjectiveLabel(o, db), 20f, TextAlignmentOptions.MidlineLeft);
            }

            string limitStr = cfg.timeLimitSeconds > 0 ? LevelUIHelper.FormatTime(cfg.timeLimitSeconds) : "無限制";
            LevelUIHelper.CreateText("Info", briefingBody, skin,
                "星球土地：" + cfg.LandCount + " 塊 ｜ 初始工人：" + cfg.initialWorkers + " 位 ｜ 時間限制：" + limitStr,
                19f, TextAlignmentOptions.MidlineLeft);

            LevelUIHelper.CreateText("InitItems", briefingBody, skin,
                "初始物資：" + ItemAmountUtil.Format(cfg.initialStorage, db.ingredients),
                19f, TextAlignmentOptions.MidlineLeft);

            if (cfg.rewards != null && cfg.rewards.Count > 0)
            {
                LevelUIHelper.CreateText("Rewards", briefingBody, skin,
                    "首次通關獎勵：" + string.Join("、", cfg.rewards),
                    19f, TextAlignmentOptions.MidlineLeft, skin.positive);
            }

            briefingOverlay.SetActive(true);
        }

        #endregion

        #region 3. 關卡內 HUD

        /// <summary>建立遊戲中的頂部資訊列與建築資訊面板。</summary>
        private void BuildInGameHUD()
        {
            var group = LevelUIHelper.CreateRect("InGameHUD", root);
            LevelUIHelper.Stretch(group);
            inGameGroup = group.gameObject;

            // 上方資訊列（兩排，直式與橫式皆清晰不重疊）
            var topBar = LevelUIHelper.CreateBox("TopBar", group, new Color(0.14f, 0.21f, 0.24f, 0.92f));
            topBar.rectTransform.anchorMin = new Vector2(0f, 1f);
            topBar.rectTransform.anchorMax = new Vector2(1f, 1f);
            topBar.rectTransform.pivot = new Vector2(0.5f, 1f);
            topBar.rectTransform.sizeDelta = new Vector2(0f, 146f);

            var topVlg = topBar.gameObject.AddComponent<VerticalLayoutGroup>();
            topVlg.padding = new RectOffset(14, 14, 10, 8);
            topVlg.spacing = 6f;
            topVlg.childControlWidth = true;
            topVlg.childControlHeight = true;
            topVlg.childForceExpandWidth = true;
            topVlg.childForceExpandHeight = false;

            // 第一排：關卡名稱、時間、倍速、重玩、選單
            var row1 = LevelUIHelper.CreateRect("TopRow1", topBar.rectTransform);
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

            // 第二排：目標進度 + 士氣 + 人力 + 主倉庫按鈕
            var row2 = LevelUIHelper.CreateRect("TopRow2", topBar.rectTransform);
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

            LevelUIHelper.CreateButton("WarehouseBtn", row2, skin, "主倉庫", () => OpenWarehouseInspector(),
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

            // 下方土地／建築檢查面板
            var insp = LevelUIHelper.CreatePanel("InspectorPanel", group, skin);
            insp.rectTransform.anchorMin = new Vector2(0f, 0f);
            insp.rectTransform.anchorMax = new Vector2(1f, 0f);
            insp.rectTransform.pivot = new Vector2(0.5f, 0f);
            insp.rectTransform.anchoredPosition = new Vector2(0f, 10f);
            insp.rectTransform.sizeDelta = new Vector2(-20f, 380f);
            inspectorPanel = insp.gameObject;

            var inspVlg = insp.gameObject.AddComponent<VerticalLayoutGroup>();
            inspVlg.padding = new RectOffset(18, 18, 16, 14);
            inspVlg.spacing = 8f;
            inspVlg.childControlWidth = true;
            inspVlg.childControlHeight = true;
            inspVlg.childForceExpandHeight = false;

            var inspHeader = LevelUIHelper.CreateRect("Header", insp.rectTransform);
            var inspHeaderLe = inspHeader.gameObject.AddComponent<LayoutElement>();
            inspHeaderLe.preferredHeight = 42f;
            inspHeaderLe.flexibleHeight = 0f;
            var ihlg = inspHeader.gameObject.AddComponent<HorizontalLayoutGroup>();
            ihlg.childAlignment = TextAnchor.MiddleLeft;
            ihlg.childControlWidth = true;
            ihlg.childControlHeight = true;
            ihlg.childForceExpandWidth = false;
            ihlg.childForceExpandHeight = false;

            inspectorTitle = LevelUIHelper.CreateText("Title", inspHeader, skin, "", 22f, TextAlignmentOptions.MidlineLeft);
            inspectorTitle.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            LevelUIHelper.CreateButton("CloseBtn", inspHeader, skin, "關閉", () => CloseInspector(),
                skin.buttonNeutral, null, skin.textDark, 18f, 84f, 36f);

            var (inspScroll, inspContent) = LevelUIHelper.CreateScrollView("InspectorScroll", insp.rectTransform, true);
            inspScroll.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;
            inspectorBody = inspContent;

            inspectorPanel.SetActive(false);
        }

        /// <summary>切換至遊戲中介面。</summary>
        public void ShowInGame()
        {
            levelSelectScreen.SetActive(false);
            briefingOverlay.SetActive(false);
            inGameGroup.SetActive(true);
            resultOverlay.SetActive(false);
            confirmOverlay.SetActive(false);
            CloseInspector();
            BindSession(controller != null ? controller.Session : null);
            RefreshTopBarAll();
            ShowToast("點擊星球土地建造或管理建築，拖曳旋轉星球");
        }

        /// <summary>短暫顯示操作或系統訊息。</summary>
        /// <param name="message">要顯示或傳遞的訊息。</param>
        public void ShowToast(string message)
        {
            if (string.IsNullOrEmpty(message)) return;
            toastText.text = message;
            toastObj.SetActive(true);
            toastTimer = 2.6f;
        }

        /// <summary>開啟指定土地的資訊與操作面板。</summary>
        /// <param name="landIndex">土地在星球清單中的索引。</param>
        public void OpenLandInspector(int landIndex)
        {
            inspectorShowingWarehouse = false;
            inspectedLandIndex = landIndex;
            inspectorPanel.SetActive(true);
            RebuildInspector();
        }

        /// <summary>開啟主倉庫的庫存與供餐設定面板。</summary>
        public void OpenWarehouseInspector()
        {
            var session = controller.Session;
            if (session == null) return;
            var house = session.MainWarehouse;
            if (house != null)
            {
                controller.PlanetView.SelectLand(house.Land.Index);
                inspectedLandIndex = house.Land.Index;
            }
            else
            {
                inspectedLandIndex = -1;
            }
            inspectorShowingWarehouse = true;
            inspectorPanel.SetActive(true);
            RebuildInspector();
        }

        /// <summary>關閉目前的資訊面板並清除選取狀態。</summary>
        public void CloseInspector()
        {
            inspectedLandIndex = -1;
            inspectorShowingWarehouse = false;
            ClearInspectorBindings();
            if (inspectorPanel != null) inspectorPanel.SetActive(false);
            if (controller != null && controller.PlanetView != null)
                controller.PlanetView.SelectLand(-1);
        }

        /// <summary>依土地變更事件更新頂部狀態與目前開啟的資訊面板。</summary>
        /// <param name="slot">資料已變更的土地。</param>
        public void OnSessionLandChanged(LandSlot slot)
        {
            if (inGameGroup != null && inGameGroup.activeSelf)
            {
                RefreshMoraleText();
                RefreshObjectives();
            }

            if (inspectorPanel != null && inspectorPanel.activeSelf && slot != null)
            {
                var session = controller != null ? controller.Session : null;
                bool matchesInspected = inspectorShowingWarehouse
                    ? (session != null && session.MainWarehouse != null && session.MainWarehouse.Land.Index == slot.Index)
                    : (inspectedLandIndex == slot.Index);
                if (matchesInspected) RebuildInspector();
            }
        }

        /// <summary>依模擬倍速變更更新頂部倍速按鈕樣式。</summary>
        private void HandleTimeScaleChanged(float scale)
        {
            if (inGameGroup == null || !inGameGroup.activeSelf) return;
            RefreshSpeedButtons();
        }

        /// <summary>依工人職務或人數變更原地更新頂部與面板中的工人按鈕與文字。</summary>
        private void HandleWorkersChanged()
        {
            if (inGameGroup == null || !inGameGroup.activeSelf) return;
            RefreshWorkerText();
            if (!inspectorPanel.activeSelf) return;
            RefreshProductionWorkers();
            RefreshStorageWorkers();
        }

        /// <summary>依建築產出事件更新通關目標進度。</summary>
        private void HandleProduced(LandSlot slot, IngredientKind kind, int amount)
        {
            if (inGameGroup == null || !inGameGroup.activeSelf) return;
            RefreshObjectives();
        }

        /// <summary>依建築狀態變更（如緊急供料）原地更新對應按鈕。</summary>
        private void HandleBuildingStateChanged(BuildingUnit building)
        {
            if (inspectorPanel == null || !inspectorPanel.activeSelf) return;
            if (productionBindingBuilding != null && productionBindingBuilding == building)
                RefreshProductionEmergency();
        }

        /// <summary>依共用主倉庫變動原地更新目標、建造／升級按鈕與庫存文字。</summary>
        private void HandleMainStorageChanged()
        {
            if (inGameGroup == null || !inGameGroup.activeSelf) return;
            RefreshObjectives();
            if (!inspectorPanel.activeSelf) return;
            RefreshBuildOptions();
            RefreshUpgradeButton();
            RefreshMainStock();
        }

        /// <summary>依建築本地倉庫變動原地更新本地庫存文字。</summary>
        private void HandleLocalStorageChanged()
        {
            if (inspectorPanel == null || !inspectorPanel.activeSelf) return;
            RefreshLocalStock();
        }

        /// <summary>依供餐設定變動原地更新供餐按鈕與文字。</summary>
        private void HandleFoodPolicyChanged()
        {
            if (inspectorPanel == null || !inspectorPanel.activeSelf) return;
            RefreshFoodPolicy();
        }

        /// <summary>依土地或倉庫狀態重新建立資訊面板內容（僅於開啟面板或建築結構變更時呼叫）。</summary>
        private void RebuildInspector()
        {
            var session = controller.Session;
            if (session == null) return;
            ClearInspectorBindings();
            LevelUIHelper.ClearChildren(inspectorBody);

            if (inspectorShowingWarehouse)
            {
                BuildStorageInspector(session, session.MainWarehouse);
                return;
            }

            if (inspectedLandIndex < 0 || inspectedLandIndex >= session.Lands.Count) return;
            var land = session.Lands[inspectedLandIndex];

            if (land.IsEmpty)
            {
                BuildEmptyLandInspector(session, land);
                return;
            }

            var b = land.Building;
            if (b.UnderConstruction && !b.IsOperational)
            {
                BuildConstructionInspector(session, b);
                return;
            }

            if (b.IsStorage)
            {
                BuildStorageInspector(session, b);
            }
            else if (b.IsProduction)
            {
                BuildProductionInspector(session, b);
            }
            else
            {
                BuildMoraleInspector(session, b);
            }
        }

        /// <summary>建立空地的地形資訊與可建造建築清單。</summary>
        /// <param name="session">目前關卡的模擬資料。</param>
        /// <param name="land">要查詢或更新的土地資料。</param>
        private void BuildEmptyLandInspector(LevelSession session, LandSlot land)
        {
            inspectorTitle.text = "土地 #" + (land.Index + 1) + "（" + PlanetView.TerrainLabel(land.Terrain) + "）— 選擇建造建築";
            var options = session.GetBuildOptions(land);

            foreach (var opt in options)
            {
                var def = opt.def;
                var lv1 = def.GetLevel(1);
                var row = LevelUIHelper.CreateBox("Build_" + def.kind, inspectorBody, new Color(1f, 0.99f, 0.95f, 1f), skin.slot, 4f);
                row.gameObject.AddComponent<LayoutElement>().preferredHeight = 62f;

                var hlg = row.gameObject.AddComponent<HorizontalLayoutGroup>();
                hlg.padding = new RectOffset(12, 12, 6, 6);
                hlg.spacing = 12f;
                hlg.childAlignment = TextAnchor.MiddleLeft;
                hlg.childControlWidth = true;
                hlg.childControlHeight = true;
                hlg.childForceExpandWidth = false;

                if (def.sprite != null)
                {
                    var iconRt = LevelUIHelper.CreateRect("Icon", row.rectTransform);
                    var iconImg = iconRt.gameObject.AddComponent<Image>();
                    iconImg.sprite = def.sprite;
                    iconImg.preserveAspect = true;
                    var ile = iconRt.gameObject.AddComponent<LayoutElement>();
                    ile.preferredWidth = 46f;
                    ile.preferredHeight = 46f;
                }

                string costStr = ItemAmountUtil.Format(lv1.cost, db.ingredients);
                string desc = def.displayName + "（" + lv1.buildTime + "s）  花費：" + costStr;
                if (!string.IsNullOrEmpty(def.description)) desc += "\n" + def.description;
                var txt = LevelUIHelper.CreateText("Desc", row.rectTransform, skin, desc, 17f, TextAlignmentOptions.MidlineLeft);
                txt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

                string btnLabel = !opt.terrainOk ? "地形不符" : (!opt.affordable ? "材料不足" : "建造");
                var btn = LevelUIHelper.CreateButton("BuildBtn", row.rectTransform, skin, btnLabel, () =>
                {
                    var res = session.Build(land.Index, def.kind);
                    if (!string.IsNullOrEmpty(res.message)) ShowToast(res.message);
                }, opt.CanBuild ? skin.buttonPrimary : skin.buttonNeutral, null,
                    opt.CanBuild ? Color.white : new Color(0.45f, 0.45f, 0.45f), 18f, 110f, 44f);
                btn.interactable = opt.CanBuild;

                buildOptionBindings.Add(new BuildOptionBinding
                {
                    def = def,
                    terrainOk = opt.terrainOk,
                    button = btn,
                    image = btn.GetComponent<Image>(),
                    label = btn.GetComponentInChildren<TextMeshProUGUI>(),
                });
            }
        }

        /// <summary>原地更新空地建造按鈕的可點擊狀態與樣式。</summary>
        private void RefreshBuildOptions()
        {
            if (buildOptionBindings.Count == 0 || controller == null || controller.Session == null) return;
            var session = controller.Session;
            for (int i = 0; i < buildOptionBindings.Count; i++)
            {
                var binding = buildOptionBindings[i];
                bool affordable = session.MainStorage.HasAll(binding.def.GetLevel(1).cost);
                bool canBuild = binding.terrainOk && affordable;
                binding.button.interactable = canBuild;
                if (binding.image != null && skin != null)
                    binding.image.sprite = canBuild ? skin.buttonPrimary : skin.buttonNeutral;
                if (binding.label != null)
                {
                    binding.label.text = !binding.terrainOk ? "地形不符" : (!affordable ? "材料不足" : "建造");
                    binding.label.color = canBuild ? Color.white : new Color(0.45f, 0.45f, 0.45f);
                }
            }
        }

        /// <summary>建立施工進度與取消施工的操作內容。</summary>
        /// <param name="session">目前關卡的模擬資料。</param>
        /// <param name="b">正在施工的建築。</param>
        private void BuildConstructionInspector(LevelSession session, BuildingUnit b)
        {
            inspectorTitle.text = b.Def.displayName + " — 建造中";
            float remain = Mathf.Max(0f, b.BuildDuration - b.BuildElapsed);

            var row = LevelUIHelper.CreateRect("Row", inspectorBody);
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = 56f;
            var hlg = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 16f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;

            var txt = LevelUIHelper.CreateText("Info", row, skin,
                "自動施工中… 進度 " + Mathf.RoundToInt(b.BuildProgress01 * 100f) + "%（剩餘 " + remain.ToString("0.0") + " 秒）",
                20f, TextAlignmentOptions.MidlineLeft);
            txt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            progressBindingBuilding = b;
            progressBindingText = txt;
            progressBindingIsUpgrade = false;
            lastProgressTenth = Mathf.RoundToInt(remain * 10f);

            LevelUIHelper.CreateButton("CancelBtn", row, skin, "取消建造", () =>
            {
                var res = session.CancelConstruction(b.Land.Index);
                if (!string.IsNullOrEmpty(res.message)) ShowToast(res.message);
            }, skin.buttonDanger, null, Color.white, 18f, 130f, 44f);
        }

        /// <summary>建立生產配方、人力及緊急供料的操作內容。</summary>
        /// <param name="session">目前關卡的模擬資料。</param>
        /// <param name="b">要顯示配方與工人的生產建築。</param>
        private void BuildProductionInspector(LevelSession session, BuildingUnit b)
        {
            productionBindingBuilding = b;

            // 升級與拆除列
            AddBuildingActionRow(session, b);

            // 配方列表
            for (int r = 0; r < b.Recipes.Count; r++)
            {
                int recipeIdx = r;
                var recipe = b.Recipes[r];

                var row = LevelUIHelper.CreateBox("Recipe_" + r, inspectorBody, new Color(1f, 0.99f, 0.95f, 1f), skin.slot, 4f);
                row.gameObject.AddComponent<LayoutElement>().preferredHeight = 54f;

                var hlg = row.gameObject.AddComponent<HorizontalLayoutGroup>();
                hlg.padding = new RectOffset(12, 12, 5, 5);
                hlg.spacing = 10f;
                hlg.childAlignment = TextAnchor.MiddleLeft;
                hlg.childControlWidth = true;
                hlg.childControlHeight = true;
                hlg.childForceExpandWidth = false;

                string inStr = recipe.HasInputs ? (ItemAmountUtil.Format(recipe.inputs, db.ingredients) + "  →  ") : "基礎採集  →  ";
                string outStr = ItemAmountUtil.Format(recipe.outputs, db.ingredients);
                var label = LevelUIHelper.CreateText("RecipeLabel", row.rectTransform, skin,
                    inStr + outStr + "（" + recipe.duration.ToString("0.#") + "s）", 19f, TextAlignmentOptions.MidlineLeft);
                label.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

                Image emgImg = null;
                TextMeshProUGUI emgLabel = null;
                if (recipe.HasInputs)
                {
                    var emgBtn = LevelUIHelper.CreateButton("EmgBtn", row.rectTransform, skin, "緊急供料", () =>
                    {
                        var res = session.ToggleEmergency(b.Land.Index, recipeIdx);
                        if (!string.IsNullOrEmpty(res.message)) ShowToast(res.message);
                    }, skin.buttonNeutral, null, skin.textDark, 16f, 96f, 38f);
                    emgImg = emgBtn.GetComponent<Image>();
                    emgLabel = emgBtn.GetComponentInChildren<TextMeshProUGUI>();
                }

                var minusBtn = LevelUIHelper.CreateButton("Minus", row.rectTransform, skin, "-", () =>
                {
                    var res = session.UnassignProducer(b.Land.Index, recipeIdx);
                    if (!res.ok) ShowToast(res.message);
                }, skin.buttonNeutral, null, skin.textDark, 22f, 44f, 38f);

                var countTxt = LevelUIHelper.CreateText("Cnt", row.rectTransform, skin, "0/" + b.WorkerSlots, 19f, TextAlignmentOptions.Center, skin.textDark, false);
                countTxt.gameObject.AddComponent<LayoutElement>().preferredWidth = 56f;

                var plusBtn = LevelUIHelper.CreateButton("Plus", row.rectTransform, skin, "+", () =>
                {
                    var res = session.AssignProducer(b.Land.Index, recipeIdx);
                    if (!res.ok) ShowToast(res.message);
                }, skin.buttonNeutral, null, skin.textDark, 22f, 44f, 38f);

                recipeRowBindings.Add(new RecipeRowBinding
                {
                    recipeIndex = recipeIdx,
                    emergencyImg = emgImg,
                    emergencyLabel = emgLabel,
                    minusBtn = minusBtn,
                    countText = countTxt,
                    plusBtn = plusBtn,
                    plusImg = plusBtn.GetComponent<Image>(),
                    plusLabel = plusBtn.GetComponentInChildren<TextMeshProUGUI>(),
                });
            }

            // 本地倉庫摘要
            if (b.Storage != null)
            {
                localStockText = LevelUIHelper.CreateText("LocalStock", inspectorBody, skin, "", 17f, TextAlignmentOptions.MidlineLeft);
                inspectedBuildingStorage = b.Storage;
                inspectedBuildingStorage.OnChanged += HandleLocalStorageChanged;
            }

            RefreshProductionWorkers();
            RefreshProductionEmergency();
            RefreshLocalStock();
        }

        /// <summary>原地更新生產建築的人力標題與各配方增減按鈕。</summary>
        private void RefreshProductionWorkers()
        {
            if (productionBindingBuilding == null || controller == null || controller.Session == null) return;
            var session = controller.Session;
            var b = productionBindingBuilding;
            int assigned = session.AssignedCount(b);
            int idle = session.WorkerCount(WorkerRole.Idle);
            inspectorTitle.text = b.Def.displayName + " Lv" + b.Level + "（人力 " + assigned + "/" + b.WorkerSlots + "，閒置工人 " + idle + "）";

            bool canAdd = assigned < b.WorkerSlots && idle > 0;
            for (int i = 0; i < recipeRowBindings.Count; i++)
            {
                var row = recipeRowBindings[i];
                int onRecipe = session.AssignedCount(b, row.recipeIndex);
                row.minusBtn.interactable = onRecipe > 0;
                row.countText.text = onRecipe + "/" + b.WorkerSlots;
                row.plusBtn.interactable = canAdd;
                if (row.plusImg != null && skin != null)
                    row.plusImg.sprite = canAdd ? skin.buttonPrimary : skin.buttonNeutral;
                if (row.plusLabel != null)
                    row.plusLabel.color = canAdd ? Color.white : new Color(0.45f, 0.45f, 0.45f);
            }
        }

        /// <summary>原地更新生產建築各配方的緊急供料按鈕樣式。</summary>
        private void RefreshProductionEmergency()
        {
            if (productionBindingBuilding == null) return;
            var b = productionBindingBuilding;
            for (int i = 0; i < recipeRowBindings.Count; i++)
            {
                var row = recipeRowBindings[i];
                if (row.emergencyImg == null) continue;
                bool emergency = b.EmergencyStamp.ContainsKey(row.recipeIndex);
                if (skin != null)
                    row.emergencyImg.sprite = emergency ? skin.buttonDanger : skin.buttonNeutral;
                if (row.emergencyLabel != null)
                {
                    row.emergencyLabel.text = emergency ? "緊急中" : "緊急供料";
                    row.emergencyLabel.color = emergency ? Color.white : (skin != null ? skin.textDark : Color.black);
                }
            }
        }

        /// <summary>原地更新建築本地倉庫庫存文字。</summary>
        private void RefreshLocalStock()
        {
            if (localStockText == null || productionBindingBuilding == null || productionBindingBuilding.Storage == null) return;
            var items = productionBindingBuilding.Storage.NonEmptyItems();
            string stockStr = items.Count == 0
                ? "（空）"
                : string.Join("、", items.Select(p => db.ingredients.DisplayName(p.Key) + "×" + p.Value));
            localStockText.text = "建築本地倉庫：" + stockStr + "（搬運工會自動運回主倉庫或就近供料）";
        }

        /// <summary>建立倉庫庫存、搬運人力與供餐設定內容。</summary>
        /// <param name="session">目前關卡的模擬資料。</param>
        /// <param name="b">要顯示庫存與供餐設定的倉庫建築。</param>
        private void BuildStorageInspector(LevelSession session, BuildingUnit b)
        {
            storageInspectorActive = true;
            storageBindingBuilding = b;

            if (b != null) AddBuildingActionRow(session, b);

            // 搬運工指派列
            var haulRow = LevelUIHelper.CreateBox("HaulerRow", inspectorBody, new Color(1f, 0.99f, 0.95f, 1f), skin.slot, 4f);
            haulRow.gameObject.AddComponent<LayoutElement>().preferredHeight = 48f;
            var hhlg = haulRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            hhlg.padding = new RectOffset(12, 12, 4, 4);
            hhlg.spacing = 10f;
            hhlg.childAlignment = TextAnchor.MiddleLeft;
            hhlg.childControlWidth = true;
            hhlg.childControlHeight = true;
            hhlg.childForceExpandWidth = false;

            haulerLabelText = LevelUIHelper.CreateText("HLabel", haulRow.rectTransform, skin, "", 18f, TextAlignmentOptions.MidlineLeft);
            haulerLabelText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            haulerMinusBtn = LevelUIHelper.CreateButton("HMinus", haulRow.rectTransform, skin, "-", () =>
            {
                session.UnassignHauler();
            }, skin.buttonNeutral, null, skin.textDark, 22f, 44f, 36f);

            haulerCountText = LevelUIHelper.CreateText("HCnt", haulRow.rectTransform, skin, "0", 20f, TextAlignmentOptions.Center, skin.textDark, false);
            haulerCountText.gameObject.AddComponent<LayoutElement>().preferredWidth = 40f;

            haulerPlusBtn = LevelUIHelper.CreateButton("HPlus", haulRow.rectTransform, skin, "+", () =>
            {
                var res = session.AssignHauler();
                if (!res.ok) ShowToast(res.message);
            }, skin.buttonNeutral, null, skin.textDark, 22f, 44f, 36f);
            haulerPlusImg = haulerPlusBtn.GetComponent<Image>();
            haulerPlusLabel = haulerPlusBtn.GetComponentInChildren<TextMeshProUGUI>();

            // 共用庫存清單
            mainStockText = LevelUIHelper.CreateText("MainStock", inspectorBody, skin, "", 18f, TextAlignmentOptions.MidlineLeft);

            // 自動供餐設定列（模式與門檻）
            var foodRow = LevelUIHelper.CreateRect("FoodRow", inspectorBody);
            var foodRowLe = foodRow.gameObject.AddComponent<LayoutElement>();
            foodRowLe.preferredHeight = 42f;
            foodRowLe.flexibleHeight = 0f;
            var fhlg = foodRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            fhlg.spacing = 8f;
            fhlg.childAlignment = TextAnchor.MiddleLeft;
            fhlg.childControlWidth = true;
            fhlg.childControlHeight = true;
            fhlg.childForceExpandWidth = false;
            fhlg.childForceExpandHeight = false;

            var foodModeBtn = LevelUIHelper.CreateButton("FoodModeBtn", foodRow, skin, "", () =>
            {
                session.Food.ToggleMode();
            }, skin.buttonSecondary, null, Color.white, 16f, 195f, 36f);
            foodModeLabel = foodModeBtn.GetComponentInChildren<TextMeshProUGUI>();

            minStaminaText = LevelUIHelper.CreateText("MinStam", foodRow, skin, "", 17f, TextAlignmentOptions.MidlineLeft, skin.textDark, false);
            minStaminaText.gameObject.AddComponent<LayoutElement>().preferredWidth = 148f;

            stamDownBtn = LevelUIHelper.CreateButton("StamDown", foodRow, skin, "-10", () =>
            {
                session.Food.SetMinStamina(session.Food.MinStamina - 10f, session.Balance.maxStamina);
            }, skin.buttonNeutral, null, skin.textDark, 16f, 52f, 34f);

            stamUpBtn = LevelUIHelper.CreateButton("StamUp", foodRow, skin, "+10", () =>
            {
                session.Food.SetMinStamina(session.Food.MinStamina + 10f, session.Balance.maxStamina);
            }, skin.buttonNeutral, null, skin.textDark, 16f, 52f, 34f);

            // 食物供應開關列
            var foodItemsRow = LevelUIHelper.CreateRect("FoodItemsRow", inspectorBody);
            var foodItemsLe = foodItemsRow.gameObject.AddComponent<LayoutElement>();
            foodItemsLe.preferredHeight = 40f;
            foodItemsLe.flexibleHeight = 0f;
            var fihlg = foodItemsRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            fihlg.spacing = 8f;
            fihlg.childAlignment = TextAnchor.MiddleLeft;
            fihlg.childControlWidth = true;
            fihlg.childControlHeight = true;
            fihlg.childForceExpandWidth = false;
            fihlg.childForceExpandHeight = false;

            LevelUIHelper.CreateText("FoodLabel", foodItemsRow, skin, "供應食物：", 17f, TextAlignmentOptions.MidlineLeft, skin.textDark, false)
                .gameObject.AddComponent<LayoutElement>().preferredWidth = 90f;

            foreach (var def in db.ingredients.items)
            {
                if (def == null || !def.isFood) continue;
                var kind = def.kind;
                var fBtn = LevelUIHelper.CreateButton("Food_" + kind, foodItemsRow, skin, def.displayName, () =>
                {
                    session.Food.ToggleSupplied(kind);
                }, skin.buttonNeutral, null, skin.textDark, 16f, 108f, 34f);

                foodToggleBindings.Add(new FoodToggleBinding
                {
                    kind = kind,
                    displayName = def.displayName,
                    image = fBtn.GetComponent<Image>(),
                    label = fBtn.GetComponentInChildren<TextMeshProUGUI>(),
                });
            }

            RefreshStorageWorkers();
            RefreshMainStock();
            RefreshFoodPolicy();
        }

        /// <summary>原地更新主倉庫的搬運工統計與增減按鈕。</summary>
        private void RefreshStorageWorkers()
        {
            if (!storageInspectorActive || controller == null || controller.Session == null) return;
            var session = controller.Session;
            string title = storageBindingBuilding != null ? (storageBindingBuilding.Def.displayName + " Lv" + storageBindingBuilding.Level) : "主倉庫";
            int haulers = session.WorkerCount(WorkerRole.Hauler);
            int idle = session.WorkerCount(WorkerRole.Idle);

            inspectorTitle.text = title + " — 共用庫存、搬運工（" + haulers + "）與供餐設定";
            if (haulerLabelText != null)
                haulerLabelText.text = "搬運工（負責將成品運回主倉庫，並把原料送往合成建築）｜閒置工人：" + idle;
            if (haulerMinusBtn != null) haulerMinusBtn.interactable = haulers > 0;
            if (haulerCountText != null) haulerCountText.text = haulers.ToString();
            if (haulerPlusBtn != null) haulerPlusBtn.interactable = idle > 0;
            if (haulerPlusImg != null && skin != null)
                haulerPlusImg.sprite = idle > 0 ? skin.buttonPrimary : skin.buttonNeutral;
            if (haulerPlusLabel != null)
                haulerPlusLabel.color = idle > 0 ? Color.white : new Color(0.45f, 0.45f, 0.45f);
        }

        /// <summary>原地更新共用主倉庫的庫存清單文字。</summary>
        private void RefreshMainStock()
        {
            if (mainStockText == null || controller == null || controller.Session == null) return;
            var items = controller.Session.MainStorage.NonEmptyItems();
            string stockStr = items.Count == 0
                ? "（目前無物資）"
                : string.Join(" ｜ ", items.Select(p => db.ingredients.DisplayName(p.Key) + " ×" + p.Value));
            mainStockText.text = "共用主倉庫：" + stockStr;
        }

        /// <summary>原地更新自動供餐設定的文字與按鈕狀態。</summary>
        private void RefreshFoodPolicy()
        {
            if (!storageInspectorActive || controller == null || controller.Session == null) return;
            var session = controller.Session;
            if (foodModeLabel != null)
            {
                foodModeLabel.text = session.Food.Mode == FoodSelectMode.ClosestFit
                    ? "選餐：預設(差額最小)"
                    : "選餐：吃飽優先";
            }
            if (minStaminaText != null)
                minStaminaText.text = "進食門檻體力：" + Mathf.RoundToInt(session.Food.MinStamina);
            if (stamDownBtn != null) stamDownBtn.interactable = session.Food.MinStamina > 0.01f;
            if (stamUpBtn != null) stamUpBtn.interactable = session.Food.MinStamina < session.Balance.maxStamina - 0.01f;

            for (int i = 0; i < foodToggleBindings.Count; i++)
            {
                var binding = foodToggleBindings[i];
                bool on = session.Food.Supplied.Contains(binding.kind);
                if (binding.image != null && skin != null)
                    binding.image.sprite = on ? skin.buttonPrimary : skin.buttonNeutral;
                if (binding.label != null)
                {
                    binding.label.text = (on ? "✓ " : "✕ ") + binding.displayName;
                    binding.label.color = on ? Color.white : (skin != null ? skin.textDark : Color.black);
                }
            }
        }

        /// <summary>建立士氣建築的資訊內容。</summary>
        /// <param name="session">目前關卡的模擬資料。</param>
        /// <param name="b">要顯示士氣效果的建築。</param>
        private void BuildMoraleInspector(LevelSession session, BuildingUnit b)
        {
            inspectorTitle.text = b.Def.displayName + " Lv" + b.Level + "（提供星球士氣 +" + b.MoraleProvided.ToString("0.#") + "）";
            AddBuildingActionRow(session, b);
            LevelUIHelper.CreateText("Desc", inspectorBody, skin,
                "此建築存在期間持續提升全星球士氣，加快所有工人的採集、合成與搬運速度。", 19f, TextAlignmentOptions.MidlineLeft);
        }

        /// <summary>加入建築升級與拆除等操作按鈕。</summary>
        /// <param name="session">目前關卡的模擬資料。</param>
        /// <param name="b">要提供升級與拆除操作的建築。</param>
        private void AddBuildingActionRow(LevelSession session, BuildingUnit b)
        {
            var row = LevelUIHelper.CreateRect("ActionRow", inspectorBody);
            var rowLe = row.gameObject.AddComponent<LayoutElement>();
            rowLe.preferredHeight = 52f;
            rowLe.flexibleHeight = 0f;
            var hlg = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(6, 6, 2, 2);
            hlg.spacing = 8f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            if (b.IsUpgrading)
            {
                float remain = Mathf.Max(0f, b.BuildDuration - b.BuildElapsed);
                var info = LevelUIHelper.CreateText("Upgrading", row, skin,
                    "正在升級至 Lv" + b.TargetLevel + "… " + Mathf.RoundToInt(b.BuildProgress01 * 100f) + "%（剩餘 " + remain.ToString("0.0") + "s）",
                    18f, TextAlignmentOptions.MidlineLeft, skin.positive);
                info.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

                progressBindingBuilding = b;
                progressBindingText = info;
                progressBindingIsUpgrade = true;
                lastProgressTenth = Mathf.RoundToInt(remain * 10f);

                LevelUIHelper.CreateButton("CancelUpBtn", row, skin, "取消升級", () =>
                {
                    var res = session.CancelConstruction(b.Land.Index);
                    if (!string.IsNullOrEmpty(res.message)) ShowToast(res.message);
                }, skin.buttonDanger, null, Color.white, 17f, 110f, 40f);
            }
            else if (b.CanUpgrade)
            {
                var nextLv = b.Def.GetLevel(b.Level + 1);
                string extra = "";
                if (b.Def.isMainWarehouse && session.Config.canAddPopulation && nextLv.populationGain > 0)
                    extra = "（+" + nextLv.populationGain + " 工人）";
                else if (b.IsProduction)
                    extra = "（人力上限 " + nextLv.workerSlots + "，解鎖新配方）";
                else if (b.Def.role == BuildingRole.Morale)
                    extra = "（士氣 +" + nextLv.morale + "）";

                var info = LevelUIHelper.CreateText("UpgradeInfo", row, skin,
                    "升級至 Lv" + (b.Level + 1) + extra + " ｜ 花費：" + ItemAmountUtil.Format(nextLv.cost, db.ingredients),
                    18f, TextAlignmentOptions.MidlineLeft);
                info.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

                upgradeBindingBuilding = b;
                upgradeBtn = LevelUIHelper.CreateButton("UpgradeBtn", row, skin, "升級", () =>
                {
                    var res = session.Upgrade(b.Land.Index);
                    if (!string.IsNullOrEmpty(res.message)) ShowToast(res.message);
                }, skin.buttonNeutral, null, skin.textDark, 18f, 110f, 40f);
                upgradeBtnImage = upgradeBtn.GetComponent<Image>();
                upgradeBtnLabel = upgradeBtn.GetComponentInChildren<TextMeshProUGUI>();
                RefreshUpgradeButton();
            }
            else
            {
                var info = LevelUIHelper.CreateText("MaxInfo", row, skin, "已達最高等級（Lv" + b.Level + "）", 18f, TextAlignmentOptions.MidlineLeft);
                info.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            }

            if (!b.Def.isMainWarehouse)
            {
                LevelUIHelper.CreateButton("DemolishBtn", row, skin, "拆除", () =>
                {
                    string warn = "確定要拆除 " + b.Def.displayName + " 嗎？\n拆除不退還建造材料，建築內剩餘庫存也會一併消失。";
                    ShowConfirm(warn, () =>
                    {
                        var res = session.Demolish(b.Land.Index);
                        if (!string.IsNullOrEmpty(res.message)) ShowToast(res.message);
                        CloseInspector();
                    });
                }, skin.buttonDanger, null, Color.white, 17f, 82f, 40f);
            }
        }

        /// <summary>原地更新升級按鈕的可點擊狀態與樣式。</summary>
        private void RefreshUpgradeButton()
        {
            if (upgradeBtn == null || upgradeBindingBuilding == null || !upgradeBindingBuilding.CanUpgrade || controller == null || controller.Session == null) return;
            var nextLv = upgradeBindingBuilding.Def.GetLevel(upgradeBindingBuilding.Level + 1);
            bool affordable = controller.Session.MainStorage.HasAll(nextLv.cost);
            upgradeBtn.interactable = affordable;
            if (upgradeBtnImage != null && skin != null)
                upgradeBtnImage.sprite = affordable ? skin.buttonPrimary : skin.buttonNeutral;
            if (upgradeBtnLabel != null)
            {
                upgradeBtnLabel.text = affordable ? "升級" : "材料不足";
                upgradeBtnLabel.color = affordable ? Color.white : new Color(0.45f, 0.45f, 0.45f);
            }
        }

        /// <summary>原地更新建造或升級的純文字進度（不更動任何按鈕）。</summary>
        private void RefreshProgressText()
        {
            if (progressBindingBuilding == null || progressBindingText == null || !progressBindingBuilding.UnderConstruction) return;
            float remain = Mathf.Max(0f, progressBindingBuilding.BuildDuration - progressBindingBuilding.BuildElapsed);
            int tenth = Mathf.RoundToInt(remain * 10f);
            if (tenth == lastProgressTenth) return;
            lastProgressTenth = tenth;

            int pct = Mathf.RoundToInt(progressBindingBuilding.BuildProgress01 * 100f);
            progressBindingText.text = progressBindingIsUpgrade
                ? ("正在升級至 Lv" + progressBindingBuilding.TargetLevel + "… " + pct + "%（剩餘 " + remain.ToString("0.0") + "s）")
                : ("自動施工中… 進度 " + pct + "%（剩餘 " + remain.ToString("0.0") + " 秒）");
        }

        /// <summary>完整刷新頂部資訊列的所有欄位與倍速按鈕。</summary>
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

        /// <summary>僅在顯示秒數變化時更新頂部時間文字。</summary>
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

        /// <summary>更新頂部通關目標進度文字。</summary>
        private void RefreshObjectives()
        {
            var session = controller != null ? controller.Session : null;
            if (session == null) return;

            var parts = new List<string>();
            foreach (var o in session.Config.objectives)
            {
                int cur = session.ObjectiveCurrent(o);
                bool done = cur >= o.amount;
                string mark = done ? "✓ " : "• ";
                parts.Add(mark + session.ObjectiveLabel(o) + " (" + Mathf.Min(cur, o.amount) + "/" + o.amount + ")");
            }
            objectiveText.text = string.Join("   ", parts);
        }

        /// <summary>更新頂部星球士氣文字。</summary>
        private void RefreshMoraleText()
        {
            var session = controller != null ? controller.Session : null;
            if (session == null) return;
            moraleText.text = "士氣 +" + Mathf.RoundToInt(session.PlanetMorale);
        }

        /// <summary>更新頂部工人人力統計文字。</summary>
        private void RefreshWorkerText()
        {
            var session = controller != null ? controller.Session : null;
            if (session == null) return;
            int idle = session.WorkerCount(WorkerRole.Idle);
            int total = session.Workers.Count;
            workerText.text = "閒置 " + idle + " / 總計 " + total;
        }

        /// <summary>更新頂部暫停與倍速按鈕的高亮狀態。</summary>
        private void RefreshSpeedButtons()
        {
            if (controller == null) return;
            float ts = controller.TimeScale;
            SetSpeedBtnStyle(pauseBtn, ts <= 0.01f);
            SetSpeedBtnStyle(speed1Btn, ts > 0.01f && ts < 1.5f);
            SetSpeedBtnStyle(speed2Btn, ts >= 1.5f);
        }

        /// <summary>依是否選取調整倍速按鈕的圖示與文字配色。</summary>
        /// <param name="btn">要更新樣式的按鈕。</param>
        /// <param name="active">是否套用選取狀態的樣式。</param>
        private void SetSpeedBtnStyle(Button btn, bool active)
        {
            if (btn == null || skin == null) return;
            var img = btn.GetComponent<Image>();
            img.sprite = active ? skin.buttonPrimary : skin.buttonNeutral;
            var tmp = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (tmp != null) tmp.color = active ? Color.white : skin.textDark;
        }

        #endregion

        #region 4. 確認與結算視窗

        /// <summary>建立可供重複使用的確認視窗。</summary>
        private void BuildConfirmModal()
        {
            var dim = LevelUIHelper.CreateBox("ConfirmOverlay", root, new Color(0f, 0f, 0f, 0.65f));
            LevelUIHelper.Stretch(dim.rectTransform);
            confirmOverlay = dim.gameObject;

            var card = LevelUIHelper.CreatePanel("ConfirmCard", dim.rectTransform, skin);
            card.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            card.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            card.rectTransform.sizeDelta = new Vector2(520f, 240f);

            var vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(28, 28, 28, 24);
            vlg.spacing = 18f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandHeight = false;

            confirmMessage = LevelUIHelper.CreateText("Msg", card.rectTransform, skin, "", 22f, TextAlignmentOptions.Center);
            confirmMessage.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            var actions = LevelUIHelper.CreateRect("Actions", card.rectTransform);
            actions.gameObject.AddComponent<LayoutElement>().preferredHeight = 50f;
            var hlg = actions.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 16f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;

            LevelUIHelper.CreateButton("NoBtn", actions, skin, "取消", () => confirmOverlay.SetActive(false),
                skin.buttonNeutral, null, skin.textDark, 20f, 130f, 46f);
            LevelUIHelper.CreateButton("YesBtn", actions, skin, "確定", () =>
            {
                confirmOverlay.SetActive(false);
                var act = confirmAction;
                confirmAction = null;
                if (act != null) act();
            }, skin.buttonDanger, null, Color.white, 20f, 130f, 46f);

            confirmOverlay.SetActive(false);
        }

        /// <summary>顯示確認訊息，確認後執行指定動作。</summary>
        /// <param name="message">要顯示或傳遞的訊息。</param>
        /// <param name="onConfirm">使用者確認後執行的動作。</param>
        public void ShowConfirm(string message, Action onConfirm)
        {
            confirmMessage.text = message;
            confirmAction = onConfirm;
            confirmOverlay.SetActive(true);
        }

        /// <summary>建立關卡結算視窗與操作按鈕。</summary>
        private void BuildResultOverlay()
        {
            var dim = LevelUIHelper.CreateBox("ResultOverlay", root, new Color(0f, 0f, 0f, 0.72f));
            LevelUIHelper.Stretch(dim.rectTransform);
            resultOverlay = dim.gameObject;

            var card = LevelUIHelper.CreatePanel("ResultCard", dim.rectTransform, skin);
            card.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            card.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            card.rectTransform.sizeDelta = new Vector2(600f, 380f);

            var vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(32, 32, 32, 28);
            vlg.spacing = 16f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandHeight = false;

            resultTitle = LevelUIHelper.CreateText("Title", card.rectTransform, skin, "關卡完成！", 36f, TextAlignmentOptions.Center, skin.positive);
            resultTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 52f;

            resultDetail = LevelUIHelper.CreateText("Detail", card.rectTransform, skin, "", 21f, TextAlignmentOptions.Center);
            resultDetail.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            var actions = LevelUIHelper.CreateRect("Actions", card.rectTransform);
            actions.gameObject.AddComponent<LayoutElement>().preferredHeight = 56f;
            var hlg = actions.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 14f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;

            LevelUIHelper.CreateButton("ListBtn", actions, skin, "關卡列表", () => controller.ReturnToLevelSelect(),
                skin.buttonNeutral, null, skin.textDark, 20f, 140f, 48f);
            LevelUIHelper.CreateButton("RetryBtn", actions, skin, "重玩本關", () => controller.RestartLevel(),
                skin.buttonSecondary, null, Color.white, 20f, 140f, 48f);
            resultNextBtn = LevelUIHelper.CreateButton("NextBtn", actions, skin, "下一關", () => controller.StartNextLevel(),
                skin.buttonPrimary, null, Color.white, 20f, 140f, 48f);

            resultOverlay.SetActive(false);
        }

        /// <summary>依關卡結果顯示通關時間、獎勵或失敗資訊。</summary>
        /// <param name="outcome">關卡目前或結束時的結果。</param>
        /// <param name="cfg">要填入或顯示的關卡設定。</param>
        /// <param name="elapsed">關卡已經過的秒數。</param>
        /// <param name="firstClear">本次是否為首次通關。</param>
        /// <param name="hasNextLevel">是否有下一關可供進入。</param>
        public void ShowResult(LevelOutcome outcome, LevelConfig cfg, float elapsed, bool firstClear, bool hasNextLevel)
        {
            CloseInspector();
            if (outcome == LevelOutcome.Cleared)
            {
                resultTitle.text = "關卡完成！";
                resultTitle.color = skin.positive;
                float best = LevelProgressStore.BestTime(cfg.levelId);
                string rewardLine = firstClear && cfg.rewards != null && cfg.rewards.Count > 0
                    ? ("\n獲得首次通關獎勵：" + string.Join("、", cfg.rewards))
                    : "\n（重複通關不再發放獎勵）";
                resultDetail.text = cfg.levelId + " " + cfg.displayName
                    + "\n通關時間：" + LevelUIHelper.FormatTime(elapsed)
                    + "\n最佳紀錄：" + LevelUIHelper.FormatTime(best)
                    + rewardLine;
                resultNextBtn.gameObject.SetActive(hasNextLevel);
            }
            else
            {
                resultTitle.text = "挑戰失敗";
                resultTitle.color = skin.negative;
                resultDetail.text = cfg.levelId + " " + cfg.displayName + "\n已超過關卡時間限制，請調整建築與工人配置後再試一次。";
                resultNextBtn.gameObject.SetActive(false);
            }
            resultOverlay.SetActive(true);
        }

        #endregion

        /// <summary>僅更新提示倒數、時間秒數與施工進度純文字（不重建面板也不更新按鈕）。</summary>
        private void Update()
        {
            if (toastObj != null && toastObj.activeSelf)
            {
                toastTimer -= Time.unscaledDeltaTime;
                if (toastTimer <= 0f) toastObj.SetActive(false);
            }

            if (inGameGroup == null || !inGameGroup.activeSelf || controller == null || controller.Session == null) return;

            RefreshTimeText();
            if (inspectorPanel != null && inspectorPanel.activeSelf) RefreshProgressText();
        }
    }
}
