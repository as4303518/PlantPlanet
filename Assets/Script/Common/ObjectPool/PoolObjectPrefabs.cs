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
        public PoolObject Piece_Prefab;
        public PoolObject BuildingConstructionPrefab;
        public PoolObject TipPopupPrefab;
        public PoolObject MaskUIPrefab;
        public PoolObject MaskObjPrefab;
        public PoolObject ProductionArchPrefab;
        public PoolObject ConsumeArchPrefab;
        public PoolObject ImproveArchPrefab;
        public PoolObject StoreArchPrefab;
        public PoolObject IngredientCellBackground150Prefab;
    }

}