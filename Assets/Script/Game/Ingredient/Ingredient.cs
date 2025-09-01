using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 成分,材料總資料腳本
    /// </summary>
    public  static class Ingredient
    {
        public static IngredientFixedData[] IngredientDictionary = new IngredientFixedData[]
        {

        new IngredientFixedData( IngredientKind.Wood,1,""),
        new IngredientFixedData( IngredientKind.Board,1,""),
        new IngredientFixedData( IngredientKind.LaminateBoard,1, ""),
        new IngredientFixedData( IngredientKind.Soil,1, ""),
        new IngredientFixedData( IngredientKind.Wheat,1, ""),
        new IngredientFixedData( IngredientKind.Tomato,1, ""),
        new IngredientFixedData( IngredientKind.Rice,1, ""),
        new IngredientFixedData( IngredientKind.Milk,1, ""),
        new IngredientFixedData( IngredientKind.CottonTree,1, ""),
        new IngredientFixedData( IngredientKind.Stone,1, ""),
        new IngredientFixedData( IngredientKind.Slate,1, ""),
        new IngredientFixedData( IngredientKind.Copper,1, ""),
        new IngredientFixedData( IngredientKind.Mango,1, ""),
        new IngredientFixedData( IngredientKind.Pear,1, ""),
        new IngredientFixedData( IngredientKind.Egg,1, ""),
        new IngredientFixedData( IngredientKind.Iron,1, ""),
        new IngredientFixedData( IngredientKind.IronStrip,1, ""),
        new IngredientFixedData( IngredientKind.Diamond,1, ""),
        new IngredientFixedData( IngredientKind.IronPlate,1, ""),
        new IngredientFixedData( IngredientKind.Pig,1, ""),
        new IngredientFixedData( IngredientKind.Cow,1, ""),
        new IngredientFixedData( IngredientKind.Apple,1, ""),
        new IngredientFixedData( IngredientKind.StoneStrip,1, ""),
        new IngredientFixedData( IngredientKind.CopperStrip,1, ""),
        new IngredientFixedData( IngredientKind.Opticallenses,1,    ""),
        new IngredientFixedData( IngredientKind.Copperwire,1,""),
        new IngredientFixedData( IngredientKind.Sheep,1, ""),
        new IngredientFixedData( IngredientKind.Chicken,1, ""),
        new IngredientFixedData( IngredientKind.Duck,1, ""),
        };
        #region Public Func
        /// <summary>
        /// 查詢材料的詳細資訊(不可變的固定資料
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public static IngredientFixedData GetDcitionaryData(IngredientKind kind)
        {
            try
            {
                return IngredientDictionary.FirstOrDefault(res=>kind==res.kind);
            } 
            catch
            {
                Debug.Log("Not Register Ingredient=>" + kind.ToString());
                return default;
            }
        }

        #endregion

    }

    /// <summary>
    /// 材料的固定資料樣式
    /// </summary>
    public struct  IngredientFixedData
    {
        public IngredientKind kind;
        public uint level;
        public string description;

        public IngredientFixedData(IngredientKind _kind,uint _level ,string _description="")
        {
            kind = _kind;
            level = _level;
            description = _description;
        }

    }


    #region Ingredient Enum 
    /// <summary>
    /// 材料名稱 ex:Wood
    /// </summary>
    public enum IngredientKind
    {
        None,
        #region 原料與維加工
        /// <summary>
        /// 原木
        /// </summary>
        Wood,
        /// <summary>
        /// 木板
        /// </summary>
        Board,
        /// <summary>
        /// 強化木板
        /// </summary>
        LaminateBoard, 
        /// <summary>
        /// 土壤
        /// </summary>
        Soil,
        /// <summary>
        /// 水
        /// </summary>
        Water,
        /// <summary>
        /// 棉布
        /// </summary>
        Cotton,
        /// <summary>
        /// 棉花樹
        /// </summary>
        CottonTree,
        /// <summary>
        /// 原石
        /// </summary>
        Stone,
        /// <summary>
        /// 石板
        /// </summary>
        Slate,
        /// <summary>
        /// 石條
        /// </summary>
        StoneStrip,
        /// <summary>
        /// 銅
        /// </summary>
        Copper,
        /// <summary>
        /// 銅條
        /// </summary>
        CopperStrip,
        /// <summary>
        /// 鐵
        /// </summary>
        Iron,
        /// <summary>
        /// 鐵條
        /// </summary>
        IronStrip,
        /// <summary>
        /// 鑽石
        /// </summary>
        Diamond,
        #endregion
        #region 加工產品
        /// <summary>
        /// 鐵板
        /// </summary>
        IronPlate,
        /// <summary>
        /// 光學鏡片
        /// </summary>
        Opticallenses,
        /// <summary>
        /// 銅線
        /// </summary>
        Copperwire,
        #endregion
        #region 食材
        /// <summary>
        /// 小麥
        /// </summary>
        Wheat,
        /// <summary>
        /// 番茄
        /// </summary>
        Tomato,
        /// <summary>
        /// 米
        /// </summary>
        Rice,
        /// <summary>
        /// 蘋果
        /// </summary>
        Apple,
        /// <summary>
        /// 芒果
        /// </summary>
        Mango,
        /// <summary>
        /// 水梨
        /// </summary>
        Pear,
        /// <summary>
        /// 草莓
        /// </summary>
        Strawberry,
        /// <summary>
        /// 柳橙
        /// </summary>
        Orange,
        /// <summary>
        /// 蛋
        /// </summary>
        Egg,
        /// <summary>
        /// 牛奶
        /// </summary>
        Milk,
        /// <summary>
        /// 豬肉(基本食材，產的快)
        /// </summary>
        Pork,
        /// <summary>
        /// 牛肉(基本食材，產的快)
        /// </summary>
        Beef,
        /// <summary>
        /// 雞肉(完成後可另外算時間產雞蛋)
        /// </summary>
        ChickenMeat,
        /// <summary>
        /// 鴨肉(完成後可另外算時間產雞蛋)
        /// </summary>
        DuckMeat,
        /// <summary>
        /// 羊肉(完成後可另外算時間產雞蛋)
        /// </summary>
        Mutton,
        /// <summary>
        /// 豬(基本食材，產的快)
        /// </summary>
        Pig,
        /// <summary>
        /// 牛(完成後可另外算時間產牛奶，食物主要加士氣中量)
        /// </summary>
        Cow,
        /// <summary>
        /// 雞(完成後可另外算時間產雞蛋)
        /// </summary>
        Chicken,
        /// <summary>
        /// 鴨(主要高級食材，提升速度跟士氣大量)
        /// </summary>
        Duck,
        /// <summary>
        /// 羊(食物主要加士氣大量，部分建築，如水族館，需要魚)
        /// </summary>
        Sheep,
        /// <summary>
        /// 起司
        /// </summary>
        Cheese,

        #endregion

        #region 食物
        /// <summary>
        ///  蘋果派
        /// </summary>
        ApplePie,
        /// <summary>
        /// 牛排
        /// </summary>
        Steak,
        /// <summary>
        /// 煎蛋
        /// </summary>
        FriedEgg,
        /// <summary>
        /// 麵包
        /// </summary>
        Bread,
        /// <summary>
        /// 羊排
        /// </summary>
        LambChops,
        /// <summary>
        /// 蛋糕
        /// </summary>
        Cake,
        /// <summary>
        /// 起司蛋糕
        /// </summary>
        CheeseCake,
        /// <summary>
        /// 奶油蛋糕
        /// </summary>
        CreamCake,
        /// <summary>
        /// 水果拼盤
        /// </summary>
        FruitArrangement,
        /// <summary>
        /// 親子丼
        /// </summary>
        Oyakodon,
        /// <summary>
        /// 燒肉飯
        /// </summary>
        RoastPorkRice,
        /// <summary>
        /// 牛肉飯
        /// </summary>
        RoastBeefRice,
        /// <summary>
        /// 橙汁鴨胸
        /// </summary>
        DuckBreastwithOrangeSauce,
        /// <summary>
        /// 雞腿飯
        /// </summary>
        ChickenDrumstickRice,
        /// <summary>
        /// 排骨飯
        /// </summary>
        PorkRibsRice,
        /// <summary>
        /// 義大利麵
        /// </summary>
        Pasta,
        /// <summary>
        /// 湯麵
        /// </summary>
        NoodleSoup,
        /// <summary>
        /// 芒果冰
        /// </summary>
        MangoIce,
        /// <summary>
        /// 水梨冰
        /// </summary>
        StrawberryIce,

        #endregion
        #region 特殊功能道具
        /// <summary>
        /// 星軌巴士(帶居民逃生到其他星球)(消耗)
        /// </summary>
        StarTrackBus,
        /// <summary>
        /// 星軌飛船(讓居民可直接脫離危險)(消耗)
        /// </summary>
        StarTrackSpaceShip,
        /// <summary>
        /// 探測機(找到新的星球)(消耗)
        /// </summary>
        DetectionMachine
        #endregion
    }


    /*/// <summary>
    /// 材料種類 ex固體,液體
    /// </summary>
    public enum IngredientType
    {
        None,
        Soild,
        Liquid
    }*/
    #endregion
}//-- PlantPlanet.Game