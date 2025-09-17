using Cysharp.Threading.Tasks;
using PlantPlanet.Game;
using PlantPlanet.User;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Common.Support
{

    /// <summary>
    /// 翻譯文字擴充方法
    /// </summary>
    public static class TranslateOfCsvExpansion
    {
        #region NameTable 名詞

        /// <summary>
        /// 翻譯文字
        /// 物件  建築  材料 地形  偏單字
        /// </summary>
        /// <param name="str"></param>
        public static void Translate(this string str, Action<string> cb)
        {
            TranslateOfCsv.GetSpecifyValueOfCsvFile(str, AssetTextType.NameTable, MUser.MyLanguage, cb);
        }
        /// <summary>
        /// 翻譯文字
        /// 物件  建築  材料 地形  偏單字
        /// </summary>
        /// <param name="str"></param>
        public static void Translate(this IngredientKind str, Action<string> cb)
        {
            TranslateOfCsv.GetSpecifyValueOfCsvFile(str.ToString(), AssetTextType.NameTable, MUser.MyLanguage, cb);
        }
        /// <summary>
        /// 翻譯文字
        /// 物件  建築  材料 地形  偏單字
        /// </summary>
        /// <param name="str"></param>
        public static void Translate(this ArchitectureKind str, Action<string> cb)
        {
            TranslateOfCsv.GetSpecifyValueOfCsvFile(str.ToString(), AssetTextType.NameTable, MUser.MyLanguage, cb);
        }
        /// <summary>
        /// 翻譯文字
        /// 物件  建築  材料 地形  偏單字
        /// </summary>
        /// <param name="str"></param>
        public static void Translate(this TerrainKind str, Action<string> cb)
        {
            TranslateOfCsv.GetSpecifyValueOfCsvFile(str.ToString(), AssetTextType.NameTable, MUser.MyLanguage, cb);
        }
        /// <summary>
        /// 翻譯文字
        /// </summary>
        /// <param name="str"></param>
        public static async UniTask eTranslate(this string str, Action<string> cb)
        {
            await TranslateOfCsv.eGetSpecifyValueOfCsvFile(str, AssetTextType.NameTable, MUser.MyLanguage, cb);
        }

        /// <summary>
        /// 翻譯文字
        /// </summary>
        /// <param name="str"></param>
        public static async UniTask eTranslate(this IngredientKind str, Action<string> cb)
        {
            await TranslateOfCsv.eGetSpecifyValueOfCsvFile(str.ToString(), AssetTextType.NameTable, MUser.MyLanguage, cb);
        }


        /// <summary>
        /// 翻譯文字
        /// </summary>
        /// <param name="str"></param>
        public static async UniTask eTranslate(this ArchitectureKind str, Action<string> cb)
        {
            await TranslateOfCsv.eGetSpecifyValueOfCsvFile(str.ToString(), AssetTextType.NameTable, MUser.MyLanguage, cb);
        }
        /// <summary>
        /// 翻譯文字
        /// </summary>
        /// <param name="str"></param>
        public static async UniTask eTranslate(this TerrainKind str, Action<string> cb)
        {
            await TranslateOfCsv.eGetSpecifyValueOfCsvFile(str.ToString(), AssetTextType.NameTable, MUser.MyLanguage, cb);
        }
        #endregion

        #region uiTable 形容詞
        public static void Translate(this ArchitectureType str, Action<string> cb)
        {
            TranslateOfCsv.GetSpecifyValueOfCsvFile(str.ToString(), AssetTextType.UITable, MUser.MyLanguage, cb);
        }
        public static void Translate(this UICodeName str, Action<string> cb)
        {
            TranslateOfCsv.GetSpecifyValueOfCsvFile(str.ToString(), AssetTextType.UITable, MUser.MyLanguage, cb);
        }

        /// <summary>
        /// 翻譯文字
        /// </summary>
        /// <param name="str"></param>
        public static async UniTask eTranslate(this ArchitectureType str, Action<string> cb)
        {
            await TranslateOfCsv.eGetSpecifyValueOfCsvFile(str.ToString(), AssetTextType.UITable, MUser.MyLanguage, cb);
        }
        /// <summary>
        /// 翻譯文字
        /// </summary>
        /// <param name="str"></param>
        public static async UniTask eTranslate(this UICodeName str, Action<string> cb)
        {
            await TranslateOfCsv.eGetSpecifyValueOfCsvFile(str.ToString(), AssetTextType.UITable, MUser.MyLanguage, cb);
        }
        public static void Translate(this IllustrateTableName str, Action<string> cb)
        {
            TranslateOfCsv.GetSpecifyValueOfCsvFile(str.ToString(), AssetTextType.IllustrateTable, MUser.MyLanguage, cb);
        }
        /// <summary>
        /// 翻譯文字
        /// </summary>
        /// <param name="str"></param>
        public static async UniTask eTranslate(this IllustrateTableName str, Action<string> cb)
        {
            await TranslateOfCsv.eGetSpecifyValueOfCsvFile(str.ToString(), AssetTextType.IllustrateTable, MUser.MyLanguage, cb);
        }
    }
    #endregion

    /// <summary>
    /// 按鈕代稱
    /// </summary>
    public enum UICodeName
    {
        #region 公用
        Destory,
        Cancel,
        LevelUp,
        Improved,
        Reduce,
        Field,
        Effect,
        Time,
        Info,
        Production,
        Fabrication,
        Consume,
        Store,
        Increase,
        Population,
        Farm,
        ImproveMorale,
        ImproveProduct,
        ImproveSpeed,
        Decorate,
        Sale,
        Condition,
        ByProduction,



        #endregion

        #region 少數關鍵字
        ArchitectureProductionPopup,
        ProductConditionPopup,
        LevelUpPopup,
        DestoryArchitecturePopup,

        NewProductionCondition,
        ImprovedProductionCondition,
        ImprovedEffect,
        IncreasePopulation,
        IncreaseField,
        ConsumeIngredients,
        ConfirmLevelUp,
        DispatchPersonnel,
        ReserveProducts,
        TransportedProducts,
        PleaseSelectProduction,
        RemainingAvailableField,
        RemainingFieldFull,
        CurrentPlanet,
        CurrentPlanetLand,
        CurrentPlanetArchType,
        Global,
        GlobalLand,
        GlobalArchType,




        #endregion
    }
    /// <summary>
    /// 說明文 csv enum
    /// </summary>
    public enum IllustrateTableName
    {
        CanYouConfirmDestoryArchitecture,
        CanYouConfirmDestoryArchitectureBeforeStoredIngredient,

    }

}
