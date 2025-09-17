using Common.Support;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Common.Support
{

    /// <summary>
    /// 物件池加載的Prefab
    /// </summary>

    [CreateAssetMenu
    (
    fileName = "PoolObjectPrefabsManager",
    menuName = "CustomCreate/PoolObjectPrefabsManager"
    )
    ]
    public class PoolObjectPrefabs : ScriptableObject
    {
        public PoolObject PlanetPrefab;
        public PoolObject NpcPrefab;
        public PoolObject WorkerPrefab;
        public PoolObject Piece_Prefab;
        public PoolObject BuildingConstructionPrefab;
        public PoolObject TipTextPrefab;
        public PoolObject TipPopupPrefab;
        public PoolObject MaskUIPrefab;
        public PoolObject MaskObjPrefab;
        public PoolObject ProductionArchPrefab;
        public PoolObject FarmProductionArchPrefab;
        public PoolObject ConsumeArchPrefab;
        public PoolObject ImproveArchPrefab;
        public PoolObject StoreArchPrefab;
        public PoolObject IngredientCell_50Prefab;
        public PoolObject IngredientCell_100Prefab;
        public PoolObject IngredientCellBackground60Prefab;
        public PoolObject IngredientCellBackground120Prefab;
        public PoolObject IngredientCellBackground240Prefab;
    }

    /// <summary>
    /// 池子分類(因為同樣的type也會有不同的material,所以打算用enum去區分比較快)
    /// </summary>
    public enum PoolObjectType
    {
        /// <summary>
        /// 無
        /// </summary>
        None,
        /// <summary>
        /// 星球
        /// </summary>
        Planet,
        /// <summary>
        /// 任務人
        /// </summary>
        Npc,
        /// <summary>
        /// 工作者
        /// </summary>
        Worker,
        /// <summary>
        /// 土地
        /// </summary>
        Piece_,
        /// <summary>
        /// 建造中的模型特效
        /// </summary>
        BuildingConstruction,
        /// <summary>
        /// 提示文字
        /// </summary>
        TipText,
        /// <summary>
        /// 提示文字
        /// </summary>
        TipPopup,
        /// <summary>
        /// 遮罩UI版本
        /// </summary>
        MaskUI,
        /// <summary>
        /// obj版本
        /// </summary>
        MaskObj,
        /// <summary>
        /// (生產，製造)建築
        /// </summary>
        ProductionArch,
        /// <summary>
        /// (農場，地田)建築
        /// </summary>
        FarmProductionArch,
        /// <summary>
        /// 消耗 建築
        /// </summary>
        ConsumeArch,
        /// <summary>
        /// 提升(士氣，速度，產能)建築
        /// </summary>
        ImproveArch,
        /// <summary>
        /// (增加人口,銷售,儲存,裝飾，其他特殊開面板)建築
        /// </summary>
        StoreArch,
        /// <summary>
        /// 材料cell 
        /// </summary>
        IngredientCell_100,
        /// <summary>
        /// 材料cell 
        /// </summary>
        IngredientCell_50,
 
        /// <summary>
        /// 材料cell(有背景 數量)
        /// </summary>
        IngredientCellBackground60,
        /// <summary>
        /// 材料cell (有背景 數量)
        /// </summary>
        IngredientCellBackground120,
        /// <summary>
        /// 材料cell(有背景 數量)
        /// </summary>
        IngredientCellBackground240,
    }







}