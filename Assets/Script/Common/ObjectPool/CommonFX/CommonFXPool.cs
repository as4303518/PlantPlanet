using UnityEngine;

namespace Common.Support
{
    /// <summary>
    /// 跨場景共用的 2D 世界特效物件池（掛載於 Manager(Common)/CommonFXPool）。
    /// 獨立於 UI Canvas 之外，收納在普通 WorldFXPoolRoot 下；切換場景前呼叫 ReturnAllActive() 安全回收。
    /// </summary>
    public class CommonFXPool : PoolScopeBase
    {
        public static CommonFXPool Instance { get; private set; }

        [SerializeField]
        private CommonFXPoolCatalog catalog;

        [SerializeField]
        private Transform worldFXPoolRoot;

        [SerializeField]
        private bool dontDestroyOnLoad = false;

        private ComponentPool<MaskObj> maskObjPool;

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
                Debug.LogError("[CommonFXPool] CommonFXPoolCatalog 未指派！");
                return;
            }

            Transform root = GetOrCreateFXRoot();
            maskObjPool = RegisterPool("MaskObj", catalog.maskObj, root);
        }

        private Transform GetOrCreateFXRoot()
        {
            if (worldFXPoolRoot != null)
                return worldFXPoolRoot;

            var rootGo = new GameObject("WorldFXPoolRoot");
            rootGo.transform.SetParent(transform, false);
            worldFXPoolRoot = rootGo.transform;
            return worldFXPoolRoot;
        }

        public MaskObj RentMaskObj(Transform parent = null, bool active = false)
        {
            EnsureInitialized();
            if (maskObjPool == null)
            {
                Debug.LogError("[CommonFXPool] maskObjPool 未初始化或 Catalog 缺少 MaskObj Prefab。");
                return null;
            }
            return maskObjPool.Rent(parent, active, resetLocalTransform: false);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (Instance == this)
                Instance = null;
        }
    }
}
