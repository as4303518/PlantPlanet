using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ResourcesPath 
{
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
    /// 建築路徑
    /// </summary>
    public static readonly string ArchitectureKindPath = "Assets/Application/Image/SpriteAtlas/ArchitectureSpriteAtlas.spriteatlasv2[{0}]";

    /// <summary>
    /// 遊戲內的物件路徑
    /// </summary>
    //public static readonly string ArchitectureTypeIconPath = "Assets/Application/Image/ArchitectureFunctionIcon/StateDisplay.png[StateDisplay_{0}]";
    public static readonly string ArchitectureTypeIconPath = "Assets/Application/Image/SpriteAtlas/FunctionStatus.spriteatlasv2[{0}]";
    /// <summary>
    /// 遊戲內的物件路徑
    /// </summary>
    //public static readonly string IngredientPath = "Assets/Application/Image/IngredientIcon/Ingredients.png[Ingredients_{0}]";
    public static readonly string IngredientPath = "Assets/Application/Image/SpriteAtlas/IngredientSpriteAtlas.spriteatlasv2[{0}]";
    /// <summary>
    /// 遊戲內的物件路徑
    /// </summary>
    public static readonly string TerrainIconPath = "Assets/Application/Image/SpriteAtlas/FunctionStatus.spriteatlasv2[{0}]";




    #region SaveFixedDataPath

    /// <summary>
    /// 遊戲內的欲製物路徑
    /// </summary>
    public static readonly string JsonFixedDataPath = "Assets/Application/Json/{0}.json";
    /// <summary>
    /// 翻譯文本路徑
    /// </summary>
    public static readonly string AssetTextPath = "Assets/Application/Csv/{0}.csv";
    #endregion











}
