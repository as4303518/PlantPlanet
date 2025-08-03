using PlantPlanet.Game;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuildingUnderConstruction : MonoBehaviour
{
    /// <summary>
    /// 進度bar
    /// </summary>
    [SerializeField]
    private Image loadingBarImg;
    [SerializeField]
    private TextMeshProUGUI displayTime;

    #region prefab data
    /// <summary>
    /// Data
    /// </summary>
    private BuildingUnderConstructionFunc mfunc=new BuildingUnderConstructionFunc();
    #endregion

    public void Init(BuildingUnderConstructionFunc _func)
    {
        mfunc = _func;
    }



    public struct BuildingUnderConstructionFunc
    {
        /// <summary>
        /// 建造完成後的回調
        /// </summary>
        public Action buildingComplete;
        /// <summary>
        /// 最大建造時間
        /// </summary>
        public float maxBuildingTime;
    
    }





}
