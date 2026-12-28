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
    /// 主倉庫檢視區段：負責搬運工指派、共用庫存清單、自動供餐模式、雙端體力拉條與供應食物開關
    /// </summary>
    public class LevelWarehouseInspector
    {
        private struct FoodToggleBinding
        {
            public IngredientKind kind;
            public string displayName;
            public Image image;
            public TextMeshProUGUI label;
        }

        private readonly LevelGameDatabase db;
        private readonly LevelUISkin skin;
        private readonly Action<string> showToast;
        private readonly List<FoodToggleBinding> foodToggles = new List<FoodToggleBinding>();

        private bool active;
        private BuildingUnit boundBuilding;
        private TextMeshProUGUI titleText;
        private TextMeshProUGUI haulerLabelText;
        private Button haulerMinusBtn;
        private TextMeshProUGUI haulerCountText;
        private Button haulerPlusBtn;
        private Image haulerPlusImg;
        private TextMeshProUGUI haulerPlusLabel;
        private TextMeshProUGUI mainStockText;
        private TextMeshProUGUI foodModeLabel;
        private TextMeshProUGUI staminaThresholdText;
        private DualRangeBar staminaRangeBar;

        public LevelWarehouseInspector(LevelGameDatabase database, LevelUISkin uiSkin, Action<string> toastCallback)
        {
            db = database;
            skin = uiSkin;
            showToast = toastCallback;
        }

        /// <summary>建立主倉庫搬運工、庫存與自動供餐 UI。</summary>
        public void Build(LevelSession session, BuildingUnit b, RectTransform parent, TextMeshProUGUI headerTitle)
        {
            Clear();
            active = true;
            boundBuilding = b;
            titleText = headerTitle;

            // 搬運工指派列
            var haulRow = LevelUIHelper.CreateBox("HaulerRow", parent, new Color(1f, 0.99f, 0.95f, 1f), skin.slot, 4f);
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
                if (!res.ok && showToast != null) showToast(res.message);
            }, skin.buttonNeutral, null, skin.textDark, 22f, 44f, 36f);
            haulerPlusImg = haulerPlusBtn.GetComponent<Image>();
            haulerPlusLabel = haulerPlusBtn.GetComponentInChildren<TextMeshProUGUI>();

            // 共用庫存清單
            mainStockText = LevelUIHelper.CreateText("MainStock", parent, skin, "", 18f, TextAlignmentOptions.MidlineLeft);

            // 自動供餐設定列（選餐模式與雙門檻說明）
            var foodRow = LevelUIHelper.CreateRect("FoodRow", parent);
            var foodRowLe = foodRow.gameObject.AddComponent<LayoutElement>();
            foodRowLe.preferredHeight = 40f;
            foodRowLe.flexibleHeight = 0f;
            var fhlg = foodRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            fhlg.spacing = 10f;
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

            staminaThresholdText = LevelUIHelper.CreateText("StaminaThreshold", foodRow, skin, "", 17f, TextAlignmentOptions.MidlineLeft, skin.textDark, false);
            staminaThresholdText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            // 雙端體力滿足度拉條（左端：開始進食門檻，右端：吃飽目標）
            staminaRangeBar = DualRangeBar.Create("StaminaRangeBar", parent, skin, 0f, session.Balance.maxStamina, 1f, 38f);
            staminaRangeBar.OnRangeChanged += (minVal, maxVal) =>
            {
                session.Food.SetStaminaThresholds(minVal, maxVal, session.Balance.maxStamina);
            };

            // 食物供應開關列
            var foodItemsRow = LevelUIHelper.CreateRect("FoodItemsRow", parent);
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

                foodToggles.Add(new FoodToggleBinding
                {
                    kind = kind,
                    displayName = def.displayName,
                    image = fBtn.GetComponent<Image>(),
                    label = fBtn.GetComponentInChildren<TextMeshProUGUI>(),
                });
            }

            RefreshWorkers(session);
            RefreshMainStock(session);
            RefreshFoodPolicy(session);
        }

        /// <summary>原地更新搬運工統計與增減按鈕。</summary>
        public void RefreshWorkers(LevelSession session)
        {
            if (!active || session == null) return;
            string title = boundBuilding != null ? (boundBuilding.Def.displayName + " Lv" + boundBuilding.Level) : "主倉庫";
            int haulers = session.WorkerCount(WorkerRole.Hauler);
            int idle = session.WorkerCount(WorkerRole.Idle);

            if (titleText != null)
                titleText.text = title + " — 共用庫存、搬運工（" + haulers + "）與供餐設定";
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

        /// <summary>原地更新共用主倉庫庫存文字。</summary>
        public void RefreshMainStock(LevelSession session)
        {
            if (!active || mainStockText == null || session == null) return;
            var items = session.MainStorage.NonEmptyItems();
            string stockStr = items.Count == 0
                ? "（目前無物資）"
                : string.Join(" ｜ ", items.Select(p => db.ingredients.DisplayName(p.Key) + " ×" + p.Value));
            mainStockText.text = "共用主倉庫：" + stockStr;
        }

        /// <summary>原地更新自動供餐模式、雙端拉條數值與食物供應開關。</summary>
        public void RefreshFoodPolicy(LevelSession session)
        {
            if (!active || session == null) return;
            if (foodModeLabel != null)
            {
                foodModeLabel.text = session.Food.Mode == FoodSelectMode.ClosestFit
                    ? "選餐：預設(差額最小)"
                    : "選餐：吃飽優先";
            }
            if (staminaThresholdText != null)
            {
                staminaThresholdText.text = "進食門檻：" + Mathf.RoundToInt(session.Food.MinStamina)
                    + " ～ 吃飽目標：" + Mathf.RoundToInt(session.Food.EatUntil);
            }
            if (staminaRangeBar != null)
            {
                staminaRangeBar.SetValuesWithoutNotify(session.Food.MinStamina, session.Food.EatUntil);
            }

            for (int i = 0; i < foodToggles.Count; i++)
            {
                var binding = foodToggles[i];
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

        /// <summary>清除元件快取。</summary>
        public void Clear()
        {
            active = false;
            boundBuilding = null;
            titleText = null;
            haulerLabelText = null;
            haulerMinusBtn = null;
            haulerCountText = null;
            haulerPlusBtn = null;
            haulerPlusImg = null;
            haulerPlusLabel = null;
            mainStockText = null;
            foodModeLabel = null;
            staminaThresholdText = null;
            staminaRangeBar = null;
            foodToggles.Clear();
        }
    }
}
