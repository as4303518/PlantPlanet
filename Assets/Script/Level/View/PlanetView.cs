using System;
using System.Collections.Generic;
using PlantPlanet.Game;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 關卡星球的 2D 世界視圖
    /// 負責顯示圓形星球土地、建築、施工進度、移動中的工人、漂浮產出提示，以及拖曳旋轉／縮放／點擊土地
    /// </summary>
    public class PlanetView : MonoBehaviour
    {
        /// <summary>星球顯示使用的世界座標半徑。</summary>
        private const float PlanetRadius = 2.05f;
        /// <summary>建築顯示位置與星球中心的距離。</summary>
        private const float BuildingOffset = 2.00f;
        /// <summary>工人顯示位置與星球中心的距離。</summary>
        private const float WorkerRadius = 2.22f;

        /// <summary>目前連接的關卡模擬資料。</summary>
        private LevelSession session;
        /// <summary>目前關卡使用的資料庫。</summary>
        private LevelGameDatabase db;
        /// <summary>用來轉換輸入座標的攝影機。</summary>
        private Camera cam;

        /// <summary>星球世界顯示物件的根 Transform。</summary>
        private Transform planetRoot;
        /// <summary>星球外框的圖片元件。</summary>
        private SpriteRenderer outlineRenderer;
        /// <summary>依土地索引排列的顯示物件。</summary>
        private readonly List<LandVisual> landVisuals = new List<LandVisual>();
        /// <summary>依工人識別碼查找顯示物件。</summary>
        private readonly Dictionary<int, WorkerVisual> workerVisuals = new Dictionary<int, WorkerVisual>();
        /// <summary>目前正在播放的漂浮產出文字。</summary>
        private readonly List<FloatingText> floatingTexts = new List<FloatingText>();

        /// <summary>目前選取的土地索引，負值代表未選取。</summary>
        private int selectedLandIndex = -1;
        /// <summary>星球目前繞 Z 軸旋轉的角度。</summary>
        private float planetRotationZ;
        /// <summary>是否正在拖曳星球。</summary>
        private bool dragging;
        /// <summary>開始拖曳時的螢幕座標。</summary>
        private Vector3 dragStartScreen;
        /// <summary>上一幀記錄的滑鼠螢幕座標。</summary>
        private Vector3 lastMouseScreen;
        /// <summary>本次按下滑鼠時是否位於介面上。</summary>
        private bool pointerStartedOverUI;

        /// <summary>通知介面使用者選取的土地索引。</summary>
        public event Action<int> OnLandSelected;

        /// <summary>單塊土地對應的場景顯示物件。</summary>
        private class LandVisual
        {
            /// <summary>此顯示物件對應的土地。</summary>
            public LandSlot slot;
            /// <summary>此顯示物件的根 Transform。</summary>
            public Transform root;
            /// <summary>土地地形的圖片元件。</summary>
            public SpriteRenderer terrainSr;
            /// <summary>土地建築的圖片元件。</summary>
            public SpriteRenderer buildingSr;
            /// <summary>施工進度顯示物件的根節點。</summary>
            public GameObject progressRoot;
            /// <summary>施工進度條填滿部分的 Transform。</summary>
            public Transform progressFill;
            /// <summary>土地上的狀態標記文字。</summary>
            public TextMeshPro badgeText;
            /// <summary>土地選取時顯示的高亮物件。</summary>
            public GameObject highlightObj;
        }

        /// <summary>工人資料與其場景顯示物件的對應。</summary>
        private class WorkerVisual
        {
            /// <summary>此顯示物件對應的工人資料。</summary>
            public WorkerUnit unit;
            /// <summary>此顯示物件的根 Transform。</summary>
            public Transform root;
            /// <summary>工人本體的圖片元件。</summary>
            public SpriteRenderer bodySr;
            /// <summary>工人攜帶材料的圖片元件。</summary>
            public SpriteRenderer carrySr;
        }

        /// <summary>短暫漂浮文字的顯示與動畫資料。</summary>
        private class FloatingText
        {
            /// <summary>漂浮文字的 TextMesh Pro 元件。</summary>
            public TextMeshPro tmp;
            /// <summary>漂浮文字已顯示的秒數。</summary>
            public float elapsed;
            /// <summary>漂浮文字的顯示秒數。</summary>
            public float duration;
            /// <summary>漂浮文字每秒移動的方向與距離。</summary>
            public Vector3 velocity;
        }

        /// <summary>目前選取的土地索引，負值代表未選取。</summary>
        public int SelectedLandIndex => selectedLandIndex;

        /// <summary>連接模擬資料與攝影機，建立星球顯示並訂閱事件。</summary>
        /// <param name="newSession">要連接的關卡模擬資料。</param>
        /// <param name="database">提供關卡、建築、材料與介面資料的資料庫。</param>
        /// <param name="mainCamera">用於顯示與選取星球的攝影機。</param>
        public void Bind(LevelSession newSession, LevelGameDatabase database, Camera mainCamera)
        {
            Clear();
            session = newSession;
            db = database;
            cam = mainCamera;

            if (cam != null && db != null && db.skin != null)
            {
                cam.backgroundColor = db.skin.backgroundColor;
                cam.orthographicSize = cam.aspect < 0.85f ? 5.6f : 4.2f;
            }

            planetRotationZ = 0f;
            selectedLandIndex = -1;

            var rootGo = new GameObject("PlanetRoot");
            rootGo.transform.SetParent(transform, false);
            float yOffset = (cam != null && cam.aspect < 0.85f) ? 0.55f : -0.35f;
            rootGo.transform.localPosition = new Vector3(0f, yOffset, 0f);
            planetRoot = rootGo.transform;

            if (session == null) return;

            BuildPlanetVisuals();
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
                Destroy(planetRoot.gameObject);
                planetRoot = null;
            }
            landVisuals.Clear();
            workerVisuals.Clear();
            floatingTexts.Clear();
            selectedLandIndex = -1;
        }

        /// <summary>設定選取土地並更新高亮顯示。</summary>
        /// <param name="index">關卡在清單中的索引。</param>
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

        /// <summary>依模擬土地與工人資料建立星球顯示物件。</summary>
        private void BuildPlanetVisuals()
        {
            int radian = Mathf.RoundToInt(360f / session.Lands.Count);

            // 外框圓環
            if (db.skin != null && db.skin.planetOutline != null)
            {
                var ringGo = new GameObject("PlanetOutline");
                ringGo.transform.SetParent(planetRoot, false);
                ringGo.transform.localPosition = new Vector3(0f, 0f, -0.02f);
                outlineRenderer = ringGo.AddComponent<SpriteRenderer>();
                outlineRenderer.sprite = db.skin.planetOutline;
                outlineRenderer.sortingOrder = 2;
                float size = db.skin.planetOutline.bounds.size.x;
                if (size > 0.01f)
                {
                    float scale = (PlanetRadius * 2.02f) / size;
                    ringGo.transform.localScale = new Vector3(scale, scale, 1f);
                }
            }

            // 土地扇形
            for (int i = 0; i < session.Lands.Count; i++)
            {
                var slot = session.Lands[i];
                var lv = CreateLandVisual(slot, radian);
                landVisuals.Add(lv);
                RefreshLandVisual(lv);
            }

            // 工人
            foreach (var w in session.Workers)
            {
                CreateWorkerVisual(w);
            }
        }

        /// <summary>建立指定土地的地形、建築與進度顯示物件。</summary>
        /// <param name="slot">變更或產出材料的土地資料。</param>
        /// <param name="radian">單塊土地的角度，單位為度。</param>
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

            // 選取標記（土地外緣的小亮點）
            var hlGo = new GameObject("Highlight");
            hlGo.transform.SetParent(go.transform, false);
            hlGo.transform.localPosition = new Vector3(0f, PlanetRadius * 0.84f, -0.05f);
            var hlSr = hlGo.AddComponent<SpriteRenderer>();
            hlSr.sprite = db.skin != null ? db.skin.workerSprite : null;
            hlSr.color = new Color(1f, 0.92f, 0.25f, 0.95f);
            hlSr.sortingOrder = 6;
            FitSpriteScale(hlGo.transform, hlSr.sprite, 0.28f);
            hlGo.SetActive(false);

            // 建築圖示
            var bGo = new GameObject("Building");
            bGo.transform.SetParent(go.transform, false);
            bGo.transform.localPosition = new Vector3(0f, BuildingOffset, -0.1f);
            var bSr = bGo.AddComponent<SpriteRenderer>();
            bSr.sortingOrder = 4;

            // 施工進度條
            var progRoot = new GameObject("BuildProgress");
            progRoot.transform.SetParent(go.transform, false);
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

            // 等級／狀態文字
            var badgeGo = new GameObject("Badge");
            badgeGo.transform.SetParent(go.transform, false);
            badgeGo.transform.localPosition = new Vector3(0f, PlanetRadius * 0.62f, -0.15f);
            var tmp = badgeGo.AddComponent<TextMeshPro>();
            if (db.skin != null && db.skin.font != null) tmp.font = db.skin.font;
            tmp.fontSize = 2.0f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(0.2f, 0.14f, 0.08f, 1f);
            tmp.sortingOrder = 7;

            return new LandVisual
            {
                slot = slot,
                root = go.transform,
                terrainSr = terrainSr,
                buildingSr = bSr,
                progressRoot = progRoot,
                progressFill = fillPivot.transform,
                badgeText = tmp,
                highlightObj = hlGo,
            };
        }

        /// <summary>依土地上的建築與施工狀態更新顯示。</summary>
        /// <param name="lv">要填入的關卡設定。</param>
        private void RefreshLandVisual(LandVisual lv)
        {
            var b = lv.slot.Building;
            if (b == null)
            {
                lv.buildingSr.sprite = null;
                lv.progressRoot.SetActive(false);
                lv.badgeText.text = TerrainLabel(lv.slot.Terrain);
                return;
            }

            lv.buildingSr.sprite = b.Def.sprite != null ? b.Def.sprite : (db.skin != null ? db.skin.constructionSprite : null);
            lv.buildingSr.color = b.IsOperational ? Color.white : new Color(1f, 1f, 1f, 0.55f);
            lv.buildingSr.transform.localScale = Vector3.one * 0.95f;

            lv.progressRoot.SetActive(b.UnderConstruction);
            if (b.UnderConstruction)
            {
                lv.progressFill.localScale = new Vector3(Mathf.Clamp01(b.BuildProgress01), 1f, 1f);
                lv.badgeText.text = b.IsUpgrading ? ("升級中 Lv" + b.TargetLevel) : "建造中";
            }
            else
            {
                lv.badgeText.text = b.Def.displayName + " Lv" + b.Level;
            }
        }

        /// <summary>建立工人本體與攜帶物品的顯示物件。</summary>
        /// <param name="w">要更新或查詢的工人資料。</param>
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

            var wv = new WorkerVisual
            {
                unit = w,
                root = go.transform,
                bodySr = bodySr,
                carrySr = carrySr,
            };
            workerVisuals[w.Id] = wv;
            UpdateWorkerVisual(wv);
        }

        /// <summary>依工人位置、行動與攜帶材料更新外觀。</summary>
        /// <param name="wv">工人與其顯示物件的對應資料。</param>
        private void UpdateWorkerVisual(WorkerVisual wv)
        {
            var w = wv.unit;
            wv.root.localEulerAngles = new Vector3(0f, 0f, w.Angle);

            Color c;
            if (w.Activity == WorkerActivity.Eating || w.Activity == WorkerActivity.GoingToEat)
                c = new Color(1f, 0.55f, 0.72f, 1f);
            else if (w.Role == WorkerRole.Producer)
                c = w.Activity == WorkerActivity.WaitingInputs ? new Color(0.95f, 0.45f, 0.35f, 1f) : new Color(0.35f, 0.85f, 0.42f, 1f);
            else if (w.Role == WorkerRole.Hauler)
                c = new Color(1f, 0.78f, 0.22f, 1f);
            else
                c = new Color(0.95f, 0.95f, 0.95f, 1f);

            wv.bodySr.color = c;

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

        /// <summary>收到土地變更事件時更新對應的顯示。</summary>
        /// <param name="slot">變更或產出材料的土地資料。</param>
        private void HandleLandChanged(LandSlot slot)
        {
            if (slot.Index >= 0 && slot.Index < landVisuals.Count)
                RefreshLandVisual(landVisuals[slot.Index]);
        }

        /// <summary>收到新增工人事件時建立工人顯示物件。</summary>
        /// <param name="w">要更新或查詢的工人資料。</param>
        private void HandleWorkerAdded(WorkerUnit w)
        {
            CreateWorkerVisual(w);
        }

        /// <summary>在產出土地上顯示短暫的材料數量文字。</summary>
        /// <param name="slot">產出材料的建築所在土地。</param>
        /// <param name="item">剛產出的材料種類。</param>
        /// <param name="amount">剛產出的材料數量。</param>
        private void HandleProduced(LandSlot slot, IngredientKind item, int amount)
        {
            if (planetRoot == null) return;
            var go = new GameObject("Float_" + item);
            go.transform.SetParent(planetRoot, false);
            float rad = (slot.Angle + 90f) * Mathf.Deg2Rad;
            Vector3 dir = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f);
            go.transform.localPosition = dir * (BuildingOffset + 0.75f) + new Vector3(0f, 0f, -0.35f);
            go.transform.localEulerAngles = new Vector3(0f, 0f, -planetRotationZ);

            var tmp = go.AddComponent<TextMeshPro>();
            if (db.skin != null && db.skin.font != null) tmp.font = db.skin.font;
            tmp.text = "+" + amount + " " + db.ingredients.DisplayName(item);
            tmp.fontSize = 2.4f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(1f, 0.96f, 0.65f, 1f);
            tmp.sortingOrder = 15;

            floatingTexts.Add(new FloatingText
            {
                tmp = tmp,
                elapsed = 0f,
                duration = 1.1f,
                velocity = dir * 0.75f,
            });
        }

        /// <summary>更新工人、施工進度與漂浮文字的顯示。</summary>
        private void Update()
        {
            if (session == null || planetRoot == null) return;

            HandleInput();

            // 更新施工進度條
            for (int i = 0; i < landVisuals.Count; i++)
            {
                var lv = landVisuals[i];
                var b = lv.slot.Building;
                if (b != null && b.UnderConstruction)
                {
                    lv.progressFill.localScale = new Vector3(Mathf.Clamp01(b.BuildProgress01), 1f, 1f);
                }
            }

            // 更新工人位置與狀態色
            foreach (var pair in workerVisuals)
            {
                UpdateWorkerVisual(pair.Value);
            }

            // 更新漂浮文字
            for (int i = floatingTexts.Count - 1; i >= 0; i--)
            {
                var ft = floatingTexts[i];
                ft.elapsed += Time.deltaTime;
                if (ft.elapsed >= ft.duration)
                {
                    Destroy(ft.tmp.gameObject);
                    floatingTexts.RemoveAt(i);
                    continue;
                }
                ft.tmp.transform.localPosition += ft.velocity * Time.deltaTime;
                ft.tmp.transform.localEulerAngles = new Vector3(0f, 0f, -planetRotationZ);
                var col = ft.tmp.color;
                col.a = 1f - (ft.elapsed / ft.duration);
                ft.tmp.color = col;
            }
        }

        /// <summary>處理星球旋轉、縮放與土地點選。</summary>
        private void HandleInput()
        {
            if (cam == null) return;

            bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

            // 滾輪縮放
            if (!overUI)
            {
                float scroll = Input.mouseScrollDelta.y;
                if (Mathf.Abs(scroll) > 0.01f)
                {
                    cam.orthographicSize = Mathf.Clamp(cam.orthographicSize - scroll * 0.35f, 2.8f, 6.0f);
                }
            }

            if (Input.GetMouseButtonDown(0))
            {
                pointerStartedOverUI = overUI;
                if (!pointerStartedOverUI)
                {
                    dragging = true;
                    dragStartScreen = Input.mousePosition;
                    lastMouseScreen = Input.mousePosition;
                }
            }
            else if (Input.GetMouseButton(0) && dragging)
            {
                Vector3 delta = Input.mousePosition - lastMouseScreen;
                lastMouseScreen = Input.mousePosition;
                if (Mathf.Abs(delta.x) > 0.01f)
                {
                    planetRotationZ -= delta.x * 0.25f;
                    planetRoot.localEulerAngles = new Vector3(0f, 0f, planetRotationZ);
                }
            }
            else if (Input.GetMouseButtonUp(0) && dragging)
            {
                dragging = false;
                if (!pointerStartedOverUI && Vector3.Distance(dragStartScreen, Input.mousePosition) < 12f)
                {
                    TryPickLand(Input.mousePosition);
                }
            }
        }

        /// <summary>將螢幕位置轉為星球座標，選取最接近的土地。</summary>
        /// <param name="screenPos">螢幕座標，用於判斷選取的土地。</param>
        private void TryPickLand(Vector3 screenPos)
        {
            Vector3 world = cam.ScreenToWorldPoint(screenPos);
            Vector2 local = planetRoot.InverseTransformPoint(world);
            float dist = local.magnitude;
            if (dist < 0.2f || dist > BuildingOffset + 1.2f) return;

            // 0 度在 +Y，逆時針增加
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
        /// <param name="terrain">要轉為中文名稱的地形種類。</param>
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

        /// <summary>依圖片原始寬度縮放物件至指定世界寬度。</summary>
        /// <param name="t">要縮放的物件 Transform。</param>
        /// <param name="spr">要依尺寸縮放的圖片。</param>
        /// <param name="targetWorldWidth">圖片顯示後的世界座標寬度。</param>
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

        /// <summary>供純色圖形重用的 Sprite 快取。</summary>
        private static Sprite solidSprite;
        /// <summary>建立供顯示物件使用的純色 Sprite。</summary>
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
