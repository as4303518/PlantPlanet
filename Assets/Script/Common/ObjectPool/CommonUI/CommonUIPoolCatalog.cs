using PlantPlanet.Common;
using PlantPlanet.Game;
using UnityEngine;

namespace Common.Support
{
    /// <summary>
    /// 共用 UI 物件池設定表（跨場景常駐 UI 零件）
    /// </summary>
    [CreateAssetMenu(
        fileName = "CommonUIPoolCatalog",
        menuName = "PlantPlanet/ObjectPool/Common UI Pool Catalog")]
    public class CommonUIPoolCatalog : ScriptableObject
    {
        [Header("提示與 UI 遮罩")]
        public PoolEntryConfig<TipText> tipText = new PoolEntryConfig<TipText>(null, 4, 24, 0);
        public PoolEntryConfig<MaskUI> maskUI = new PoolEntryConfig<MaskUI>(null, 4, 16, 0);

        [Header("共用材料圖示 Cell（無背景）")]
        public PoolEntryConfig<IngredientArchCell> ingredientCell50 = new PoolEntryConfig<IngredientArchCell>(null, 16, 64, 0);
        public PoolEntryConfig<IngredientArchCell> ingredientCell100 = new PoolEntryConfig<IngredientArchCell>(null, 8, 32, 0);

        [Header("共用材料圖示 Cell（有背景與數量）")]
        public PoolEntryConfig<IngredientCellBackground> ingredientBg60 = new PoolEntryConfig<IngredientCellBackground>(null, 8, 32, 0);
        public PoolEntryConfig<IngredientCellBackground> ingredientBg120 = new PoolEntryConfig<IngredientCellBackground>(null, 12, 48, 0);
        public PoolEntryConfig<IngredientCellBackground> ingredientBg240 = new PoolEntryConfig<IngredientCellBackground>(null, 8, 24, 0);
    }
}
