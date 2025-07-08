using PlantPlanet.Common;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


namespace PlantPlanet.Game
{
    /// <summary>
    /// 建築列表
    /// </summary>
    public class ArchitectureListPopup : BasePopup<ArchitectureListPopupFunc>
    {
        #region UI
        //拿建築列表的靜態靜態資料
        /// <summary>
        /// 建築類型
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI architectureType;
        /// <summary>
        /// 建築名稱
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI architectureName;

        /// <summary>
        /// 可建造地形母物件
        /// </summary>
        [SerializeField]
        private GameObject canBuildTerrainParent;

        /// <summary>
        /// 介紹功能(生產及消耗)母物件
        /// </summary>
        [SerializeField]
        private GameObject functionListParent;

        /// <summary>
        /// 介紹功能(生產及消耗)母物件
        /// </summary>
        [SerializeField]
        private GameObject architectureTypeParent;

        /// <summary>
        /// 介紹功能(生產及消耗)母物件
        /// </summary>
        [SerializeField]
        private GameObject architectureParent;

        /// <summary>
        /// 主建築圖示按鈕(點擊開啟字典視窗)
        /// </summary>
        [SerializeField]
        private Button architectureBtn;

        /// <summary>
        /// 建築功能按鈕陣列(生產與消耗)
        /// </summary>
        [SerializeField]
        private Button[] functionListBtn;

        /// <summary>
        /// 建築類型按鈕陣列(方便找建築)
        /// </summary>
        [SerializeField]
        private Button[] architectureTypeListBtn;

        /// <summary>
        /// 建築按鈕陣列(主要顯示建築)
        /// </summary>
        [SerializeField]
        private Button[] architectureListBtn;

        /// <summary>
        /// 確認按鈕(建造建築)
        /// </summary>
        [SerializeField]
        private Button confirmBtn;

        /// <summary>
        /// 取消按鈕(建造建築)
        /// </summary>
        [SerializeField]
        private Button cancelBtn;
        #endregion

        #region prefab&coroutinue
        /// <summary>
        /// 可建造地形Prefab
        /// </summary>
        [SerializeField]
        private GameObject canBuildterrainPrefab;
        /// <summary>
        /// 介紹生產或者消耗Prefab
        /// </summary>
        [SerializeField]
        private GameObject introduceFunctionPrefab;
        /// <summary>
        /// 建築類型Prefab
        /// </summary>
        [SerializeField]
        private GameObject architectureTypePrefab;

        /// <summary>
        /// 建築類型Prefab
        /// </summary>
        [SerializeField]
        private GameObject architectureImagePrefab;
        #endregion


    }





    public struct ArchitectureListPopupFunc 
    {
    
    
    
    
    
    
    }


}
