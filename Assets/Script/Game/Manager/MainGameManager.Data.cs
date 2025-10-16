using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static PlantPlanet.Game.ImproveArch;
namespace PlantPlanet.Game
{
    /// <summary>
    /// 用來進行資料轉換的MainGameManager腳本
    /// </summary>
    public partial class MainGameManager
    {


        #region data

        public int MaxPopulation => 32;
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
        /// 刷新當前的影響值
        /// </summary>
        public void RefreshEffectValue() 
        {
            Dictionary<ArchitectureType, float[]>dic= GetEffectValueDictionary();


            foreach (var dicPair in dic)
            {
                var value = dicPair.Value.Sum();
                switch (dicPair.Key) 
                {
                    case ArchitectureType.ImproveMorale:
                        aData.morale = aData.initMorale+value;
                        break;
                    case ArchitectureType.ImproveProduct:
                        aData.product = aData.initProduct + value;
                        break;
                    case ArchitectureType.ImproveSpeed:
                        aData.speed = aData.initSpeed+ value;
                        break;
                }
            }

            Debug.Log("已成功刷新影響值");

        }

        /// <summary>
        /// 獲得影響值的dictionary數據
        /// 0是全域，1是區域(當前星球)
        /// 後面在面板顯示全域跟區域個別加的值時可以調用
        /// </summary>
        /// <returns></returns>
        private Dictionary<ArchitectureType, float[]> GetEffectValueDictionary() 
        {

            Dictionary<ArchitectureType, float[]> dic = new Dictionary<ArchitectureType, float[]>() 
            {
                { ArchitectureType.ImproveMorale,new float[2] },
                { ArchitectureType.ImproveProduct,new float[2] },
                { ArchitectureType.ImproveSpeed,new float[2] },
            };

            List<EffectAdditionValue> list = GetEffectValueOfAll(curPlanet.aData);

            for (int i = 0; i<list.Count; i++) 
            { 
                var eav=list[i];
                dic[eav.addType][eav.global ? 0 : 1] += eav.value;
            }

            return dic;
        }


        /// <summary>
        /// 獲得所有影響值
        /// (含不同星球的全域點
        /// </summary>
        /// <returns></returns>
        private List<EffectAdditionValue> GetEffectValueOfAll(PlanetData planetData) 
        {

            List<EffectAdditionValue> list = new List<EffectAdditionValue>();
            for (int i = 0; i < planetData.Size; i++)//當前星球
            {
                var piece = planetData.landDataList[i];
                if (piece.GetCurArchEffectValue() != null)
                    list.AddRange(piece.GetCurArchEffectValue().ToList());
            }
            //所有星球統計
            for (int i = 0; i < planetDataList.Count; i++)
            {
                var planet = planetDataList[i];
                if (planet.num == planetData.num) continue;
                for (int a = 0; a < planet.Size; a++) 
                {
                    var piece = planet.landDataList[i];
                    if (piece.GetCurArchEffectValue() != null)
                    list.AddRange(piece.GetCurArchEffectValue(true).ToList());
                }
            }
            return list;
        }


        /// <summary>
        /// 獲得該土地建築的實際加成值
        /// </summary>
        /// <param name="planet"></param>
        /// <param name="kind"></param>
        /// <param name="level"></param>
        /// <returns></returns>
        public List<float> GetEffectTotalValue(PieceLandData land, ArchitectureKind kind, byte level)
        {

            bool judge = kind.GetArchitectureType() switch
            {
                 ArchitectureType.ImproveMorale=>true,
                  ArchitectureType.ImproveProduct=>true,
                   ArchitectureType.ImproveSpeed=>true,
                   _=>false
            };

            Debug.Log("建築=>" + kind + "類型" + kind.GetArchitectureType() + "結果=>" + judge);
            if(!judge)return null;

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
                    totals.Add( extra.addStyle switch
                    {
                        ExtraAddition.additionStyle.CurrentPlanetArchType => effectValue * GetSpecityArchitectureTypeCount(extra.conditionArchTypeArr),
                        ExtraAddition.additionStyle.GlobalArchType => effectValue * GetSpecityArchitectureTypeCount(extra.conditionArchTypeArr, true),
                        ExtraAddition.additionStyle.CurrentPlanetLand => effectValue * GetSpecityTerrainTypeCount(extra.conditionTerrainKindArr),
                        ExtraAddition.additionStyle.GlobalLand => effectValue * GetSpecityTerrainTypeCount(extra.conditionTerrainKindArr, true),
                        _ => effectValue
                    });
                }
                else 
                {
                    totals.Add(0);
                }
            }

