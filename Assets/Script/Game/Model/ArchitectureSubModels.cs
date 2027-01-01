using System.Collections.Generic;
using PlantPlanet.User;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 建造中的建築資料
    /// </summary>
    public class BuildingUnderConstructionData : ArchitectureData
    {
        /// <summary>
        /// 等級
        /// </summary>
        protected new byte level = 0;
    }

    /// <summary>
    /// 消耗型建築資料
    /// </summary>
    public class ConsumeArchData : ArchitectureData
    {
    }

    /// <summary>
    /// 提升型建築資料
    /// </summary>
    public class ImproveArchData : ArchitectureData
    {
    }

    /// <summary>
    /// 倉庫建築資料
    /// </summary>
    public class StoreArchData : InventoryArchitectureData
    {
        public override Inventory Inventory => MUser.mUserData;

        /// <summary>
        /// 繼承指定倉庫
        /// </summary>
        public override Dictionary<IngredientKind, int> InventoryQuantity => MUser.mUserData.InventoryQuantity;
    }
}
