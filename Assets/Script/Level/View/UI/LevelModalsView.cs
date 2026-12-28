using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 關卡中央彈窗視圖：統一管理關卡簡報、二次確認與關卡結算三個彈窗及其 DOTween 互動
    /// </summary>
    public class LevelModalsView
    {
        private readonly LevelGameController controller;
        private readonly LevelGameDatabase db;
        private readonly LevelUISkin skin;
        private readonly Func<bool> closeOnOutsideClick;

        // 簡報彈窗
        private GameObject briefingOverlay;
        private CanvasGroup briefingGroup;
        private RectTransform briefingCardRect;
        private RectTransform briefingBody;
        private LevelConfig briefingConfig;

        // 確認彈窗
        private GameObject confirmOverlay;
        private CanvasGroup confirmGroup;
        private RectTransform confirmCardRect;
        private TextMeshProUGUI confirmMessage;
        private Action confirmAction;

        // 結算彈窗
        private GameObject resultOverlay;
        private CanvasGroup resultGroup;
        private RectTransform resultCardRect;
        private TextMeshProUGUI resultTitle;
        private TextMeshProUGUI resultDetail;
        private Button resultNextBtn;

        public LevelModalsView(
            RectTransform parent,
            LevelGameController ctrl,
            LevelGameDatabase database,
            LevelUISkin uiSkin,
            Func<bool> allowOutsideClick)
        {
            controller = ctrl;
            db = database;
            skin = uiSkin;
            closeOnOutsideClick = allowOutsideClick;

            BuildBriefing(parent);
            BuildConfirmModal(parent);
            BuildResultOverlay(parent);
        }

        /// <summary>立即關閉所有中央彈窗（切換主畫面時呼叫）。</summary>
        public void HideAllImmediate()
        {
            HideBriefing(true);
            HideConfirm(true);
            LevelModalTween.HideModal(resultOverlay, resultGroup, resultCardRect, true);
        }

        /// <summary>銷毀前清理所有進行中的彈窗 Tween。</summary>
        public void Dispose()
        {
            LevelModalTween.Kill(briefingGroup, briefingCardRect);
            LevelModalTween.Kill(confirmGroup, confirmCardRect);
            LevelModalTween.Kill(resultGroup, resultCardRect);
        }

        #region 關卡簡報

        private void BuildBriefing(RectTransform parent)
        {
            var dim = LevelUIHelper.CreateBox("BriefingOverlay", parent, new Color(0f, 0f, 0f, 0.65f));
            LevelUIHelper.Stretch(dim.rectTransform);
            briefingOverlay = dim.gameObject;
            briefingGroup = dim.gameObject.AddComponent<CanvasGroup>();
            LevelModalTween.AttachOutsideClick(briefingOverlay, closeOnOutsideClick, () => HideBriefing());

            var card = LevelUIHelper.CreatePanel("BriefingCard", dim.rectTransform, skin);
            briefingCardRect = card.rectTransform;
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

            LevelUIHelper.CreateButton("BackBtn", actions, skin, "返回", () => HideBriefing(),
                skin != null ? skin.buttonNeutral : null, null, skin != null ? skin.textDark : Color.black, 22f, 150f, 50f);
            LevelUIHelper.CreateButton("StartBtn", actions, skin, "開始關卡", () =>
            {
                if (briefingConfig != null) controller.StartLevel(briefingConfig);
            }, skin != null ? skin.buttonPrimary : null, null, skin != null ? skin.textLight : Color.white, 22f, 180f, 50f);

            briefingOverlay.SetActive(false);
        }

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

            LevelModalTween.ShowModal(briefingOverlay, briefingGroup, briefingCardRect);
        }

        public void HideBriefing(bool immediate = false)
        {
            LevelModalTween.HideModal(briefingOverlay, briefingGroup, briefingCardRect, immediate);
        }

        #endregion

        #region 二次確認

        private void BuildConfirmModal(RectTransform parent)
        {
            var dim = LevelUIHelper.CreateBox("ConfirmOverlay", parent, new Color(0f, 0f, 0f, 0.65f));
            LevelUIHelper.Stretch(dim.rectTransform);
            confirmOverlay = dim.gameObject;
            confirmGroup = dim.gameObject.AddComponent<CanvasGroup>();
            LevelModalTween.AttachOutsideClick(confirmOverlay, closeOnOutsideClick, () => HideConfirm());

            var card = LevelUIHelper.CreatePanel("ConfirmCard", dim.rectTransform, skin);
            confirmCardRect = card.rectTransform;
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

            LevelUIHelper.CreateButton("NoBtn", actions, skin, "取消", () => HideConfirm(),
                skin.buttonNeutral, null, skin.textDark, 20f, 130f, 46f);
            LevelUIHelper.CreateButton("YesBtn", actions, skin, "確定", () =>
            {
                var act = confirmAction;
                confirmAction = null;
                HideConfirm();
                if (act != null) act();
            }, skin.buttonDanger, null, Color.white, 20f, 130f, 46f);

            confirmOverlay.SetActive(false);
        }

        public void ShowConfirm(string message, Action onConfirm)
        {
            confirmMessage.text = message;
            confirmAction = onConfirm;
            LevelModalTween.ShowModal(confirmOverlay, confirmGroup, confirmCardRect);
        }

        public void HideConfirm(bool immediate = false)
        {
            confirmAction = null;
            LevelModalTween.HideModal(confirmOverlay, confirmGroup, confirmCardRect, immediate);
        }

        #endregion

        #region 關卡結算

        private void BuildResultOverlay(RectTransform parent)
        {
            var dim = LevelUIHelper.CreateBox("ResultOverlay", parent, new Color(0f, 0f, 0f, 0.72f));
            LevelUIHelper.Stretch(dim.rectTransform);
            resultOverlay = dim.gameObject;
            resultGroup = dim.gameObject.AddComponent<CanvasGroup>();

            var card = LevelUIHelper.CreatePanel("ResultCard", dim.rectTransform, skin);
            resultCardRect = card.rectTransform;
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

        public void ShowResult(LevelOutcome outcome, LevelConfig cfg, float elapsed, bool firstClear, bool hasNextLevel)
        {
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
            LevelModalTween.ShowModal(resultOverlay, resultGroup, resultCardRect);
        }

        #endregion
    }
}
