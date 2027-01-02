using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ResourcesPath 
{
    public static readonly string SpriteAtlas = "Assets/Application/Image/SpriteAtlas/";

    /// <summary>
    /// 遊戲內的物件路徑
    /// </summary>
    public static readonly string PrefabPath = "Assets/Application/Prefab/";

    /// <summary>
    /// 遊戲內的物件路徑
    /// </summary>
    public static readonly string MaterialPath = "Assets/Application/Material/";

    /// <summary>
    /// 遊戲內的物件路徑
    /// </summary>
    public static readonly string ImagePath = "Assets/Application/Image/";

    /// <summary>
    /// 土地加載路徑
    /// </summary>
    public static readonly string LandPiecePath = "Assets/Application/Image/Piece/Mask/";

    /// <summary>
    /// 建築路徑
    /// 因為需要按鈕透明部分無法點擊的效果，所以移除SpriteAtlas
    /// </summary>
   // public static readonly string ArchitectureKindPath = SpriteAtlas+"ArchitectureSpriteAtlas.spriteatlasv2[{0}]";
    public static readonly string ArchitectureKindPath = "Assets/Application/Image/Architecture/{0}.png";

    /// <summary>
    /// 遊戲內的物件路徑
    /// </summary>
    //public static readonly string ArchitectureTypeIconPath = "Assets/Application/Image/ArchitectureFunctionIcon/StateDisplay.png[StateDisplay_{0}]";
    public static readonly string ArchitectureTypeIconPath = SpriteAtlas + "FunctionStatus.spriteatlasv2[{0}]";
    /// <summary>
    /// 遊戲內的物件路徑
    /// </summary>
    //public static readonly string IngredientPath = "Assets/Application/Image/IngredientIcon/Ingredients.pn    g[Ingredients_{0}]";
    public static readonly string IngredientPath = SpriteAtlas+"IngredientSpriteAtlas.spriteatlasv2[{0}]";
    /// <summary>
    /// 遊戲內的物件路徑
    /// </summary>
    public static readonly string TerrainIconPath = SpriteAtlas+ "FunctionStatus.spriteatlasv2[{0}]";

    /// <summary>
    /// 遊戲內的按鈕路徑
    /// </summary>
    public static readonly string BtnGroupPath = SpriteAtlas+ "ButtonGroup.spriteatlasv2[{0}]";


    #region SaveFixedDataPath

    /// <summary>
    /// 遊戲內的欲製物路徑
    /// </summary>
    public static readonly string JsonFixedDataPath = "Assets/Application/Json/{0}.json";
    /// <summary>
    /// 新版靜態資料表 JSON 路徑（Addressables）
    /// </summary>
    public static readonly string StaticDataJsonPath = "Assets/Application/Json/StaticData/{0}.json";
    /// <summary>
    /// 翻譯文本路徑
    /// </summary>
    public static readonly string AssetTextPath = "Assets/Application/Csv/{0}.csv";

    #endregion











}
