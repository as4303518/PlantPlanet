using Common.Support;
using UnityEngine;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 關卡場景專屬物件池（不走全域 Singleton，由 MainGameManager 直接引用並注入至星球、土地與工作者系統）。
    /// 重開關卡可呼叫 ReturnAllActive() 立即復用；離開關卡或場景卸載時自動 DisposeAll() 徹底釋放。
    /// </summary>
    public class LevelObjectPool : PoolScopeBase
    {
        [SerializeField]
        private LevelPoolCatalog catalog;

        private ComponentPool<Planet> planetPool;
        private ComponentPool<PieceLand> pieceLandPool;
        private ComponentPool<Worker> workerPool;
        private ComponentPool<Chara> npcPool;
        private ComponentPool<BuildingUnderConstruction> buildingConstructionPool;
        private ComponentPool<ProductionArch> productionArchPool;
        private ComponentPool<FarmProductionArch> farmProductionArchPool;
        private ComponentPool<ConsumeArch> consumeArchPool;
        private ComponentPool<ImproveArch> improveArchPool;
        private ComponentPool<StoreArch> storeArchPool;

        protected override void InitializePools()
        {
            if (catalog == null)
            {
                Debug.LogError("[LevelObjectPool] LevelPoolCatalog 未指派！");
                return;
            }

            planetPool = RegisterPool("Planet", catalog.planet);
            pieceLandPool = RegisterPool("PieceLand", catalog.pieceLand);
            workerPool = RegisterPool("Worker", catalog.worker);
            npcPool = RegisterPool("Npc", catalog.npc);
            buildingConstructionPool = RegisterPool("BuildingConstruction", catalog.buildingConstruction);
            productionArchPool = RegisterPool("ProductionArch", catalog.productionArch);
            farmProductionArchPool = RegisterPool("FarmProductionArch", catalog.farmProductionArch);
            consumeArchPool = RegisterPool("ConsumeArch", catalog.consumeArch);
            improveArchPool = RegisterPool("ImproveArch", catalog.improveArch);
            storeArchPool = RegisterPool("StoreArch", catalog.storeArch);
        }

        public Planet RentPlanet(Transform parent = null, bool active = false)
            => RentFrom(planetPool, nameof(planetPool), parent, active, resetLocalTransform: parent != null);

        public PieceLand RentPieceLand(Transform parent = null, bool active = false)
            => RentFrom(pieceLandPool, nameof(pieceLandPool), parent, active, resetLocalTransform: parent != null);

        public Worker RentWorker(Transform parent = null, bool active = false)
            => RentFrom(workerPool, nameof(workerPool), parent, active, resetLocalTransform: false);

        public Chara RentNpc(Transform parent = null, bool active = false)
            => RentFrom(npcPool, nameof(npcPool), parent, active, resetLocalTransform: false);

        public BuildingUnderConstruction RentBuildingConstruction(Transform parent = null, bool active = false)
            => RentFrom(buildingConstructionPool, nameof(buildingConstructionPool), parent, active, resetLocalTransform: parent != null);

        public ProductionArch RentProductionArch(Transform parent = null, bool active = false)
            => RentFrom(productionArchPool, nameof(productionArchPool), parent, active, resetLocalTransform: parent != null);

        public FarmProductionArch RentFarmProductionArch(Transform parent = null, bool active = false)
            => RentFrom(farmProductionArchPool, nameof(farmProductionArchPool), parent, active, resetLocalTransform: parent != null);

        public ConsumeArch RentConsumeArch(Transform parent = null, bool active = false)
            => RentFrom(consumeArchPool, nameof(consumeArchPool), parent, active, resetLocalTransform: parent != null);

        public ImproveArch RentImproveArch(Transform parent = null, bool active = false)
            => RentFrom(improveArchPool, nameof(improveArchPool), parent, active, resetLocalTransform: parent != null);

        public StoreArch RentStoreArch(Transform parent = null, bool active = false)
            => RentFrom(storeArchPool, nameof(storeArchPool), parent, active, resetLocalTransform: parent != null);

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
                Debug.LogError($"[LevelObjectPool] 池 {poolLabel} 未初始化或 LevelPoolCatalog 缺少對應 Prefab。");
                return null;
            }
            return pool.Rent(parent, active, resetLocalTransform);
        }
    }
}
