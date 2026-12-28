using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 生產建築檢視區段：負責配方列表、工人指派加減、緊急供料切換與本地倉庫即時顯示
    /// </summary>
    public class LevelProductionInspector
    {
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

        private readonly LevelGameDatabase db;
        private readonly LevelUISkin skin;
        private readonly Action<string> showToast;
        private readonly List<RecipeRowBinding> rows = new List<RecipeRowBinding>();

        private BuildingUnit boundBuilding;
        private LevelStorage boundLocalStorage;
        private TextMeshProUGUI titleText;
        private TextMeshProUGUI localStockText;

        public BuildingUnit BoundBuilding => boundBuilding;

        public LevelProductionInspector(LevelGameDatabase database, LevelUISkin uiSkin, Action<string> toastCallback)
        {
            db = database;
            skin = uiSkin;
            showToast = toastCallback;
        }

        /// <summary>建立生產配方與本地庫存 UI 並訂閱本地倉庫變動。</summary>
        public void Build(LevelSession session, BuildingUnit b, RectTransform parent, TextMeshProUGUI headerTitle)
        {
            Clear();
            boundBuilding = b;
            titleText = headerTitle;

            for (int r = 0; r < b.Recipes.Count; r++)
            {
                int recipeIdx = r;
                var recipe = b.Recipes[r];

                var row = LevelUIHelper.CreateBox("Recipe_" + r, parent, new Color(1f, 0.99f, 0.95f, 1f), skin.slot, 4f);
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
                        if (!string.IsNullOrEmpty(res.message) && showToast != null) showToast(res.message);
                    }, skin.buttonNeutral, null, skin.textDark, 16f, 96f, 38f);
                    emgImg = emgBtn.GetComponent<Image>();
                    emgLabel = emgBtn.GetComponentInChildren<TextMeshProUGUI>();
                }

                var minusBtn = LevelUIHelper.CreateButton("Minus", row.rectTransform, skin, "-", () =>
                {
                    var res = session.UnassignProducer(b.Land.Index, recipeIdx);
                    if (!res.ok && showToast != null) showToast(res.message);
                }, skin.buttonNeutral, null, skin.textDark, 22f, 44f, 38f);

                var countTxt = LevelUIHelper.CreateText("Cnt", row.rectTransform, skin, "0/" + b.WorkerSlots, 19f, TextAlignmentOptions.Center, skin.textDark, false);
                countTxt.gameObject.AddComponent<LayoutElement>().preferredWidth = 56f;

                var plusBtn = LevelUIHelper.CreateButton("Plus", row.rectTransform, skin, "+", () =>
                {
                    var res = session.AssignProducer(b.Land.Index, recipeIdx);
                    if (!res.ok && showToast != null) showToast(res.message);
                }, skin.buttonNeutral, null, skin.textDark, 22f, 44f, 38f);

                rows.Add(new RecipeRowBinding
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

            if (b.Storage != null)
            {
                localStockText = LevelUIHelper.CreateText("LocalStock", parent, skin, "", 17f, TextAlignmentOptions.MidlineLeft);
                boundLocalStorage = b.Storage;
                boundLocalStorage.OnChanged += RefreshLocalStock;
            }

            RefreshWorkers(session);
            RefreshEmergency();
            RefreshLocalStock();
        }

        /// <summary>原地更新生產建築標題與各配方工人增減按鈕。</summary>
        public void RefreshWorkers(LevelSession session)
        {
            if (boundBuilding == null || session == null) return;
            int assigned = session.AssignedCount(boundBuilding);
            int idle = session.WorkerCount(WorkerRole.Idle);
            if (titleText != null)
            {
                titleText.text = boundBuilding.Def.displayName + " Lv" + boundBuilding.Level
                    + "（人力 " + assigned + "/" + boundBuilding.WorkerSlots + "，閒置工人 " + idle + "）";
            }

            bool canAdd = assigned < boundBuilding.WorkerSlots && idle > 0;
            for (int i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                int onRecipe = session.AssignedCount(boundBuilding, row.recipeIndex);
                row.minusBtn.interactable = onRecipe > 0;
                row.countText.text = onRecipe + "/" + boundBuilding.WorkerSlots;
                row.plusBtn.interactable = canAdd;
                if (row.plusImg != null && skin != null)
                    row.plusImg.sprite = canAdd ? skin.buttonPrimary : skin.buttonNeutral;
                if (row.plusLabel != null)
                    row.plusLabel.color = canAdd ? Color.white : new Color(0.45f, 0.45f, 0.45f);
            }
        }

        /// <summary>原地更新各配方的緊急供料按鈕樣式。</summary>
        public void RefreshEmergency()
        {
            if (boundBuilding == null) return;
            for (int i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                if (row.emergencyImg == null) continue;
                bool emergency = boundBuilding.EmergencyStamp.ContainsKey(row.recipeIndex);
                if (skin != null)
                    row.emergencyImg.sprite = emergency ? skin.buttonDanger : skin.buttonNeutral;
                if (row.emergencyLabel != null)
                {
                    row.emergencyLabel.text = emergency ? "緊急中" : "緊急供料";
                    row.emergencyLabel.color = emergency ? Color.white : (skin != null ? skin.textDark : Color.black);
                }
            }
        }

        /// <summary>原地更新建築本地倉庫庫存摘要。</summary>
        public void RefreshLocalStock()
        {
            if (localStockText == null || boundBuilding == null || boundBuilding.Storage == null) return;
            var items = boundBuilding.Storage.NonEmptyItems();
            string stockStr = items.Count == 0
                ? "（空）"
                : string.Join("、", items.Select(p => db.ingredients.DisplayName(p.Key) + "×" + p.Value));
            localStockText.text = "建築本地倉庫：" + stockStr + "（搬運工會自動運回主倉庫或就近供料）";
        }

        /// <summary>清除元件快取並解除本地倉庫訂閱。</summary>
        public void Clear()
        {
            if (boundLocalStorage != null)
            {
                boundLocalStorage.OnChanged -= RefreshLocalStock;
                boundLocalStorage = null;
            }
            rows.Clear();
            boundBuilding = null;
            titleText = null;
            localStockText = null;
        }
    }
}
