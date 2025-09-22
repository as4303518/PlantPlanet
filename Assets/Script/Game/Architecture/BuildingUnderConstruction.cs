using PlantPlanet.Game;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Common.Support;
using Cysharp.Threading.Tasks;
using Unity.VisualScripting;

public class BuildingUnderConstruction : Architecture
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
    /// 建設人數
    /// </summary>
    private uint buildingPopulate;

    #region prefab data

    /// <summary>
    /// 要求的數量
    /// (先以般材料為主，如果材料缺少，就根據需求量來判定能蓋幾趴)
    /// </summary>
    private List<VolumeAndCount> requestQuantity;

    /// <summary>
    /// 當前存貨數量
    /// </summary>
    private List<VolumeAndCount> inventoryQuantity;

    public override ArchitectureKind Kind => ArchitectureKind.None;

    public override byte Level => 0;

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
        //calcDateTime = mfunc.calcDateTime;
        StartCountDown().Forget();
    }

    public async UniTask StartCountDown()
    {
       // calcDateTime.SetRecudeValue = MainGameManager.Instance.aData.morale;
        await mfunc.calcDateTime.StartCalc((timeStr, bar) => 
        {
            displayTime.text = timeStr;
            loadingBarImg.fillAmount = bar;
            mfunc.calcDateTime.SetRecudeValue = MainGameManager.Instance.aData.morale;
        },
        mfunc.buildingComplete
        );
    }

    protected override void Dispose()
    {
        mfunc.calcDateTime?.StopCalc();
    }



    public struct BuildingUnderConstructionFunc
    {
        /// <summary>
        /// 建造完成後的回調
        /// </summary>
        public Action buildingComplete;
        /// <summary>
        /// 停止建造
        /// 返回土地為空，返回建材等
        /// </summary>
        public Action stopBuildCb;

        /// <summary>
        /// 最大建造時間
        /// </summary>
        public CalculateTime calcDateTime;

    }

    public void OnDestroy()
    {
        //建造失敗後的人口與材料返回
        mfunc.calcDateTime?.StopCalc();
    }

}