            return totals;
        }

        /// <summary>
        /// 判斷條件是否通過
        /// </summary>
        /// <param name="land"></param>
        /// <param name="extra"></param>
        /// <returns></returns>
        private bool ExtraAdditionPass(PieceLandData land,ExtraAddition extra) 
        {

            bool isArchType = extra.conditionArchTypeArr != null && extra.conditionArchTypeArr.Length > 0;
            bool result =extra.condition switch 
            {
                ExtraAddition.additionCondition.CurrentPlanet=> isArchType ? GetSpecityArchitectureTypeCount(extra.conditionArchTypeArr)>0 : GetSpecityTerrainTypeCount(extra.conditionTerrainKindArr) > 0,
                 ExtraAddition.additionCondition.Global => isArchType ? GetSpecityArchitectureTypeCount(extra.conditionArchTypeArr,true) > 0 : GetSpecityTerrainTypeCount(extra.conditionTerrainKindArr,true) > 0,
                 ExtraAddition.additionCondition.Present=>isArchType?extra.conditionArchTypeArr.Contains(land.GetCurArchType):extra.conditionTerrainKindArr.Contains(land.landType),

                  ExtraAddition.additionCondition.Left=>isArchType?
                  extra.conditionArchTypeArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.angleToZ,land.angleToZ+land.radian).GetCurArchType):
                  extra.conditionTerrainKindArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.angleToZ, land.angleToZ + land.radian).landType),

                ExtraAddition.additionCondition.Right => isArchType ?
                  extra.conditionArchTypeArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.angleToZ, land.angleToZ - land.radian).GetCurArchType) :
                  extra.conditionTerrainKindArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.angleToZ, land.angleToZ - land.radian).landType),

                ExtraAddition.additionCondition.BothSides => isArchType ?
                extra.conditionArchTypeArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.angleToZ, land.angleToZ - land.radian).GetCurArchType)&&
                extra.conditionArchTypeArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.angleToZ, land.angleToZ + land.radian).GetCurArchType) :
                extra.conditionTerrainKindArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.angleToZ, land.angleToZ - land.radian).landType)&&
                extra.conditionTerrainKindArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.angleToZ, land.angleToZ + land.radian).landType),

                ExtraAddition.additionCondition.BothSidesOfOne=> isArchType ?
                extra.conditionArchTypeArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.angleToZ, land.angleToZ - land.radian).GetCurArchType) ||
                extra.conditionArchTypeArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.angleToZ, land.angleToZ + land.radian).GetCurArchType) :
                extra.conditionTerrainKindArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.angleToZ, land.angleToZ - land.radian).landType) ||
                extra.conditionTerrainKindArr.Contains(PlanetDataCalc.GetPieceLandOfAngle(land.angleToZ, land.angleToZ + land.radian).landType),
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
                for (int i = 0; i < planetDataList.Count; i++)
                {
                    var planet = planetDataList[i];
                    for (int a = 0; a < planet.landDataList.Count; a++)
                        if (types.Contains(planet.landDataList[a].GetCurArchType))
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
                for (int i = 0; i < planetDataList.Count; i++)
                {
                    var datas = planetDataList[i];
                    for (int a = 0; a < datas.landDataList.Count; a++)
                        if (types.Contains(datas.landDataList[a].landType))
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
                initMorale=5f,
                initProduct = 1,
                initSpeed = 1,
                morale = 5f,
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
            canAddpopulation = true,
             initPopulation=3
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
        /// 可建造的建築
        /// </summary>
        public List<ArchitectureKind> canBuildingArchitecture;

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
