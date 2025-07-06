using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 成分,材料總資料腳本
    /// </summary>
    public  static class Ingredient
    {
        public static Dictionary<IngredientKind, IngredientFixedData> IngredientDictionary = new Dictionary<IngredientKind, IngredientFixedData>() 
        {
                   {IngredientKind.Wood,new IngredientFixedData( IngredientType.Soild,"Ingredient_001" )},
                   {IngredientKind.Cotton,new IngredientFixedData( IngredientType.Soild,"Ingredient_002" )},
                   {IngredientKind.Copper,new IngredientFixedData( IngredientType.Soild,"Ingredient_003" )},
                   {IngredientKind.Stone,new IngredientFixedData( IngredientType.Soild,"Ingredient_004" )},
                   {IngredientKind.Water,new IngredientFixedData( IngredientType.Soild,"Ingredient_005" )}
        };
        #region Public Func
        /// <summary>
        /// 查詢材料的詳細資訊(不可變的固定資料
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static IngredientFixedData GetDcitionaryData(IngredientKind name)
        {
            try
            {
                return IngredientDictionary[name];
            } 
            catch
            {
                Debug.Log("Not Register Ingredient=>" + name.ToString());
                return null;
            }
        }
        /// <summary>
        /// 查詢材料是類型狀態
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static IngredientType GetIngredientType(IngredientKind name)
        {
            try
            {
                return IngredientDictionary[name].type;
            }
            catch
            {
                Debug.Log("Not Register Ingredient=>" + name.ToString());
                return IngredientType.None;
            }
        }

        #endregion

    }

    /// <summary>
    /// 材料的固定資料樣式
    /// </summary>
    public sealed class IngredientFixedData
    {
        public IngredientType type;
        public string description;

        public IngredientFixedData(IngredientType _type, string _description)
        {
            type = _type;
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
        #region 食物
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
        /// 蛋
        /// </summary>
        Egg,
        /// <summary>
        /// 牛奶
        /// </summary>
        Milk,
        /// <summary>
        /// 豬(基本食材，產的快)
        /// </summary>
        Pork,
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
        /// 魚(食物主要加士氣大量，部分建築，如水族館，需要魚)
        /// </summary>
        Sheep,

        #endregion
    }

    /// <summary>
    /// 材料種類 ex固體,液體
    /// </summary>
    public enum IngredientType
    {
        None,
        Soild,
        Liquid
    }
    #endregion
}//-- PlantPlanet.Game