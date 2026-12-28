using System;
using System.Collections.Generic;
using DG.Tweening;
using PlantPlanet.Game;
using UnityEngine;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 關卡星球的 2D 世界視圖：
    /// 負責土地、建築、施工進度與工人的表現層同步，
    /// 並將攝影機縮放慣性、建築彈出動畫與漂浮文字分別委派給專屬模組
    /// </summary>
    public class PlanetView : MonoBehaviour
    {
        private const float PlanetRadius = 2.05f;
        private const float BuildingOffset = 2.00f;
        private const float WorkerRadius = 2.22f;

        private LevelSession session;
        private LevelGameDatabase db;
        private Camera cam;

        private Transform planetRoot;
        private readonly List<LandVisual> landVisuals = new List<LandVisual>();
        private readonly Dictionary<int, WorkerVisual> workerVisuals = new Dictionary<int, WorkerVisual>();
        private readonly PlanetCameraController cameraController = new PlanetCameraController();
        private readonly PlanetFloatingTextLayer floatingTexts = new PlanetFloatingTextLayer();

        private int selectedLandIndex = -1;

        /// <summary>通知介面使用者選取的土地索引。</summary>
        public event Action<int> OnLandSelected;
        /// <summary>通知介面使用者點擊了星球以外的空白區域。</summary>
        public event Action OnEmptySpaceClicked;

        /// <summary>目前選取的土地索引，負值代表未選取。</summary>
        public int SelectedLandIndex => selectedLandIndex;
        /// <summary>星球攝影機與拖曳慣性控制器。</summary>
        public PlanetCameraController CameraController => cameraController;

        private class LandVisual
        {
            public LandSlot slot;
            public SpriteRenderer terrainSr;
            public SpriteRenderer buildingSr;
            public SpriteRenderer highlightFlashSr;
            public Sequence buildSeq;
            public bool hadBuilding;
            public int lastLevel;
            public bool wasUnderConstruction;
            public GameObject progressRoot;
            public Transform progressFill;
            public GameObject highlightObj;
        }

        private class WorkerVisual
        {
            public WorkerUnit unit;
            public Transform root;
            public SpriteRenderer bodySr;
            public SpriteRenderer carrySr;
        }

        /// <summary>連接模擬資料與攝影機，建立星球顯示並訂閱事件。</summary>
        public void Bind(LevelSession newSession, LevelGameDatabase database, Camera mainCamera, LevelHUD levelHud = null)
        {
            Clear();
            session = newSession;
            db = database;
            cam = mainCamera;

            if (cam != null && db != null && db.skin != null)
                cam.backgroundColor = db.skin.backgroundColor;

            selectedLandIndex = -1;

            var rootGo = new GameObject("PlanetRoot");
            rootGo.transform.SetParent(transform, false);
            rootGo.transform.localPosition = Vector3.zero;
            planetRoot = rootGo.transform;

            if (session == null) return;

            BuildPlanetVisuals();
            cameraController.Bind(cam, planetRoot, levelHud, session.Lands.Count, TryPickLand);

            session.OnLandChanged += HandleLandChanged;
            session.OnWorkerAdded += HandleWorkerAdded;
            session.OnProduced += HandleProduced;
        }

        /// <summary>解除模擬事件訂閱並清除星球顯示物件。</summary>
        public void Clear()
        {
            if (session != null)
            {
                session.OnLandChanged -= HandleLandChanged;
                session.OnWorkerAdded -= HandleWorkerAdded;
                session.OnProduced -= HandleProduced;
                session = null;
            }
            if (planetRoot != null)
            {
                for (int i = 0; i < landVisuals.Count; i++)
                {
                    var lv = landVisuals[i];
                    PlanetBuildingAnimator.Kill(lv.buildingSr, lv.highlightFlashSr, lv.buildSeq);
                }
                Destroy(planetRoot.gameObject);
                planetRoot = null;
            }
            landVisuals.Clear();
            workerVisuals.Clear();
            floatingTexts.Clear();
            cameraController.Reset();
            selectedLandIndex = -1;
        }

        /// <summary>設定選取土地並更新高亮顯示。</summary>
        public void SelectLand(int index)
        {
            selectedLandIndex = index;
            for (int i = 0; i < landVisuals.Count; i++)
            {
                bool sel = i == selectedLandIndex;
                landVisuals[i].highlightObj.SetActive(sel);
                landVisuals[i].terrainSr.color = sel ? new Color(1f, 1f, 0.82f, 1f) : Color.white;
            }
        }

        private void BuildPlanetVisuals()
        {
            int radian = Mathf.RoundToInt(360f / session.Lands.Count);

            if (db.skin != null && db.skin.planetOutline != null)
            {
                var ringGo = new GameObject("PlanetOutline");
                ringGo.transform.SetParent(planetRoot, false);
                ringGo.transform.localPosition = new Vector3(0f, 0f, -0.02f);
                var outlineSr = ringGo.AddComponent<SpriteRenderer>();
                outlineSr.sprite = db.skin.planetOutline;
                outlineSr.sortingOrder = 2;
                float size = db.skin.planetOutline.bounds.size.x;
                if (size > 0.01f)
                {
                    float scale = (PlanetRadius * 2.02f) / size;
                    ringGo.transform.localScale = new Vector3(scale, scale, 1f);
                }
            }

            for (int i = 0; i < session.Lands.Count; i++)
            {
                var lv = CreateLandVisual(session.Lands[i], radian);
                landVisuals.Add(lv);
                RefreshLandVisual(lv, false);
            }

            foreach (var w in session.Workers)
                CreateWorkerVisual(w);
        }

        private LandVisual CreateLandVisual(LandSlot slot, int radian)
        {
            var go = new GameObject("Land_" + slot.Index);
            go.transform.SetParent(planetRoot, false);
            go.transform.localEulerAngles = new Vector3(0f, 0f, slot.Angle);

            var terrainGo = new GameObject("Terrain");
            terrainGo.transform.SetParent(go.transform, false);
            var terrainSr = terrainGo.AddComponent<SpriteRenderer>();
            terrainSr.sprite = db.skin != null ? db.skin.GetTerrainSprite(slot.Terrain, radian) : null;
            terrainSr.sortingOrder = 1;

            var hlGo = new GameObject("Highlight");
            hlGo.transform.SetParent(go.transform, false);
            hlGo.transform.localPosition = new Vector3(0f, PlanetRadius * 0.84f, -0.05f);
            var hlSr = hlGo.AddComponent<SpriteRenderer>();
            hlSr.sprite = db.skin != null ? db.skin.workerSprite : null;
            hlSr.color = new Color(1f, 0.92f, 0.25f, 0.95f);
            hlSr.sortingOrder = 6;
            FitSpriteScale(hlGo.transform, hlSr.sprite, 0.28f);
            hlGo.SetActive(false);

            var bGo = new GameObject("Building");
            bGo.transform.SetParent(go.transform, false);
            bGo.transform.localPosition = new Vector3(0f, BuildingOffset, -0.1f);
            var bSr = bGo.AddComponent<SpriteRenderer>();
            bSr.sortingOrder = 4;
            var flashSr = PlanetBuildingAnimator.CreateFlashOverlay(bGo.transform, 5);

            var (progRoot, fillPivot) = CreateProgressBar(go.transform);

            return new LandVisual
            {
                slot = slot,
                terrainSr = terrainSr,
                buildingSr = bSr,
                highlightFlashSr = flashSr,
                progressRoot = progRoot,
                progressFill = fillPivot,
                highlightObj = hlGo,
            };
        }

        private static (GameObject root, Transform fillPivot) CreateProgressBar(Transform landRoot)
        {
            var progRoot = new GameObject("BuildProgress");
            progRoot.transform.SetParent(landRoot, false);
            progRoot.transform.localPosition = new Vector3(0f, BuildingOffset + 0.95f, -0.2f);

            var bgGo = new GameObject("Bg");
            bgGo.transform.SetParent(progRoot.transform, false);
            var bgSr = bgGo.AddComponent<SpriteRenderer>();
            bgSr.sprite = CreateSolidSprite();
            bgSr.color = new Color(0.15f, 0.15f, 0.15f, 0.85f);
            bgSr.sortingOrder = 8;
            bgGo.transform.localScale = new Vector3(0.95f, 0.14f, 1f);

            var fillPivot = new GameObject("FillPivot");
            fillPivot.transform.SetParent(progRoot.transform, false);
            fillPivot.transform.localPosition = new Vector3(-0.45f, 0f, -0.01f);

            var fillGo = new GameObject("Fill");
            fillGo.transform.SetParent(fillPivot.transform, false);
            fillGo.transform.localPosition = new Vector3(0.45f, 0f, 0f);
            var fillSr = fillGo.AddComponent<SpriteRenderer>();
            fillSr.sprite = CreateSolidSprite();
            fillSr.color = new Color(0.35f, 0.85f, 0.35f, 1f);
            fillSr.sortingOrder = 9;
            fillGo.transform.localScale = new Vector3(0.9f, 0.10f, 1f);

            progRoot.SetActive(false);
            return (progRoot, fillPivot.transform);
        }

        private void RefreshLandVisual(LandVisual lv, bool animate = true)
        {
            var b = lv.slot.Building;
            if (b == null)
            {
                PlanetBuildingAnimator.Kill(lv.buildingSr, lv.highlightFlashSr, lv.buildSeq);
                lv.buildSeq = null;
                lv.buildingSr.sprite = null;
                lv.progressRoot.SetActive(false);
                lv.hadBuilding = false;
                lv.lastLevel = 0;
                lv.wasUnderConstruction = false;
                return;
            }

            bool newlyPlaced = !lv.hadBuilding;
            bool finishedBuildOrUpgrade = (lv.wasUnderConstruction && !b.UnderConstruction) || b.Level > lv.lastLevel;

            lv.buildingSr.sprite = b.Def.sprite != null ? b.Def.sprite : (db.skin != null ? db.skin.constructionSprite : null);
            lv.buildingSr.color = b.IsOperational ? Color.white : new Color(1f, 1f, 1f, 0.55f);

            lv.progressRoot.SetActive(b.UnderConstruction);
            if (b.UnderConstruction)
                lv.progressFill.localScale = new Vector3(Mathf.Clamp01(b.BuildProgress01), 1f, 1f);

            if (animate && (newlyPlaced || finishedBuildOrUpgrade))
            {
                bool withFlash = finishedBuildOrUpgrade || (newlyPlaced && !b.UnderConstruction);
                lv.buildSeq = PlanetBuildingAnimator.PlayBuildPop(lv.buildingSr, lv.highlightFlashSr, lv.buildSeq, withFlash);
            }
            else if (lv.buildSeq == null || !lv.buildSeq.IsActive())
            {
                lv.buildingSr.transform.localScale = Vector3.one * PlanetBuildingAnimator.BaseBuildingScale;
            }

            lv.hadBuilding = true;
            lv.lastLevel = b.Level;
            lv.wasUnderConstruction = b.UnderConstruction;
        }

        private void CreateWorkerVisual(WorkerUnit w)
        {
            if (workerVisuals.ContainsKey(w.Id)) return;

            var go = new GameObject("Worker_" + w.Id);
            go.transform.SetParent(planetRoot, false);

            var bodyGo = new GameObject("Body");
            bodyGo.transform.SetParent(go.transform, false);
            bodyGo.transform.localPosition = new Vector3(0f, WorkerRadius, -0.25f);
            var bodySr = bodyGo.AddComponent<SpriteRenderer>();
            bodySr.sprite = db.skin != null && db.skin.workerSprite != null ? db.skin.workerSprite : CreateSolidSprite();
            bodySr.sortingOrder = 10;
            FitSpriteScale(bodyGo.transform, bodySr.sprite, 0.38f);

            var carryGo = new GameObject("Carry");
            carryGo.transform.SetParent(go.transform, false);
            carryGo.transform.localPosition = new Vector3(0f, WorkerRadius + 0.34f, -0.27f);
            var carrySr = carryGo.AddComponent<SpriteRenderer>();
            carrySr.sortingOrder = 11;
            carryGo.transform.localScale = Vector3.one * 0.04f;

            var wv = new WorkerVisual { unit = w, root = go.transform, bodySr = bodySr, carrySr = carrySr };
            workerVisuals[w.Id] = wv;
            UpdateWorkerVisual(wv);
        }

        private void UpdateWorkerVisual(WorkerVisual wv)
        {
            var w = wv.unit;
            wv.root.localEulerAngles = new Vector3(0f, 0f, w.Angle);

            if (w.Activity == WorkerActivity.Eating || w.Activity == WorkerActivity.GoingToEat)
                wv.bodySr.color = new Color(1f, 0.55f, 0.72f, 1f);
            else if (w.Role == WorkerRole.Producer)
                wv.bodySr.color = w.Activity == WorkerActivity.WaitingInputs ? new Color(0.95f, 0.45f, 0.35f, 1f) : new Color(0.35f, 0.85f, 0.42f, 1f);
            else if (w.Role == WorkerRole.Hauler)
                wv.bodySr.color = new Color(1f, 0.78f, 0.22f, 1f);
            else
                wv.bodySr.color = new Color(0.95f, 0.95f, 0.95f, 1f);

            if (w.IsCarrying && db != null && db.ingredients != null)
            {
                wv.carrySr.sprite = db.ingredients.Icon(w.CarryItem);
                wv.carrySr.enabled = wv.carrySr.sprite != null;
                if (wv.carrySr.enabled) FitSpriteScale(wv.carrySr.transform, wv.carrySr.sprite, 0.30f);
            }
            else
            {
                wv.carrySr.enabled = false;
            }
        }

        private void HandleLandChanged(LandSlot slot)
        {
            if (slot.Index >= 0 && slot.Index < landVisuals.Count)
                RefreshLandVisual(landVisuals[slot.Index], true);
        }

        private void HandleWorkerAdded(WorkerUnit w)
        {
            CreateWorkerVisual(w);
        }

        private void HandleProduced(LandSlot slot, IngredientKind item, int amount)
        {
            string label = "+" + amount + " " + db.ingredients.DisplayName(item);
            floatingTexts.Spawn(planetRoot, db.skin, slot.Angle, BuildingOffset + 0.75f, cameraController.RotationZ, label);
        }

        private void Update()
        {
            if (session == null || planetRoot == null) return;

            cameraController.Tick();

            for (int i = 0; i < landVisuals.Count; i++)
            {
                var b = landVisuals[i].slot.Building;
                if (b != null && b.UnderConstruction)
                    landVisuals[i].progressFill.localScale = new Vector3(Mathf.Clamp01(b.BuildProgress01), 1f, 1f);
            }

            foreach (var pair in workerVisuals)
                UpdateWorkerVisual(pair.Value);

            floatingTexts.Tick(Time.deltaTime, cameraController.RotationZ);
        }

        private void TryPickLand(Vector3 screenPos)
        {
            Vector3 world = cam.ScreenToWorldPoint(screenPos);
            Vector2 local = planetRoot.InverseTransformPoint(world);
            float dist = local.magnitude;
            if (dist < 0.2f || dist > BuildingOffset + 1.2f)
            {
                if (OnEmptySpaceClicked != null) OnEmptySpaceClicked();
                return;
            }

            float angle = Mathf.Atan2(-local.x, local.y) * Mathf.Rad2Deg;
            if (angle < 0f) angle += 360f;

            int bestIndex = 0;
            float bestDiff = float.MaxValue;
            for (int i = 0; i < session.Lands.Count; i++)
            {
                float diff = LevelSession.AngleDistance(angle, session.Lands[i].Angle);
                if (diff < bestDiff)
                {
                    bestDiff = diff;
                    bestIndex = i;
                }
            }

            SelectLand(bestIndex);
            if (OnLandSelected != null) OnLandSelected(bestIndex);
        }

        /// <summary>將地形種類轉為中文顯示名稱。</summary>
        public static string TerrainLabel(TerrainKind terrain)
        {
            switch (terrain)
            {
                case TerrainKind.Grass: return "草地";
                case TerrainKind.Wild: return "荒地";
                case TerrainKind.Forest: return "森林";
                case TerrainKind.RockyGround: return "岩石地";
                case TerrainKind.Snow: return "雪地";
                default: return terrain.ToString();
            }
        }

        private static void FitSpriteScale(Transform t, Sprite spr, float targetWorldWidth)
        {
            if (t == null || spr == null) return;
            float w = spr.bounds.size.x;
            if (w > 0.001f)
            {
                float s = targetWorldWidth / w;
                t.localScale = new Vector3(s, s, 1f);
            }
        }

        private static Sprite solidSprite;
        private static Sprite CreateSolidSprite()
        {
            if (solidSprite != null) return solidSprite;
            var tex = new Texture2D(2, 2);
            tex.SetPixels(new[] { Color.white, Color.white, Color.white, Color.white });
            tex.Apply();
            solidSprite = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 2f);
            return solidSprite;
        }
    }
}
