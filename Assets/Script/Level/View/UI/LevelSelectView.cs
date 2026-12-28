using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 關卡選擇畫面視圖：負責顯示星球關卡清單、解鎖狀態、最佳通關時間與重置進度按鈕
    /// </summary>
    public class LevelSelectView
    {
        private readonly LevelGameDatabase db;
        private readonly LevelUISkin skin;
        private readonly Action<LevelConfig> onSelectLevel;
        private readonly Action onRequestReset;

        private readonly GameObject screenObj;
        private readonly RectTransform listContent;

        public LevelSelectView(
            RectTransform parent,
            LevelGameDatabase database,
            LevelUISkin uiSkin,
            Action<LevelConfig> onSelectLevelCallback,
            Action onRequestResetCallback)
        {
            db = database;
            skin = uiSkin;
            onSelectLevel = onSelectLevelCallback;
            onRequestReset = onRequestResetCallback;

            var bg = LevelUIHelper.CreateBox("LevelSelectScreen", parent, new Color(0.14f, 0.25f, 0.28f, 0.96f));
            LevelUIHelper.Stretch(bg.rectTransform);
            screenObj = bg.gameObject;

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
                if (onRequestReset != null) onRequestReset();
            }, skin != null ? skin.buttonNeutral : null, null, skin != null ? skin.textDark : Color.black, 18f, 128f, 44f);

            // 副標說明
            var sub = LevelUIHelper.CreateText("Sub", panel.rectTransform, skin,
                "選擇星球開始挑戰：建造建築 → 指派工人採集與搬運 → 升級解鎖合成 → 達成目標通關", 18f, TextAlignmentOptions.MidlineLeft);
            var subLe = sub.gameObject.AddComponent<LayoutElement>();
            subLe.preferredHeight = 46f;
            subLe.flexibleHeight = 0f;

            // 關卡捲動清單
            var (scroll, content) = LevelUIHelper.CreateScrollView("LevelList", panel.rectTransform, true);
            scroll.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;
            listContent = content;
        }

        /// <summary>顯示或隱藏關卡選擇畫面。</summary>
        public void SetVisible(bool visible)
        {
            if (screenObj != null) screenObj.SetActive(visible);
            if (visible) Refresh();
        }

        /// <summary>依最新通關紀錄重建關卡卡片清單。</summary>
        public void Refresh()
        {
            LevelUIHelper.ClearChildren(listContent);
            if (db == null || db.levels == null) return;

            for (int i = 0; i < db.levels.levels.Count; i++)
            {
                var cfg = db.levels.levels[i];
                if (cfg == null) continue;
                bool unlocked = LevelProgressStore.IsUnlocked(db.levels, i);
                bool cleared = LevelProgressStore.IsCleared(cfg.levelId);
                float best = LevelProgressStore.BestTime(cfg.levelId);

                var card = LevelUIHelper.CreateBox("Card_" + cfg.levelId, listContent,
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
                LevelUIHelper.CreateText("Obj", info, skin,
                    "目標：" + objSummary + (cfg.timeLimitSeconds > 0 ? "（限時 " + LevelUIHelper.FormatTime(cfg.timeLimitSeconds) + "）" : ""),
                    16f, TextAlignmentOptions.MidlineLeft);

                var btn = LevelUIHelper.CreateButton("EnterBtn", card.rectTransform, skin, unlocked ? "進入關卡" : "未解鎖",
                    () =>
                    {
                        if (onSelectLevel != null) onSelectLevel(cfg);
                    },
                    unlocked ? skin.buttonPrimary : skin.buttonNeutral,
                    null,
                    unlocked ? skin.textLight : new Color(0.4f, 0.4f, 0.4f),
                    20f, 132f, 58f);
                btn.interactable = unlocked;
            }
        }
    }
}
