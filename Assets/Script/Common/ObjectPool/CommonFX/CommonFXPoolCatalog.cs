using UnityEngine;

namespace Common.Support
{
    /// <summary>
    /// 跨場景共用 2D 世界特效物件池設定表（關卡、家園、駐點星球共用）
    /// </summary>
    [CreateAssetMenu(
        fileName = "CommonFXPoolCatalog",
        menuName = "PlantPlanet/ObjectPool/Common FX Pool Catalog")]
    public class CommonFXPoolCatalog : ScriptableObject
    {
        [Header("2D 世界物件遮罩與反白特效")]
        public PoolEntryConfig<MaskObj> maskObj = new PoolEntryConfig<MaskObj>(null, 4, 24, 0);
    }
}
