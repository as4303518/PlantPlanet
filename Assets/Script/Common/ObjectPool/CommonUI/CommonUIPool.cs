using PlantPlanet.Common;
using PlantPlanet.Game;
using UnityEngine;

namespace Common.Support
{
    /// <summary>
    /// 跨場景共用的 UI 零件物件池（掛載於 Manager(Common)/CommonUIPool）。
    /// 閒置 UI 收納於停用的 UIPoolCanvas 下，避免移出 Canvas 造成 RectTransform 重建。
    /// </summary>
    public class CommonUIPool : PoolScopeBase
    {
        public static CommonUIPool Instance { get; private set; }

        [SerializeField]
        private CommonUIPoolCatalog catalog;

        [SerializeField]
        private RectTransform uiPoolRoot;

        [SerializeField]
        private bool dontDestroyOnLoad = false;

        private ComponentPool<TipText> tipTextPool;
        private ComponentPool<MaskUI> maskUIPool;
        private ComponentPool<IngredientArchCell> ingredientCell50Pool;
        private ComponentPool<IngredientArchCell> ingredientCell100Pool;
        private ComponentPool<IngredientCellBackground> ingredientBg60Pool;
        private ComponentPool<IngredientCellBackground> ingredientBg120Pool;
        private ComponentPool<IngredientCellBackground> ingredientBg240Pool;

        protected override void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            if (dontDestroyOnLoad)
                DontDestroyOnLoad(transform.root.gameObject);

            base.Awake();
        }

        protected override void InitializePools()
        {
            if (catalog == null)
            {
                Debug.LogError("[CommonUIPool] CommonUIPoolCatalog 未指派！");
                return;
            }

            RectTransform root = GetOrCreateUIPoolRoot();

            tipTextPool = RegisterPool("TipText", catalog.tipText, root);
            maskUIPool = RegisterPool("MaskUI", catalog.maskUI, root);
            ingredientCell50Pool = RegisterPool("IngredientCell_50", catalog.ingredientCell50, root);
            ingredientCell100Pool = RegisterPool("IngredientCell_100", catalog.ingredientCell100, root);
            ingredientBg60Pool = RegisterPool("IngredientBg_60", catalog.ingredientBg60, root);
            ingredientBg120Pool = RegisterPool("IngredientBg_120", catalog.ingredientBg120, root);
            ingredientBg240Pool = RegisterPool("IngredientBg_240", catalog.ingredientBg240, root);
        }

        private RectTransform GetOrCreateUIPoolRoot()
        {
            if (uiPoolRoot != null)
            {
                if (uiPoolRoot.TryGetComponent<Canvas>(out var existingCanvas))
                    existingCanvas.enabled = false;
                return uiPoolRoot;
            }

            var canvasGo = new GameObject("UIPoolCanvas", typeof(RectTransform), typeof(Canvas));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.enabled = false;
            uiPoolRoot = canvasGo.GetComponent<RectTransform>();
            return uiPoolRoot;
        }

        public TipText RentTipText(Transform parent, bool active = false)
            => RentFrom(tipTextPool, nameof(tipTextPool), parent, active, resetLocalTransform: true);

        public MaskUI RentMaskUI(Transform parent = null, bool active = false)
            => RentFrom(maskUIPool, nameof(maskUIPool), parent, active, resetLocalTransform: false);

        public IngredientArchCell RentIngredientCell50(Transform parent, bool active = true)
            => RentFrom(ingredientCell50Pool, nameof(ingredientCell50Pool), parent, active, resetLocalTransform: true);

        public IngredientArchCell RentIngredientCell100(Transform parent, bool active = true)
            => RentFrom(ingredientCell100Pool, nameof(ingredientCell100Pool), parent, active, resetLocalTransform: true);

        public IngredientCellBackground RentIngredientBg60(Transform parent, bool active = false)
            => RentFrom(ingredientBg60Pool, nameof(ingredientBg60Pool), parent, active, resetLocalTransform: true);

        public IngredientCellBackground RentIngredientBg120(Transform parent, bool active = false)
            => RentFrom(ingredientBg120Pool, nameof(ingredientBg120Pool), parent, active, resetLocalTransform: true);

        public IngredientCellBackground RentIngredientBg240(Transform parent, bool active = false)
            => RentFrom(ingredientBg240Pool, nameof(ingredientBg240Pool), parent, active, resetLocalTransform: true);

        private T RentFrom<T>(
            ComponentPool<T> pool,
            string poolLabel,
            Transform parent,
            bool active,
            bool resetLocalTransform) where T : Component
        {
            EnsureInitialized();
            if (pool == null)
            {
                Debug.LogError($"[CommonUIPool] 池 {poolLabel} 未初始化或 Catalog 缺少對應 Prefab。");
                return null;
            }
            return pool.Rent(parent, active, resetLocalTransform);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (Instance == this)
                Instance = null;
        }
    }
}
