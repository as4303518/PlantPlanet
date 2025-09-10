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
    public static class Ingredient
    {
        public static Dictionary<IngredientKind, IngredientFixedData> IngredientDictionary = new Dictionary<IngredientKind, IngredientFixedData>()
        {

         { IngredientKind.Apple, new IngredientFixedData(IngredientKind.Apple, 1, "") },
        { IngredientKind.Board, new IngredientFixedData(IngredientKind.Board, 1, "") },
        { IngredientKind.Chicken, new IngredientFixedData(IngredientKind.Chicken, 1, "",
            new ByProductIngredientFixedData()
            {
             mainIngredient=IngredientKind.ChickenMeat,
             time=2,
              kinds=new ByProductIngredientFixedData.ByProductRate[]
              {

              new ByProductIngredientFixedData.ByProductRate
              {
                   
                   kind= IngredientKind.Egg,
                   rate=75
              },

              new ByProductIngredientFixedData.ByProductRate
              {
                   kind= IngredientKind.RottenEgg,
                   rate=10
              },

              new ByProductIngredientFixedData.ByProductRate
              {
                   kind= IngredientKind.CopperEgg,
                   rate=7
              },

              new ByProductIngredientFixedData.ByProductRate
              {
                   kind= IngredientKind.SilverEgg,
                   rate=5
              },

              new ByProductIngredientFixedData.ByProductRate
              {
                   kind= IngredientKind.GoldEgg,
                   rate=3
              },
              }
            })},
        { IngredientKind.Copper, new IngredientFixedData(IngredientKind.Copper, 1, "") },
        { IngredientKind.CottonTree, new IngredientFixedData(IngredientKind.CottonTree, 1, "") },
        { IngredientKind.Cow, new IngredientFixedData(IngredientKind.Cow, 1, "") },
        { IngredientKind.Copperwire, new IngredientFixedData(IngredientKind.Copperwire, 1, "") },
        { IngredientKind.CopperStrip, new IngredientFixedData(IngredientKind.CopperStrip, 1, "") },
        { IngredientKind.Diamond, new IngredientFixedData(IngredientKind.Diamond, 1, "") },
        { IngredientKind.Duck, new IngredientFixedData(IngredientKind.Duck, 1, "") },
        { IngredientKind.Egg, new IngredientFixedData(IngredientKind.Egg, 1, "") },
         { IngredientKind.CopperEgg, new IngredientFixedData(IngredientKind.Egg, 1, "") },
         { IngredientKind.SilverEgg, new IngredientFixedData(IngredientKind.Egg, 1, "") },
          { IngredientKind.GoldEgg, new IngredientFixedData(IngredientKind.Egg, 1, "") },
          { IngredientKind.RottenEgg, new IngredientFixedData(IngredientKind.Egg, 1, "") },
        { IngredientKind.Pear, new IngredientFixedData(IngredientKind.Pear, 1, "") },
        { IngredientKind.Iron, new IngredientFixedData(IngredientKind.Iron, 1, "") },
        { IngredientKind.IronStrip, new IngredientFixedData(IngredientKind.IronStrip, 1, "") },
        { IngredientKind.IronPlate, new IngredientFixedData(IngredientKind.IronPlate, 1, "") },
         { IngredientKind.LaminateBoard, new IngredientFixedData(IngredientKind.LaminateBoard, 1, "") },
         { IngredientKind.Milk, new IngredientFixedData(IngredientKind.Milk, 1, "") },
         { IngredientKind.Mango, new IngredientFixedData(IngredientKind.Mango, 1, "") },
         { IngredientKind.Opticallenses, new IngredientFixedData(IngredientKind.Opticallenses, 1, "") },
        { IngredientKind.Pig, new IngredientFixedData(IngredientKind.Pig, 1, "") },
         { IngredientKind.Rice, new IngredientFixedData(IngredientKind.Rice, 1, "") },
         { IngredientKind.Soil, new IngredientFixedData(IngredientKind.Soil, 1, "") },
         { IngredientKind.Stone, new IngredientFixedData(IngredientKind.Stone, 1, "") },
        { IngredientKind.Slate, new IngredientFixedData(IngredientKind.Slate, 1, "") },
        { IngredientKind.StoneStrip, new IngredientFixedData(IngredientKind.StoneStrip, 1, "") },
        { IngredientKind.Sheep, new IngredientFixedData(IngredientKind.Sheep, 1, "") },
        { IngredientKind.Tomato, new IngredientFixedData(IngredientKind.Tomato, 1, "") },
        { IngredientKind.Wheat, new IngredientFixedData(IngredientKind.Wheat, 1, "") },
        {  IngredientKind.Wood,new IngredientFixedData( IngredientKind.Wood,1,"") },




        };
        #region Public Func
        /// <summary>
        /// 查詢材料的詳細資訊(不可變的固定資料
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public static IngredientFixedData GetDcitionaryData(this IngredientKind kind)
        {
            try
            {
                return IngredientDictionary[kind];
            }
            catch
            {
                Debug.Log("Not Register Ingredient=>" + kind.ToString());
                return default;
            }
        }

        /// <summary>
        /// 檢查該產品副產品的資訊
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public static bool CheckIngredientIsHaveByProduction(this IngredientKind kind)
        {
            if(IngredientDictionary.ContainsKey(kind))
            return IngredientDictionary[kind].byProduction.kinds!=null;
            else return false;
        }
        /// <summary>
        /// 檢查該產品副產品的資訊
        /// 沒有則在kind 回傳none
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public static ByProductIngredientFixedData GetIngredientByProductionInfo(this IngredientKind kind)
        {
            return IngredientDictionary[kind].byProduction;
        }

        /// <summary>
        /// 獲得副產品
        /// 自動根據該產品來決定生成的副產品
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public static IngredientKind GetByProduction(this IngredientKind kind)
        {
            if (kind.CheckIngredientIsHaveByProduction()) 
            {
                IngredientKind tarIngred = IngredientKind.None;
                var info = kind.GetIngredientByProductionInfo();
                var rangeNum=UnityEngine.Random.Range(0f, 100f);
               // Debug.Log("抽重的數字=>"+rangeNum);
                //累加的數字
                float accNum = 0;
                for (int i=0;i<info.kinds.Length;i++) 
                { 
                    var tarInfo=info.kinds[i];
                    //根據機率一直加，加到比較大就是中了
                    accNum+= tarInfo.rate;
                    accNum = accNum > 100 ? 100 : accNum;

                    if (accNum >= rangeNum) 
                    {
                        tarIngred = tarInfo.kind;
                        break;
                    }
                }
                return tarIngred;
            }
            else return IngredientKind.None;


        }


        #endregion

    }

    /// <summary>
    /// 材料的固定資料樣式
    /// </summary>
    public struct IngredientFixedData
    {
        public IngredientKind kind;
        /// <summary>
        /// 材料等級
        /// 日後作隨機任務時可以應用
        /// </summary>
        public uint level;
        /// <summary>
        /// 描述
        /// </summary>
        public string description;
        /// <summary>
        /// 副產品
        /// 如果沒有副產品(則會在kinds 顯示null
        /// </summary>
        public ByProductIngredientFixedData byProduction;

        public IngredientFixedData(IngredientKind _kind, uint _level, string _description = "", ByProductIngredientFixedData byPro = default)
        {
            
            kind = _kind;
            level = _level;
            description = _description;
            byProduction = byPro;
        }

    }

    /// <summary>
    /// 副產品資料
    /// </summary>
    public struct ByProductIngredientFixedData
    {
        /// <summary>
        /// 主產品
        /// 雞肉
        /// </summary>
        public IngredientKind mainIngredient;
        /// <summary>
        /// 副產品總類
        /// 雞蛋，銀蛋，金蛋
        /// </summary>
        public ByProductRate[] kinds;
        /// <summary>
        /// 副產品生產消耗的時間
        /// 每個副產品的對應趴數
        /// </summary>
        public float time;

        public ByProductIngredientFixedData(IngredientKind _kind= IngredientKind.None,ByProductRate[] _kinds = null,  float _time = 0)
        {
            mainIngredient = _kind;
            kinds = _kinds;
            time = _time;
        }
        /// <summary>
        /// 副產品機率
        /// </summary>
        public struct ByProductRate
        {
            /// <summary>
            /// 副產品總類
            /// </summary>
            public IngredientKind kind;
            /// <summary>
            /// 副產品機率
            /// (目前為雞蛋而生的機制
            /// 金雞蛋，銀雞蛋
            /// </summary>
            public float rate;

            public ByProductRate(IngredientKind _kind= IngredientKind.None,float _rate=0) 
            { 
                kind= _kind;
                rate= _rate;
            }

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
        /// 臭蛋
        /// </summary>
        RottenEgg,
        /// <summary>
        /// 銅蛋
        /// </summary>
        CopperEgg,
        /// <summary>
        /// 銀蛋
        /// </summary>
        SilverEgg,
        /// <summary>
        /// 金蛋
        /// </summary>
        GoldEgg,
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