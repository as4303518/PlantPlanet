using PlantPlanet.Game;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Common.Support;

public class BuildingUnderConstruction : MonoBehaviour
{
    /// <summary>
    /// 進度bar
    /// </summary>
    [SerializeField]
    private Image loadingBarImg;
    /// <summary>
    /// 顯示時間文字
    /// </summary>
    [SerializeField]
    private TextMeshProUGUI displayTime;
    /// <summary>
    /// 計時腳本
    /// </summary>
    private CalculateTime calcDateTime;

    #region prefab data
    /// <summary>
    /// Data
    /// </summary>
    private BuildingUnderConstructionFunc mfunc=new BuildingUnderConstructionFunc();
    #endregion
    /// <summary>
    /// 
    /// </summary>
    /// <param name="_func"></param>
    public void Init(BuildingUnderConstructionFunc _func)
    {
        mfunc = _func;
        calcDateTime = mfunc.calcDateTime;
        calcDateTime.StartCalc(timeStr => { displayTime.text = timeStr; });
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
        public CalculateTime calcDateTime;

    }

}
