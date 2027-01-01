using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 土地數據（純 Model，不持有 View 與 Singleton 參照）
    /// </summary>
    public class PieceLandData : ISaveableModel<PieceLandSaveData>
    {
        #region param 參數類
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
                        data = new FarmProductionArchData()
                        {
                            Level = level,
                            Kind = kind,
                            LandData = this,
                        };
                    }
                    else
                    {
                        data = new ProductionArchData()
                        {
                            Level = level,
                            Kind = kind,
                            LandData = this,
                        };
                    }

                    break;
                case ArchitectureType.Consume:
                    data = new ConsumeArchData()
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
                    data = new StoreArchData()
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

        public PieceLandSaveData ToSaveData()
        {
            var save = new PieceLandSaveData
            {
                landType = landType,
                angleToZ = angleToZ,
                radian = radian,
                archKind = archKind
            };

            if (archData != null)
            {
                var archSave = new ArchitectureSaveData
                {
                    kind = archData.Kind,
                    level = archData.Level
                };

                if (archData is FarmProductionArchData farmData && farmData.farmProductionArchDatas != null)
                {
                    for (int i = 0; i < farmData.farmProductionArchDatas.Count; i++)
                    {
                        if (farmData.farmProductionArchDatas[i] != null)
                            archSave.farmCells.Add(farmData.farmProductionArchDatas[i].ToSaveData());
                    }
                }

                if (archData is InventoryArchitectureData invData && invData.Inventory?.InventoryQuantity != null)
                {
                    foreach (var pair in invData.Inventory.InventoryQuantity)
                    {
                        archSave.storedIngredients.Add(new IngredientCountSaveData(pair.Key, pair.Value));
                    }
                }

                save.archSaveData = archSave;
            }

            return save;
        }

    }//----class

}//------namespace