using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace PlantPlanet.Game
{
    /// <summary>
    /// 用來進行資料轉換的MainGameManager腳本
    /// </summary>
    public partial class MainGameManager
    {
        /// <summary>
        /// 遊戲執行所需參數
        /// </summary>
        private MainGameExecuteParam param = new MainGameExecuteParam();

        /// <summary>
        /// 遊戲執行所需參數
        /// </summary>
        public MainGameExecuteParam Param { get { return param; } }


        /// <summary>
        /// 玩家遊戲內相關數值
        /// </summary>
        public GameData aData = new GameData();





        /// <summary>
        /// 獲得該土地建築的實際加成值
        /// </summary>
        /// <param name="planet"></param>
        /// <param name="kind"></param>
        /// <param name="level"></param>
        /// <returns></returns>
        private List<float> GetEffectTotalValue(PieceLand land, ArchitectureKind kind, byte level)
        {
            if (kind.GetArchitectureType() != ArchitectureType.ImproveMorale
                && kind.GetArchitectureType() != ArchitectureType.ImproveProduct
                && kind.GetArchitectureType() != ArchitectureType.ImproveSpeed)
                return null;

            List<float> totals = new List<float>();

            //這裡還需要精算條件有沒有過

            var extraList = kind.GetInfo().extraAdditions;
            var effectAdditionList = kind.GetArchitectureEffectTotalFormLevelOfKind(level);

            for (int i = 0; i < extraList.Length; i++)
            {
                var extra = extraList[i];
                var effectValue = effectAdditionList[i];
                if (ExtraAdditionPass(land, extra)) 
                {
                    Debug.Log("提升型建築通過條件");
                    totals.Add(extra.addStyle switch
                    {
                        ExtraAddition.additionStyle.CurrentPlanetArchType => effectValue * GetSpecityArchitectureTypeCount(extra.conditionArchTypeArr),
                        ExtraAddition.additionStyle.GlobalArchType=>effectValue*GetSpecityArchitectureTypeCount(extra.conditionArchTypeArr,true),
                        ExtraAddition.additionStyle.CurrentPlanetLand => effectValue * GetSpecityTerrainTypeCount(extra.conditionTerrainKindArr),
                        ExtraAddition.additionStyle.GlobalLand => effectValue * GetSpecityTerrainTypeCount(extra.conditionTerrainKindArr,true),
                        _ => effectValue
                    });
                }
            }

            //  var tarLand = PlanetDataCalc.GetPieceLandOfAngle(land.anglePosition, 0);




            return null;
        }

        /// <summary>
        /// 判斷條件是否通過
        /// </summary>
        /// <param name="land"></param>
        /// <param name="extra"></param>
        /// <returns></returns>
        private bool ExtraAdditionPass(PieceLand land,ExtraAddition extra) 
        {

            bool isArchType = extra.conditionArchTypeArr != null && extra.conditionArchTypeArr.Length > 0;
            bool result =extra.condition switch 
            {
                ExtraAddition.additionCondition.CurrentPlanet=> isArchType ? GetSpecityArchitectureTypeCount(extra.conditionArchTypeArr)>0 : GetSpecityTerrainTypeCount(extra.conditionTerrainKindArr) > 0,
                 ExtraAddition.additionCondition.Global => isArchType ? GetSpecityArchitectureTypeCount(extra.conditionArchTypeArr,true) > 0 : GetSpecityTerrainTypeCount(extra.conditionTerrainKindArr,true) > 0,
                 ExtraAddition.additionCondition.Present=>isArchType?extra.conditionArchTypeArr.Contains(land.GetCurArchType):extra.conditionTerrainKindArr.Contains(land.landType),

                  ExtraAddition.additionCondition.Left=>isArchType?
                  extra.conditionArchTypeArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.anglePosition,land.anglePosition+land.GetRadian).GetCurArchType):
                  extra.conditionTerrainKindArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.anglePosition, land.anglePosition + land.GetRadian).landType),

                ExtraAddition.additionCondition.Right => isArchType ?
                  extra.conditionArchTypeArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.anglePosition, land.anglePosition - land.GetRadian).GetCurArchType) :
                  extra.conditionTerrainKindArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.anglePosition, land.anglePosition - land.GetRadian).landType),

                ExtraAddition.additionCondition.BothSides => isArchType ?
                extra.conditionArchTypeArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.anglePosition, land.anglePosition - land.GetRadian).GetCurArchType)&&
                extra.conditionArchTypeArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.anglePosition, land.anglePosition + land.GetRadian).GetCurArchType) :
                extra.conditionTerrainKindArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.anglePosition, land.anglePosition - land.GetRadian).landType)&&
                extra.conditionTerrainKindArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.anglePosition, land.anglePosition + land.GetRadian).landType),

                ExtraAddition.additionCondition.BothSidesOfOne=> isArchType ?
                extra.conditionArchTypeArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.anglePosition, land.anglePosition - land.GetRadian).GetCurArchType) ||
                extra.conditionArchTypeArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.anglePosition, land.anglePosition + land.GetRadian).GetCurArchType) :
                extra.conditionTerrainKindArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.anglePosition, land.anglePosition - land.GetRadian).landType) ||
                extra.conditionTerrainKindArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.anglePosition, land.anglePosition + land.GetRadian).landType),
                _ =>true
            };
            

            return result;
        }


        /// <summary>
        /// 根據需求獲得對應的建築類型數量
        /// </summary>
        /// <param name="types"></param>
        /// <param name="global"></param>
        /// <returns></returns>
        private int GetSpecityArchitectureTypeCount(ArchitectureType[] types, bool global=false)
        {
            int total = 0;

            if (global)
                for (int i = 0; i < planetList.Count; i++)
                {
                    var planet = planetList[i];
                    for (int a = 0; a < planet.pieceLIst.Count; a++)
                        if (types.Contains(planet.pieceLIst[a].GetCurArchType))
                            total++;
                }
            else
                for (int a = 0; a < curPlanet.pieceLIst.Count; a++)
                    if (types.Contains(curPlanet.pieceLIst[a].GetCurArchType))
                        total++;

            return total;
        }
        /// <summary>
        /// 根據需求獲得對應的地形類型數量
        /// </summary>
        /// <param name="types"></param>
        /// <param name="global"></param>
        /// <returns></returns>
       private int GetSpecityTerrainTypeCount(TerrainKind[] types, bool global=false)
        {
            int total = 0;

            if (global)
                for (int i = 0; i < planetList.Count; i++)
                {
                    var planet = planetList[i];
                    for (int a = 0; a < planet.pieceLIst.Count; a++)
                        if (types.Contains(planet.pieceLIst[a].landType))
                            total++;
                }
            else
                for (int a = 0; a < curPlanet.pieceLIst.Count; a++)
                    if (types.Contains(curPlanet.pieceLIst[a].landType))
                        total++;

            return total;
        }

        /// <summary>
        /// 假傳入參數
        /// </summary>
        private void FakeParamData()
        {

            aData = new GameData()
            {
                architectureBuildingPercent = 0,
                morale = 1f,
                product = 1,
                speed = 1
            };

            param = new MainGameExecuteParam()
            {
                canBuildingArchitecture = new List<ArchitectureKind>()
          {
           ArchitectureKind.Sawmill,
           ArchitectureKind.Quarry,
           ArchitectureKind.StoreHouse,
           ArchitectureKind.Field,
            ArchitectureKind.TreePlantFarm,
           ArchitectureKind.SynthesisTable,
           ArchitectureKind.DanceHall,
           ArchitectureKind.Kitchen,
           ArchitectureKind.AmusementPark,
           ArchitectureKind.Nightclub
          },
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
        public uint population;

        /// <summary>
        /// 士氣
        /// </summary>
        public float morale;
        /// <summary>
        /// 產能
        /// </summary>
        public float product;
        /// <summary>
        /// 速度
        /// </summary>
        public float speed;

        /// <summary>
        /// 建造完成度預設完成趴數 (1-architectureBuildingPercent)
        /// 0~1
        /// </summary>
        public float architectureBuildingPercent;



        public GameData(uint _population, float _morale = 1, float _product = 1, float _speed = 1, float _architectureBuildingPercent = 1)
        {
            population = _population;
            morale = _morale;
            product = _product;
            speed = _speed;
            architectureBuildingPercent = _architectureBuildingPercent;
        }


    }

    /// <summary>
    /// 遊戲執行所需的參數
    /// </summary>
    public struct MainGameExecuteParam
    {
        /// <summary>
        /// 可建造的建築
        /// </summary>
        public List<ArchitectureKind> canBuildingArchitecture;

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
