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
        public static void Translate(this ArchitectureKind str, Action<string> cb=null, bool isIllustrate = false)
        {
            if (!isIllustrate)
                 TranslateOfCsv.GetSpecifyValueOfCsvFile(str.ToString(), AssetTextType.NameTable, MUser.MyLanguage, cb);
            else
                TranslateOfCsv.GetSpecifyValueOfCsvFile(str.ToString(), AssetTextType.IllustrateTable, MUser.MyLanguage, cb);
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
        public static async UniTask eTranslate(this ArchitectureKind str,Action<string> cb=null, ArchitectureKindArticleStyle style= ArchitectureKindArticleStyle.None)
        {
            switch (style) 
            {
                case ArchitectureKindArticleStyle.None:
                    await TranslateOfCsv.eGetSpecifyValueOfCsvFile(str.ToString(), AssetTextType.NameTable, MUser.MyLanguage, cb);
                    break;
                case ArchitectureKindArticleStyle.Illustrate:
                    await TranslateOfCsv.eGetSpecifyValueOfCsvFile(str.ToString(), AssetTextType.IllustrateTable, MUser.MyLanguage, cb);
                    break;
                case ArchitectureKindArticleStyle.Effect:
                    await TranslateOfCsv.eGetSpecifyValueOfCsvFile(str.ToString()+"Effect", AssetTextType.IllustrateTable, MUser.MyLanguage, cb);
                    break;
            }
        }

        public enum ArchitectureKindArticleStyle
        {
            None,
            Illustrate,
            Effect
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
        None,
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
        Total,
        Population,
        Farm,
        ImproveMorale,
        ImproveProduct,
        ImproveSpeed,
        Decorate,
        Sale,
        Condition,
        ByProduction,
        ArchitectureInfo,
        ArchFunction,
        RequirementsConditions,
        AfterAchieveCondition,
        Present,
        Left,
        Right,
        BothSides,
        BothSidesOfOne,
        TerrainTypeIs,
        ArchitectureTypeIs,
        IntorduceAbbreviation,
        CancelBuilding,
        CancelLevel,
        LevelComplete,
        BuildingComplete,
        #endregion

        #region 少數關鍵字
        ArchitectureProductionPopup,
        ProductConditionPopup,
        LevelUpPopup,
        DestoryArchitecturePopup,
        ArchitectureInfoPopup,


        NewProductionCondition,
        ImprovedProductionCondition,
        ImprovedEffect,
        IncreasePopulation,
        AchieveMaxLevel,
        IncreaseField,
        ConsumeIngredients,
        ConfirmLevelUp,
        DispatchPersonnel,
        ReserveProducts,
        TransportedProducts,
        PleaseSelectProduction,
        RemainingAvailableField,
        RemainingAvailablePopuplation,
        RemainingFieldFull,
        BuildFail,
        NotAvailableBuildLand,
        CurrentPlanet,
        /// <summary>
        /// 當前星球的每片{0}土地
        /// </summary>
        CurrentPlanetLand,
        /// <summary>
        /// 當前星球的每棟{0}類型建築
        /// </summary>
        CurrentPlanetArchType,
        Global,
        /// <summary>
        /// 全域的每片{0}土地
        /// </summary>
        GlobalLand,
        /// <summary>
        /// 全域的每棟{0}類型建築
        /// </summary>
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
