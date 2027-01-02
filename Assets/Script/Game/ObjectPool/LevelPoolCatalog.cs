using Common.Support;
using UnityEngine;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 關卡／星球場景專屬物件池設定表（與共用 UI 池分離，隨關卡建立與釋放）
    /// </summary>
    [CreateAssetMenu(
        fileName = "LevelPoolCatalog",
        menuName = "PlantPlanet/ObjectPool/Level Pool Catalog")]
    public class LevelPoolCatalog : ScriptableObject
    {
        [Header("星球與土地")]
        public PoolEntryConfig<Planet> planet = new PoolEntryConfig<Planet>(null, 1, 4, 0);
        public PoolEntryConfig<PieceLand> pieceLand = new PoolEntryConfig<PieceLand>(null, 15, 32, 0);

        [Header("角色")]
        public PoolEntryConfig<Worker> worker = new PoolEntryConfig<Worker>(null, 6, 32, 0);
        public PoolEntryConfig<Chara> npc = new PoolEntryConfig<Chara>(null, 2, 16, 0);

        [Header("建築與建造狀態")]
        public PoolEntryConfig<BuildingUnderConstruction> buildingConstruction = new PoolEntryConfig<BuildingUnderConstruction>(null, 4, 16, 0);
        public PoolEntryConfig<ProductionArch> productionArch = new PoolEntryConfig<ProductionArch>(null, 6, 24, 0);
        public PoolEntryConfig<FarmProductionArch> farmProductionArch = new PoolEntryConfig<FarmProductionArch>(null, 6, 24, 0);
        public PoolEntryConfig<ConsumeArch> consumeArch = new PoolEntryConfig<ConsumeArch>(null, 4, 16, 0);
        public PoolEntryConfig<ImproveArch> improveArch = new PoolEntryConfig<ImproveArch>(null, 4, 16, 0);
        public PoolEntryConfig<StoreArch> storeArch = new PoolEntryConfig<StoreArch>(null, 4, 16, 0);
    }
}
