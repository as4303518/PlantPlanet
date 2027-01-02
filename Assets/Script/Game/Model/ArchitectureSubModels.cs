using System.Collections.Generic;
using PlantPlanet.User;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 建造中的建築資料
    /// </summary>
    public class BuildingUnderConstructionData : ArchitectureData
    {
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
    /// 倉庫建築資料（指向全域共用主倉庫）
    /// </summary>
    public class StoreArchData : InventoryArchitectureData
    {
        public override Inventory Inventory => MUser.mUserData;

        public override Dictionary<string, int> InventoryQuantity => MUser.mUserData.InventoryQuantity;
    }
}
