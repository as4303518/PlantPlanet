using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using CsvConvert;


namespace PlantPlanet.Game { 
public static class ArchitectureFixedData 
{ 
    // Start is called before the first frame update
        /// <summary>
        /// 建築的詳細資訊
        /// </summary>
        public static Dictionary<ArchitectureKind,ArchitectureInfo> ArchitectureDictionary = new Dictionary<ArchitectureKind,ArchitectureInfo>();


        public static void CsvConvertToArchitectureDictionary()
        {
            var dic =ConvertOfCSV.GetConvertOfCsvToDictionary("");



        }



}

    #region 
    /// <summary>
    /// 每個建築sawmill (伐木場)
    /// </summary>
    public enum ArchitectureKind
    {
        Sawmill,//伐木場
        TreePlantFarm,//植樹場
        Quarry,//採石場
        Housing,//民房

    }

    /// <summary>
    /// 建築類型
    /// </summary>
    public enum ArchitectureType
    { 
        Production,//生產
        Fabrication,//製造
        SpecialFunc,//特殊功能
        Decorate,//裝飾
    
    }

    #endregion

    [Serializable]
    /// <summary>
    /// 存取所有建築可變資訊(等級
    /// ArchitectureFixedData裡的是初始資料,SaveData裡的是玩家的資料
    /// </summary>
    public class ArchitectureInfo
    {
        /// <summary>
        /// 建築類型
        /// </summary>
        public ArchitectureType archType;
        /// <summary>
        /// 建造條件
        /// </summary>
        public List<string> buildCondition = new List<string>();

        /// <summary>
        /// 獲得的材料
        /// 建築成功後
        /// </summary>
        public List<string> getIngredient=new List<string>();


        /// <summary>
        /// 對於建築的說明
        /// </summary>
        public string description;

        //建築做成prefab(每個房子有細節要做微調

        //建造時間
        //所需消耗的材料
        //圖檔路徑?
        //解鎖的條件 等級?材料?任務進度?
        //建築等級


    }
    /// <summary>
    /// 所需要建造的基本條件
    /// </summary>
    /// 
    [Serializable]
    public class ArchitectureUnLockCondition<T> where T : Enum
    {
        /// <summary>
        /// 消耗的材料
        /// </summary>
        public T condition;

        /// <summary>
        /// 數量S
        /// </summary>
        public int count;
    }

    /// <summary>
    /// 建築的限制條件(可能會用在公用的建築上?
    /// </summary>
    public enum LimitCondition
    {
        Level,
    }
    /// <summary>
    /// 建築功能類型
    /// </summary>
    public enum ArchitectureFuncType
    {
        /// <summary>
        /// 消耗(消耗素材生成素材
        /// </summary>
        Consume,
        ValueAdd,

    }


}