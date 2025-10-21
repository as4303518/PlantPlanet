using PlantPlanet.Game;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static PlantPlanet.Game.ExtraAddition;
using static PlantPlanet.Game.ImproveArch;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 土地數據
    /// </summary>
    public class PieceLandData
    {
        #region param 參數類
        public PieceLand land;
        /// <summary>
        /// 土地種類(含顏色跟enum
        /// </summary>
        public TerrainKind landType;
        /// <summary>
        /// z軸角度
        /// </summary>
        public float angleToZ;
        /// <summary>
        /// 所屬的星球
        /// </summary>
        public PlanetData planetData;

        /// <summary>
        /// 弧度 45 36
        /// </summary>
        public float radian;
        /// <summary>
        /// 當前的建築
        /// </summary>
        public ArchitectureKind archKind;
        /// <summary>
        /// 建築的數據
        /// (主要紀錄建築的庫存
        /// </summary>
        public ArchitectureData archData;

        #endregion

        /// <summary>
        /// 獲得建築類型
        /// </summary>
        public ArchitectureType GetCurArchType => archKind.GetArchitectureType();
        /// <summary>
        /// 不適升級建造跟無的話 通常都是建築升級
        /// </summary>
        public bool isLevelUp => archKind != ArchitectureKind.None && archKind != ArchitectureKind.BuildingConstruction;

        /// <summary>
        /// 生成建築
        /// </summary>
        /// <param name="kind"></param>
        /// <param name="level"></param>
        /// <param name="tweenIn">是否讓建築加載動畫(如果是預設 則不用</param>
        /// <returns></returns>
        public ArchitectureData CreateArchitectureData(ArchitectureKind kind, byte level)
        {
            var type = kind.GetArchitectureType();
            ArchitectureData data = null;

            switch (type)
            {
                case ArchitectureType.Production:
                case ArchitectureType.Fabrication:

                    if (ArchitectureFixedData.SpecialProductionArchitecture.Contains(kind))
                    {
                        data = new FarmProductionArch.FarmProductionArchData()
                        {
                            Level = level,
                            Kind = kind,
                            LandData = this,
                        };
                    }
                    else
                    {
                        data = new ProductionArch.ProductionArchData()
                        {
                            Level = level,
                            Kind = kind,
                            LandData = this,
                        };
                    }

                    break;
                case ArchitectureType.Consume:
                    data = new ConsumeArch.ConsumeArchData()
                    {
                        Kind = kind,
                        Level = level,
                        LandData = this,
                    };
                    break;
                case ArchitectureType.ImproveProduct:
                case ArchitectureType.ImproveSpeed:
                case ArchitectureType.ImproveMorale:
                    data = new ImproveArchData()
                    {
                        Kind = kind,
                        Level = level,
                        LandData = this,
                    };

                    break;
                case ArchitectureType.Store:
                    data = new StoreArch.StoreArchData()
                    {
                        Kind = kind,
                        Level = level,
                        LandData = this,
                    };
                    break;
                case ArchitectureType.Decorate:
                    break;
                default:
                    Debug.Log("規格外的建築=>" + kind);
                    break;
            }
            archKind = kind;
            archData = data;
            Debug.Log("生成建築資料=>" + kind.ToString());
            return data;
        }

        /// <summary>
        /// 獲得當前建築的影響值
        /// 因為其他非當前星球的只需要拿全域
        /// </summary>
        public EffectAdditionValue[] GetCurArchEffectValue(bool justGlobal = false)
        {
            if (archKind == ArchitectureKind.None) return null;
            if (archKind.GetArchitectureType() switch
            {
                ArchitectureType.ImproveProduct => true,
                ArchitectureType.ImproveMorale => true,
                ArchitectureType.ImproveSpeed => true,
                _ => false
            })
                return !justGlobal ?
                    GetEffectValueArray(archKind, archData.Level) :
                    GetEffectValueArray(archKind, archData.Level).
                    Where(v => v.global == true).ToArray();
            else
                return null;
        }

        /// <summary>
        /// 獲得所有相應加成的數值
        /// 寫在這裡也可以方便預演(未蓋建築前先看數值)
        /// </summary>
        /// <returns></returns>
        public EffectAdditionValue[] GetEffectValueArray(ArchitectureKind kind, byte level)
        {
            var effects = kind.GetInfo().extraAdditions;
            //   var valueList = mFunc.GetEffectTotalValue(mFunc.Land, Kind, mFunc.level);
            var valueList = MainGameManager.Instance.GetEffectTotalValue(this, kind, level);

            EffectAdditionValue[] arr = new EffectAdditionValue[effects.Length];
            for (int i = 0; i < arr.Length; i++)
            {

                arr[i] = new EffectAdditionValue()
                {
                    global = effects[i].addStyle switch
                    {
                        additionStyle.Global => true,
                        additionStyle.GlobalLand => true,
                        additionStyle.GlobalArchType => true,
                        _ => false
                    },
                    addType = effects[i].addType,
                    value = valueList[i]
                };
            }

            return arr;
        }







    }//----class

}//------namespace