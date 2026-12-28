using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 關卡下方土地／建築／主倉庫檢查面板：
    /// 負責面板滑入滑出 DOTween、空地建造清單、施工進度、士氣資訊、升級拆除列，
    /// 並將生產與主倉庫細節分別委派給 LevelProductionInspector 與 LevelWarehouseInspector
    /// </summary>
    public class LevelInspectorView
    {
        private struct BuildOptionBinding
        {
            public BuildingDef def;
            public bool terrainOk;
            public Button button;
            public Image image;
            public TextMeshProUGUI label;
        }

        private readonly LevelGameController controller;
        private readonly LevelGameDatabase db;
        private readonly LevelUISkin skin;
        private readonly Action<string> showToast;
        private readonly Action<string, Action> showConfirm;

        private readonly GameObject panelObj;
        private readonly RectTransform panelRect;
        private readonly CanvasGroup panelGroup;
        private readonly TextMeshProUGUI titleText;
        private readonly RectTransform bodyRect;

        private readonly LevelProductionInspector productionSection;
        private readonly LevelWarehouseInspector warehouseSection;
        private readonly List<BuildOptionBinding> buildOptions = new List<BuildOptionBinding>();

        private int inspectedLandIndex = -1;
        private bool showingWarehouse;
        private bool visible;

        private BuildingUnit upgradeBuilding;
        private Button upgradeBtn;
        private Image upgradeBtnImage;
        private TextMeshProUGUI upgradeBtnLabel;

        private BuildingUnit progressBuilding;
        private TextMeshProUGUI progressText;
        private bool progressIsUpgrade;
        private int lastProgressTenth = -1;

        public bool IsVisible => visible;
        public RectTransform PanelRect => panelRect;
        public bool IsActiveInHierarchy => panelObj != null && panelObj.activeInHierarchy;

        public LevelInspectorView(
            RectTransform parent,
            LevelGameController ctrl,
            LevelGameDatabase database,
            LevelUISkin uiSkin,
            Action<string> toastCallback,
            Action<string, Action> confirmCallback)
        {
            controller = ctrl;
            db = database;
            skin = uiSkin;
            showToast = toastCallback;
            showConfirm = confirmCallback;

            productionSection = new LevelProductionInspector(db, skin, showToast);
            warehouseSection = new LevelWarehouseInspector(db, skin, showToast);

            var insp = LevelUIHelper.CreatePanel("InspectorPanel", parent, skin);
            panelObj = insp.gameObject;
            panelRect = insp.rectTransform;
            panelGroup = insp.gameObject.AddComponent<CanvasGroup>();
            panelRect.anchorMin = new Vector2(0f, 0f);
            panelRect.anchorMax = new Vector2(1f, 0f);
            panelRect.pivot = new Vector2(0.5f, 0f);
            panelRect.anchoredPosition = new Vector2(0f, 10f);
            panelRect.sizeDelta = new Vector2(-20f, 380f);

            var vlg = insp.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(18, 18, 16, 14);
            vlg.spacing = 8f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandHeight = false;

            var header = LevelUIHelper.CreateRect("Header", panelRect);
            var headerLe = header.gameObject.AddComponent<LayoutElement>();
            headerLe.preferredHeight = 42f;
            headerLe.flexibleHeight = 0f;
            var ihlg = header.gameObject.AddComponent<HorizontalLayoutGroup>();
            ihlg.childAlignment = TextAnchor.MiddleLeft;
            ihlg.childControlWidth = true;
            ihlg.childControlHeight = true;
            ihlg.childForceExpandWidth = false;
            ihlg.childForceExpandHeight = false;

            titleText = LevelUIHelper.CreateText("Title", header, skin, "", 22f, TextAlignmentOptions.MidlineLeft);
            titleText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            LevelUIHelper.CreateButton("CloseBtn", header, skin, "關閉", () => Close(),
                skin.buttonNeutral, null, skin.textDark, 18f, 84f, 36f);

            var (scroll, content) = LevelUIHelper.CreateScrollView("InspectorScroll", panelRect, true);
            scroll.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;
            bodyRect = content;

            panelObj.SetActive(false);
        }

        public void OpenLand(int landIndex)
        {
            showingWarehouse = false;
            inspectedLandIndex = landIndex;
            ShowPanelVisual();
            Rebuild();
        }

        public void OpenWarehouse()
        {
            var session = controller != null ? controller.Session : null;
            if (session == null) return;
            var house = session.MainWarehouse;
            if (house != null)
            {
                if (controller.PlanetView != null) controller.PlanetView.SelectLand(house.Land.Index);
                inspectedLandIndex = house.Land.Index;
            }
            else
            {
                inspectedLandIndex = -1;
            }
            showingWarehouse = true;
            ShowPanelVisual();
            Rebuild();
        }

        public void Close(bool immediate = false)
        {
            inspectedLandIndex = -1;
            showingWarehouse = false;
            visible = false;
            ClearBindings();

            if (controller != null && controller.PlanetView != null)
                controller.PlanetView.SelectLand(-1);

            LevelModalTween.HideBottomSheet(panelObj, panelRect, panelGroup, () => !visible, immediate);
        }

        public void OnLandChanged(LandSlot slot)
        {
            if (!visible || panelObj == null || !panelObj.activeSelf || slot == null) return;
            var session = controller != null ? controller.Session : null;
            bool matches = showingWarehouse
                ? (session != null && session.MainWarehouse != null && session.MainWarehouse.Land.Index == slot.Index)
                : (inspectedLandIndex == slot.Index);
            if (matches) Rebuild();
        }

        public void OnWorkersChanged()
        {
            if (!visible || controller == null || controller.Session == null) return;
            productionSection.RefreshWorkers(controller.Session);
            warehouseSection.RefreshWorkers(controller.Session);
        }

        public void OnBuildingStateChanged(BuildingUnit building)
        {
            if (!visible) return;
            if (productionSection.BoundBuilding != null && productionSection.BoundBuilding == building)
                productionSection.RefreshEmergency();
        }

        public void OnMainStorageChanged()
        {
            if (!visible || controller == null || controller.Session == null) return;
            RefreshBuildOptions(controller.Session);
            RefreshUpgradeButton(controller.Session);
            warehouseSection.RefreshMainStock(controller.Session);
        }

        public void OnFoodPolicyChanged()
        {
            if (!visible || controller == null || controller.Session == null) return;
            warehouseSection.RefreshFoodPolicy(controller.Session);
        }

        /// <summary>僅更新建造／升級中的純文字剩餘秒數。</summary>
        public void TickProgressText()
        {
            if (!visible || progressBuilding == null || progressText == null || !progressBuilding.UnderConstruction) return;
            float remain = Mathf.Max(0f, progressBuilding.BuildDuration - progressBuilding.BuildElapsed);
            int tenth = Mathf.RoundToInt(remain * 10f);
            if (tenth == lastProgressTenth) return;
            lastProgressTenth = tenth;

            int pct = Mathf.RoundToInt(progressBuilding.BuildProgress01 * 100f);
            progressText.text = progressIsUpgrade
                ? ("正在升級至 Lv" + progressBuilding.TargetLevel + "… " + pct + "%（剩餘 " + remain.ToString("0.0") + "s）")
                : ("自動施工中… 進度 " + pct + "%（剩餘 " + remain.ToString("0.0") + " 秒）");
        }

        public void Dispose()
        {
            ClearBindings();
            LevelModalTween.Kill(panelGroup, panelRect);
        }

        private void ShowPanelVisual()
        {
            bool wasVisible = visible && panelObj != null && panelObj.activeSelf;
            visible = true;
            LevelModalTween.ShowBottomSheet(panelObj, panelRect, panelGroup, wasVisible);
        }

        private void ClearBindings()
        {
            productionSection.Clear();
            warehouseSection.Clear();
            buildOptions.Clear();

            upgradeBuilding = null;
            upgradeBtn = null;
            upgradeBtnImage = null;
            upgradeBtnLabel = null;

            progressBuilding = null;
            progressText = null;
            progressIsUpgrade = false;
            lastProgressTenth = -1;
        }

        private void Rebuild()
        {
            var session = controller != null ? controller.Session : null;
            if (session == null) return;
            ClearBindings();
            LevelUIHelper.ClearChildren(bodyRect);

            if (showingWarehouse)
            {
                if (session.MainWarehouse != null) AddBuildingActionRow(session, session.MainWarehouse);
                warehouseSection.Build(session, session.MainWarehouse, bodyRect, titleText);
                return;
            }

            if (inspectedLandIndex < 0 || inspectedLandIndex >= session.Lands.Count) return;
            var land = session.Lands[inspectedLandIndex];

            if (land.IsEmpty)
            {
                BuildEmptyLand(session, land);
                return;
            }

            var b = land.Building;
            if (b.UnderConstruction && !b.IsOperational)
            {
                BuildConstruction(session, b);
                return;
            }

            if (b.IsStorage)
            {
                AddBuildingActionRow(session, b);
                warehouseSection.Build(session, b, bodyRect, titleText);
            }
            else if (b.IsProduction)
            {
                AddBuildingActionRow(session, b);
                productionSection.Build(session, b, bodyRect, titleText);
            }
            else
            {
                titleText.text = b.Def.displayName + " Lv" + b.Level + "（提供星球士氣 +" + b.MoraleProvided.ToString("0.#") + "）";
                AddBuildingActionRow(session, b);
                LevelUIHelper.CreateText("Desc", bodyRect, skin,
                    "此建築存在期間持續提升全星球士氣，加快所有工人的採集、合成與搬運速度。", 19f, TextAlignmentOptions.MidlineLeft);
            }
        }

        private void BuildEmptyLand(LevelSession session, LandSlot land)
        {
            titleText.text = "土地 #" + (land.Index + 1) + "（" + PlanetView.TerrainLabel(land.Terrain) + "）— 選擇建造建築";
            var options = session.GetBuildOptions(land);

            foreach (var opt in options)
            {
                var def = opt.def;
                var lv1 = def.GetLevel(1);
                var row = LevelUIHelper.CreateBox("Build_" + def.kind, bodyRect, new Color(1f, 0.99f, 0.95f, 1f), skin.slot, 4f);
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
                    if (!string.IsNullOrEmpty(res.message) && showToast != null) showToast(res.message);
                }, opt.CanBuild ? skin.buttonPrimary : skin.buttonNeutral, null,
                    opt.CanBuild ? Color.white : new Color(0.45f, 0.45f, 0.45f), 18f, 110f, 44f);
                btn.interactable = opt.CanBuild;

                buildOptions.Add(new BuildOptionBinding
                {
                    def = def,
                    terrainOk = opt.terrainOk,
                    button = btn,
                    image = btn.GetComponent<Image>(),
                    label = btn.GetComponentInChildren<TextMeshProUGUI>(),
                });
            }
        }

        private void RefreshBuildOptions(LevelSession session)
        {
            for (int i = 0; i < buildOptions.Count; i++)
            {
                var binding = buildOptions[i];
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

        private void BuildConstruction(LevelSession session, BuildingUnit b)
        {
            titleText.text = b.Def.displayName + " — 建造中";
            float remain = Mathf.Max(0f, b.BuildDuration - b.BuildElapsed);

            var row = LevelUIHelper.CreateRect("Row", bodyRect);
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

            progressBuilding = b;
            progressText = txt;
            progressIsUpgrade = false;
            lastProgressTenth = Mathf.RoundToInt(remain * 10f);

            LevelUIHelper.CreateButton("CancelBtn", row, skin, "取消建造", () =>
            {
                var res = session.CancelConstruction(b.Land.Index);
                if (!string.IsNullOrEmpty(res.message) && showToast != null) showToast(res.message);
            }, skin.buttonDanger, null, Color.white, 18f, 130f, 44f);
        }

        private void AddBuildingActionRow(LevelSession session, BuildingUnit b)
        {
            var row = LevelUIHelper.CreateRect("ActionRow", bodyRect);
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

                progressBuilding = b;
                progressText = info;
                progressIsUpgrade = true;
                lastProgressTenth = Mathf.RoundToInt(remain * 10f);

                LevelUIHelper.CreateButton("CancelUpBtn", row, skin, "取消升級", () =>
                {
                    var res = session.CancelConstruction(b.Land.Index);
                    if (!string.IsNullOrEmpty(res.message) && showToast != null) showToast(res.message);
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

                upgradeBuilding = b;
                upgradeBtn = LevelUIHelper.CreateButton("UpgradeBtn", row, skin, "升級", () =>
                {
                    var res = session.Upgrade(b.Land.Index);
                    if (!string.IsNullOrEmpty(res.message) && showToast != null) showToast(res.message);
                }, skin.buttonNeutral, null, skin.textDark, 18f, 110f, 40f);
                upgradeBtnImage = upgradeBtn.GetComponent<Image>();
                upgradeBtnLabel = upgradeBtn.GetComponentInChildren<TextMeshProUGUI>();
                RefreshUpgradeButton(session);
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
                    if (showConfirm != null)
                    {
                        showConfirm(warn, () =>
                        {
                            var res = session.Demolish(b.Land.Index);
                            if (!string.IsNullOrEmpty(res.message) && showToast != null) showToast(res.message);
                            Close();
                        });
                    }
                }, skin.buttonDanger, null, Color.white, 17f, 82f, 40f);
            }
        }

        private void RefreshUpgradeButton(LevelSession session)
        {
            if (upgradeBtn == null || upgradeBuilding == null || !upgradeBuilding.CanUpgrade) return;
            var nextLv = upgradeBuilding.Def.GetLevel(upgradeBuilding.Level + 1);
            bool affordable = session.MainStorage.HasAll(nextLv.cost);
            upgradeBtn.interactable = affordable;
            if (upgradeBtnImage != null && skin != null)
                upgradeBtnImage.sprite = affordable ? skin.buttonPrimary : skin.buttonNeutral;
            if (upgradeBtnLabel != null)
            {
                upgradeBtnLabel.text = affordable ? "升級" : "材料不足";
                upgradeBtnLabel.color = affordable ? Color.white : new Color(0.45f, 0.45f, 0.45f);
            }
        }
    }
}
