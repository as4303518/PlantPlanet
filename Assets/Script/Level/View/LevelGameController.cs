using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 關卡星球主控制器：串接資料庫、模擬核心、星球視圖與 HUD
    /// </summary>
    public class LevelGameController : MonoBehaviour
    {
        /// <summary>關卡系統的資料入口。</summary>
        [Header("資料（可於 Inspector 直接替換或編輯）")]
        public LevelGameDatabase database;

        /// <summary>用於顯示星球的攝影機。</summary>
        [Header("場景參考（留空會自動建立）")]
        public Camera mainCamera;
        /// <summary>將模擬狀態呈現為星球畫面的元件。</summary>
        public PlanetView planetView;
        /// <summary>負責關卡選擇與遊戲介面的元件。</summary>
        public LevelHUD hud;

        /// <summary>目前執行的關卡模擬，未開始時為空值。</summary>
        public LevelSession Session { get; private set; }
        /// <summary>負責星球世界顯示的元件。</summary>
        public PlanetView PlanetView => planetView;
        /// <summary>目前的關卡模擬時間倍率，零代表暫停。</summary>
        public float TimeScale { get; private set; } = 1f;
        /// <summary>模擬時間倍率變更時觸發。</summary>
        public event Action<float> OnTimeScaleChanged;

        /// <summary>目前選取或執行的關卡設定。</summary>
        private LevelConfig currentConfig;

        /// <summary>初始化關卡控制器並準備關卡選擇介面。</summary>
        private void Start()
        {
            if (database == null)
            {
                Debug.LogError("[LevelGameController] 尚未指派 LevelGameDatabase！");
                return;
            }

            EnsureEventSystem();
            EnsureCamera();
            EnsurePlanetView();
            EnsureHUD();

            hud.Init(this, database);
        }

        /// <summary>依目前倍速推進關卡模擬。</summary>
        private void Update()
        {
            if (Session != null && Session.Outcome == LevelOutcome.Playing && TimeScale > 0f)
            {
                Session.Tick(Time.deltaTime * TimeScale);
            }
        }

        /// <summary>建立新的關卡模擬並連接星球顯示與介面。</summary>
        /// <param name="config">要建立模擬或載入的關卡設定。</param>
        public void StartLevel(LevelConfig config)
        {
            if (config == null || database == null) return;
            currentConfig = config;
            TimeScale = 1f;

            if (Session != null)
            {
                Session.OnMessage -= HandleMessage;
                Session.OnOutcome -= HandleOutcome;
                Session.OnLandChanged -= HandleLandChanged;
            }

            Session = new LevelSession(database, config);
            Session.OnMessage += HandleMessage;
            Session.OnOutcome += HandleOutcome;
            Session.OnLandChanged += HandleLandChanged;

            hud.ShowInGame();
            Canvas.ForceUpdateCanvases();
            planetView.Bind(Session, database, mainCamera, hud);
        }

        /// <summary>使用目前關卡設定重新開始。</summary>
        public void RestartLevel()
        {
            if (currentConfig != null) StartLevel(currentConfig);
        }

        /// <summary>解除目前模擬的事件訂閱並返回關卡選擇。</summary>
        public void ReturnToLevelSelect()
        {
            TimeScale = 1f;
            if (Session != null)
            {
                Session.OnMessage -= HandleMessage;
                Session.OnOutcome -= HandleOutcome;
                Session.OnLandChanged -= HandleLandChanged;
                Session = null;
            }
            planetView.Clear();
            hud.ShowLevelSelect();
        }

        /// <summary>進入下一關，沒有下一關時返回關卡選擇。</summary>
        public void StartNextLevel()
        {
            var next = FindNextLevel();
            if (next != null) StartLevel(next);
            else ReturnToLevelSelect();
        }

        /// <summary>設定關卡模擬倍速，限制在允許範圍內。</summary>
        /// <param name="scale">關卡模擬的時間倍率。</param>
        public void SetTimeScale(float scale)
        {
            float clamped = Mathf.Clamp(scale, 0f, 3f);
            if (Mathf.Approximately(TimeScale, clamped)) return;
            TimeScale = clamped;
            if (OnTimeScaleChanged != null) OnTimeScaleChanged(TimeScale);
        }

        /// <summary>從關卡清單尋找目前關卡的下一關。</summary>
        private LevelConfig FindNextLevel()
        {
            if (database == null || database.levels == null || currentConfig == null) return null;
            int idx = database.levels.levels.IndexOf(currentConfig);
            if (idx >= 0 && idx + 1 < database.levels.levels.Count)
                return database.levels.levels[idx + 1];
            return null;
        }

        /// <summary>將模擬訊息顯示為介面提示。</summary>
        /// <param name="msg">要顯示的訊息文字。</param>
        private void HandleMessage(string msg)
        {
            hud.ShowToast(msg);
        }

        /// <summary>通知介面重新整理變更土地的資訊。</summary>
        /// <param name="slot">變更或產出材料的土地資料。</param>
        private void HandleLandChanged(LandSlot slot)
        {
            hud.OnSessionLandChanged(slot);
        }

        /// <summary>處理關卡結算，記錄通關並顯示結果。</summary>
        /// <param name="outcome">關卡目前或結束時的結果。</param>
        private void HandleOutcome(LevelOutcome outcome)
        {
            bool firstClear = false;
            if (outcome == LevelOutcome.Cleared)
            {
                firstClear = LevelProgressStore.RecordClear(currentConfig.levelId, Session.Elapsed);
            }
            hud.ShowResult(outcome, currentConfig, Session.Elapsed, firstClear, FindNextLevel() != null);
        }

        /// <summary>若場景沒有事件系統則建立供介面使用的事件系統。</summary>
        private void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            es.transform.SetParent(null);
        }

        /// <summary>取得主攝影機，必要時建立正交攝影機。</summary>
        private void EnsureCamera()
        {
            if (mainCamera != null) return;
            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                var camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                mainCamera = camGo.AddComponent<Camera>();
                mainCamera.orthographic = true;
                mainCamera.orthographicSize = 4.2f;
                camGo.transform.position = new Vector3(0f, 0f, -10f);
                camGo.AddComponent<AudioListener>();
            }
        }

        /// <summary>確保星球顯示物件存在並訂閱土地選取事件。</summary>
        private void EnsurePlanetView()
        {
            if (planetView == null)
            {
                var go = new GameObject("PlanetView");
                planetView = go.AddComponent<PlanetView>();
            }
            planetView.OnLandSelected -= HandleLandSelected;
            planetView.OnLandSelected += HandleLandSelected;
            planetView.OnEmptySpaceClicked -= HandleEmptySpaceClicked;
            planetView.OnEmptySpaceClicked += HandleEmptySpaceClicked;
        }

        /// <summary>確保關卡介面物件存在。</summary>
        private void EnsureHUD()
        {
            if (hud != null) return;
            var go = new GameObject("LevelHUD");
            hud = go.AddComponent<LevelHUD>();
        }

        /// <summary>開啟選取土地的資訊面板。</summary>
        /// <param name="landIndex">土地在星球清單中的索引。</param>
        private void HandleLandSelected(int landIndex)
        {
            hud.OpenLandInspector(landIndex);
        }

        /// <summary>點擊星球外部空白區時，依設定自動關閉下方資訊面板。</summary>
        private void HandleEmptySpaceClicked()
        {
            if (hud != null && hud.closePopupOnClickOutside)
                hud.CloseInspector();
        }
    }
}
