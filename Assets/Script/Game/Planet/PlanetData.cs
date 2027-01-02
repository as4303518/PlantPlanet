using PlantPlanet.Game;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static PlantPlanet.Game.Planet;


namespace PlantPlanet.Game
{
    /// <summary>
    /// 星期數據
    /// </summary>
    public class PlanetData : ISaveableModel<PlanetSaveData>
    {
        /// <summary>
        /// 星球編號 方便運算辨識
        /// </summary>
        public uint num;
        /// <summary>
        /// 土地數據
        /// </summary>
        public List<PieceLandData> landDataList;

        /// <summary>
        /// 顯示有幾塊土地
        /// </summary>
        private PlanetSize size;

        /// <summary>
        /// 星球的土地面積(有幾塊土地
        /// </summary>
        public int Size => (int)size;
        /// <summary>
        /// 當前弧度
        /// </summary>
        public int Radian => 360 / Size;

        /// <summary>
        /// 指定生成
        /// </summary>
        /// <param name="_num"></param>
        /// <param name="_size"></param>
        /// <param name="_landDataList"></param>
        public PlanetData(uint _num, PlanetSize _size, List<PieceLandData> _landDataList)
        {
            num = _num;
            size = _size;
            landDataList = _landDataList;
        }
        /// <summary>
        /// 隨機生成(指定地形)
        /// </summary>
        /// <param name="_num"></param>
        /// <param name="_size"></param>
        /// <param name="terrains"></param>
        public PlanetData(uint _num, PlanetSize _size, params TerrainKind[] terrains)
        {
            num = _num;
            size = _size;
            landDataList = CreatePlanetData(terrains);
        }

        /// <summary>
        /// 隨機生成星球數據(指定地形)
        /// </summary>
        private List<PieceLandData> CreatePlanetData(params TerrainKind[] terrains)
        {
            List<PieceLandData> datas = new List<PieceLandData>();

            for (int i = 0; i < (int)size; i++)
            {
                var ran = Random.Range(0, terrains.Length);
                var terrainKind = terrains[ran];

                datas.Add(new PieceLandData()
                {
                    planetData = this,
                    angleToZ = i * Radian,
                    landType = terrainKind,
                    radian = Radian,
                     
                });
            }

            FakeData(datas[0]);

            return datas;
        }
        /// <summary>
        /// 作假資料
        /// </summary>
        /// <param name="data"></param>
        private void FakeData(PieceLandData data) 
        {
            data.archKind = PlantPlanet.StaticData.StaticDataStageBuildingIds.House;

            data.archData = new StoreArchData() 
            {
             LandData= data,
             Kind = PlantPlanet.StaticData.StaticDataStageBuildingIds.House,
             Level = 1
            };
        }

        public PlanetSaveData ToSaveData()
        {
            var save = new PlanetSaveData
            {
                num = num,
                size = size,
                lands = new List<PieceLandSaveData>(landDataList != null ? landDataList.Count : 0)
            };

            if (landDataList != null)
            {
                for (int i = 0; i < landDataList.Count; i++)
                {
                    if (landDataList[i] != null)
                        save.lands.Add(landDataList[i].ToSaveData());
                }
            }

            return save;
        }






    }//-----------class
}//-----------namespace