using System;
using System.Collections.Generic;
using System.Linq;
using PlantPlanet.StaticData;
using UnityEngine;
namespace PlantPlanet.Game
{
    /// <summary>
    /// 用來進行資料轉換的MainGameManager腳本
    /// </summary>
    public partial class MainGameManager
    {


        #region data

        public int MaxPopulation => StaticDataStageQuery.GetMaxStagePopulation();
        /// <summary>
        /// 遊戲執行所需參數
        /// </summary>
        private MainGameExecuteParam param = new MainGameExecuteParam();

        /// <summary>
        /// 遊戲執行所需參數
        /// </summary>
        public MainGameExecuteParam Param { get { return param; } }


        public static float Product=>Instance.aData.product;

        public static float Morale => Instance.aData.morale;

        public static float Speed => Instance.aData.speed;

        /// <summary>
        /// 玩家遊戲內相關數值
        /// </summary>
        public GameData aData = new GameData();

        #endregion

        /// <summary>
        /// 刷新當前的影響值（公式計算委派給純 C# EffectCalculator）
        /// </summary>
        public void RefreshEffectValue()
        {
            if (curPlanet == null) return;

            Dictionary<ArchitectureType, float[]> dic = EffectCalculator.CalculateEffectTotals(curPlanet.aData, planetDataList);

            foreach (var dicPair in dic)
            {
                var value = dicPair.Value.Sum();
                switch (dicPair.Key)
                {
                    case ArchitectureType.ImproveMorale:
                        aData.morale = aData.initMorale + value;
                        break;
                    case ArchitectureType.ImproveProduct:
                        aData.product = aData.initProduct + value;
                        break;
                    case ArchitectureType.ImproveSpeed:
                        aData.speed = aData.initSpeed + value;
                        break;
                }
            }

            Debug.Log("已成功刷新影響值");
        }

        /// <summary>
        /// 獲得該土地建築的實際加成值（轉發至 EffectCalculator）
        /// </summary>
        public List<float> GetEffectTotalValue(PieceLandData land, string buildingId, byte level)
        {
            return EffectCalculator.GetEffectTotalValue(land, buildingId, level, curPlanet?.aData, planetDataList);
        }

        /// <summary>
        /// 假傳入參數（已移除舊版 StoreHouse，改採新版靜態資料建築 ID）
        /// </summary>
        private void FakeParamData()
        {

            aData = new GameData()
            {
                architectureBuildingPercent = 0,
                initMorale=5f,
                initProduct = 1,
                initSpeed = 1,
                morale = 5f,
                product = 1,
                speed = 1
            };

            param = new MainGameExecuteParam()
            {
                canBuildingArchitecture = new List<string>()
                {
                    StaticDataStageBuildingIds.Sawmill,
                    StaticDataStageBuildingIds.Quarry,
                    StaticDataStageBuildingIds.Field,
                    StaticDataStageBuildingIds.TreePlantFarm,
                    StaticDataStageBuildingIds.SynthesisTable,
                    StaticDataStageBuildingIds.DanceHall,
                    StaticDataStageBuildingIds.Kitchen,
                    StaticDataStageBuildingIds.AmusementPark,
                    StaticDataStageBuildingIds.Nightclub,
                    StaticDataStageBuildingIds.DrillingMachine,
                    StaticDataStageBuildingIds.CultureRoom,
                    StaticDataStageBuildingIds.FishHouse,
                },
                canAddpopulation = true,
                initPopulation = 3
            };
             
        }
    }

    [Serializable]
    /// <summary>
    /// 遊戲執行數據(紀錄  士氣，速度  等數值)
    /// </summary>
    public struct GameData
    {
        /// <summary>
        /// 人口
        /// </summary>
        public int population;


        /// <summary>
        /// 士氣初始值
        /// </summary>
        public float initMorale;
        /// <summary>
        /// 產能初始值
        /// </summary>
        public float initProduct;
        /// <summary>
        /// 速度初始值
        /// </summary>
        public float initSpeed;



        /// <summary>
        /// 士氣，角色休息(搬運量)
        /// </summary>
        public float morale;

        /// <summary>
        /// 產能(生產速度)
        /// </summary>
        public float product;

        /// <summary>
        /// 走路速度(顯示在遊戲裡給玩家看得)
        /// </summary>
        public float speed;

        /// <summary>
        /// 建造完成度預設完成趴數 (1-architectureBuildingPercent)
        /// 0~1
        /// </summary>
        public float architectureBuildingPercent;



        public GameData(int _population,  float _initMorale = 1, float _initProduct = 1, float _initSpeed = 1, float _architectureBuildingPercent = 1)
        {

            population = _population;
            initMorale = _initMorale;
            initProduct = _initProduct;
            initSpeed = _initSpeed;
            morale = _initMorale;
            product = _initProduct;
            speed = _initSpeed;
            architectureBuildingPercent = _architectureBuildingPercent;
        }


    }

    /// <summary>
    /// 遊戲執行所需的參數
    /// </summary>
    public struct MainGameExecuteParam
    {
        /// <summary>
        /// 可建造的建築字串 ID 清單
        /// </summary>
        public List<string> canBuildingArchitecture;

        /// <summary>
        /// 不同關卡給的初始人數不同
        /// </summary>
        public int initPopulation;
        /// <summary>
        /// 可以增加人口
        /// 部分關卡不行
        /// </summary>
        public bool canAddpopulation;

    }

    /// <summary>
    /// 遊戲模式
    /// </summary>
    public enum GameMode
    {
        /// <summary>
        /// 沒有
        /// </summary>
        None,
        /// <summary>
        /// 家園星球
        /// </summary>
        HomeLand,
        /// <summary>
        /// 任務模式
        /// </summary>
        Task,
        /// <summary>
        /// 居民(造訪其他任務星球)
        /// </summary>
        Reside
    }
}//----------- PlantPlanet.Game
