using System.Collections.Generic;
using System.IO;
using PlantPlanet.Game;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace PlantPlanet.Level.Editor
{
    /// <summary>
    /// 產生關卡星球的預設 ScriptableObject 資料與可遊玩場景 LevelPlanet.unity
    /// 事後可直接於 Assets/Application/LevelData 調整所有數值
    /// </summary>
    public static class LevelDataGenerator
    {
        /// <summary>產生關卡資料資產的資料夾路徑。</summary>
        private const string DataFolder = "Assets/Application/LevelData";
        /// <summary>產生可遊玩關卡場景的路徑。</summary>
        private const string ScenePath = "Assets/Scenes/Game/LevelPlanet.unity";

        /// <summary>建立或更新關卡資料資產與可遊玩的關卡場景。</summary>
        [MenuItem("PlantPlanet/Generate Level Data & Scene")]
        public static void GenerateAll()
        {
            EnsureFolder("Assets/Application", "LevelData");

            var ingredients = CreateOrLoad<IngredientCatalog>(DataFolder + "/IngredientCatalog.asset");
            PopulateIngredients(ingredients);

            var buildings = CreateOrLoad<BuildingCatalog>(DataFolder + "/BuildingCatalog.asset");
            PopulateBuildings(buildings);

            var balance = CreateOrLoad<LevelBalance>(DataFolder + "/LevelBalance.asset");
            PopulateBalance(balance);

            var skin = CreateOrLoad<LevelUISkin>(DataFolder + "/LevelUISkin.asset");
            PopulateSkin(skin);

            var lv1 = CreateOrLoad<LevelConfig>(DataFolder + "/Level_1_1.asset");
            PopulateLevel1(lv1);

            var lv2 = CreateOrLoad<LevelConfig>(DataFolder + "/Level_1_2.asset");
            PopulateLevel2(lv2);

            var lv3 = CreateOrLoad<LevelConfig>(DataFolder + "/Level_1_3.asset");
            PopulateLevel3(lv3);

            var catalog = CreateOrLoad<LevelCatalog>(DataFolder + "/LevelCatalog.asset");
            catalog.levels = new List<LevelConfig> { lv1, lv2, lv3 };
            EditorUtility.SetDirty(catalog);

            var db = CreateOrLoad<LevelGameDatabase>(DataFolder + "/LevelGameDatabase.asset");
            db.ingredients = ingredients;
            db.buildings = buildings;
            db.balance = balance;
            db.levels = catalog;
            db.skin = skin;
            EditorUtility.SetDirty(db);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            CreatePlayableScene(db);
            Debug.Log("[LevelDataGenerator] 已完成關卡資料與場景生成：" + ScenePath);
        }

        /// <summary>填入預設材料與食物定義。</summary>
        /// <param name="catalog">要填入預設材料的資料表。</param>
        private static void PopulateIngredients(IngredientCatalog catalog)
        {
            catalog.items = new List<IngredientDef>
            {
                MakeItem(IngredientKind.Wood, "原木", "Wood"),
                MakeItem(IngredientKind.Board, "木板", "Board"),
                MakeItem(IngredientKind.LaminateBoard, "強化木板", "LaminateBoard"),
                MakeItem(IngredientKind.Stone, "原石", "Stone"),
                MakeItem(IngredientKind.Slate, "石板", "Slate"),
                MakeItem(IngredientKind.Copper, "銅礦", "Copper"),
                MakeItem(IngredientKind.CopperStrip, "銅條", "CopperStrip"),
                MakeItem(IngredientKind.Copperwire, "銅線", "Copperwire"),
                MakeItem(IngredientKind.Wheat, "小麥", "Wheat"),
                MakeItem(IngredientKind.Apple, "蘋果", "Apple", true, 30f, 0f),
                MakeItem(IngredientKind.Bread, "麵包", "Bread", true, 50f, 5f),
                MakeItem(IngredientKind.ApplePie, "蘋果派", "ApplePie", true, 75f, 20f),
            };
            EditorUtility.SetDirty(catalog);
        }

        /// <summary>依參數建立材料定義並載入圖示。</summary>
        /// <param name="kind">要查詢或操作的種類。</param>
        /// <param name="name">材料在介面上顯示的名稱。</param>
        /// <param name="fileName">材料圖示的檔案名稱。</param>
        /// <param name="isFood">是否將此材料標記為食物。</param>
        /// <param name="stamina">食物可恢復的體力值。</param>
        /// <param name="morale">食物提供的個人士氣加成。</param>
        private static IngredientDef MakeItem(IngredientKind kind, string name, string fileName, bool isFood = false, float stamina = 0f, float morale = 0f)
        {
            return new IngredientDef
            {
                kind = kind,
                displayName = name,
                icon = LoadSprite("Assets/Application/Image/IngredientIcon/" + fileName + ".png"),
                isFood = isFood,
                staminaRestore = stamina,
                moraleBonus = morale,
            };
        }

        /// <summary>填入建築定義、各級成本與生產配方。</summary>
        /// <param name="catalog">要填入建築與配方的資料表。</param>
        private static void PopulateBuildings(BuildingCatalog catalog)
        {
            catalog.buildings = new List<BuildingDef>
            {
                // 主倉庫（火箭）
                new BuildingDef
                {
                    kind = ArchitectureKind.House,
                    displayName = "火箭主倉庫",
                    description = "共用物資中心，可指派搬運工、設定自動供餐；升級立即增加工人。",
                    sprite = LoadSprite("Assets/Application/Image/Architecture/House.png"),
                    role = BuildingRole.Storage,
                    isMainWarehouse = true,
                    buildableTerrain = new List<TerrainKind> { TerrainKind.All },
                    levels = new List<BuildingLevelDef>
                    {
                        new BuildingLevelDef { buildTime = 0f, workerSlots = 0, populationGain = 0 },
                        new BuildingLevelDef
                        {
                            buildTime = 5f,
                            cost = new List<ItemAmount> { new ItemAmount(IngredientKind.Wood, 8), new ItemAmount(IngredientKind.Stone, 8) },
                            populationGain = 1,
                        },
                        new BuildingLevelDef
                        {
                            buildTime = 8f,
                            cost = new List<ItemAmount> { new ItemAmount(IngredientKind.Board, 6), new ItemAmount(IngredientKind.Slate, 6) },
                            populationGain = 1,
                        },
                    }
                },
                // 伐木場
                new BuildingDef
                {
                    kind = ArchitectureKind.Sawmill,
                    displayName = "伐木場",
                    description = "Lv1 採集原木；Lv2 解鎖原木合成木板；Lv3 解鎖強化木板。",
                    sprite = LoadSprite("Assets/Application/Image/Architecture/Sawmill.png"),
                    role = BuildingRole.Production,
                    buildableTerrain = new List<TerrainKind> { TerrainKind.Forest, TerrainKind.Grass },
                    levels = new List<BuildingLevelDef>
                    {
                        new BuildingLevelDef
                        {
                            buildTime = 3f,
                            cost = new List<ItemAmount> { new ItemAmount(IngredientKind.Wood, 5), new ItemAmount(IngredientKind.Stone, 5) },
                            workerSlots = 2,
                            recipes = new List<RecipeDef>
                            {
                                new RecipeDef { outputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Wood, 2) }, duration = 3.5f },
                            }
                        },
                        new BuildingLevelDef
                        {
                            buildTime = 4f,
                            cost = new List<ItemAmount> { new ItemAmount(IngredientKind.Wood, 8), new ItemAmount(IngredientKind.Stone, 4) },
                            workerSlots = 3,
                            recipes = new List<RecipeDef>
                            {
                                new RecipeDef { outputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Wood, 2) }, duration = 3.0f },
                                new RecipeDef
                                {
                                    inputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Wood, 3) },
                                    outputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Board, 1) },
                                    duration = 4.5f
                                },
                            }
                        },
                        new BuildingLevelDef
                        {
                            buildTime = 6f,
                            cost = new List<ItemAmount> { new ItemAmount(IngredientKind.Board, 4), new ItemAmount(IngredientKind.Slate, 2) },
                            workerSlots = 4,
                            recipes = new List<RecipeDef>
                            {
                                new RecipeDef { outputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Wood, 3) }, duration = 2.5f },
                                new RecipeDef
                                {
                                    inputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Wood, 3) },
                                    outputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Board, 1) },
                                    duration = 4.0f
                                },
                                new RecipeDef
                                {
                                    inputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Board, 2), new ItemAmount(IngredientKind.Slate, 1) },
                                    outputs = new List<ItemAmount> { new ItemAmount(IngredientKind.LaminateBoard, 1) },
                                    duration = 5.5f
                                },
                            }
                        },
                    }
                },
                // 採石場
                new BuildingDef
                {
                    kind = ArchitectureKind.Quarry,
                    displayName = "採石場",
                    description = "Lv1 採集原石；Lv2 解鎖原石加工為石板。",
                    sprite = LoadSprite("Assets/Application/Image/Architecture/Quarry.png"),
                    role = BuildingRole.Production,
                    buildableTerrain = new List<TerrainKind> { TerrainKind.Wild, TerrainKind.RockyGround },
                    levels = new List<BuildingLevelDef>
                    {
                        new BuildingLevelDef
                        {
                            buildTime = 3f,
                            cost = new List<ItemAmount> { new ItemAmount(IngredientKind.Wood, 6) },
                            workerSlots = 2,
                            recipes = new List<RecipeDef>
                            {
                                new RecipeDef { outputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Stone, 2) }, duration = 3.5f },
                            }
                        },
                        new BuildingLevelDef
                        {
                            buildTime = 4f,
                            cost = new List<ItemAmount> { new ItemAmount(IngredientKind.Wood, 6), new ItemAmount(IngredientKind.Stone, 6) },
                            workerSlots = 3,
                            recipes = new List<RecipeDef>
                            {
                                new RecipeDef { outputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Stone, 2) }, duration = 3.0f },
                                new RecipeDef
                                {
                                    inputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Stone, 3) },
                                    outputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Slate, 1) },
                                    duration = 4.5f
                                },
                            }
                        },
                    }
                },
                // 田地
                new BuildingDef
                {
                    kind = ArchitectureKind.Field,
                    displayName = "田地",
                    description = "種植小麥與蘋果，供應餐廳製作料理。",
                    sprite = LoadSprite("Assets/Application/Image/Architecture/Field.png"),
                    role = BuildingRole.Production,
                    buildableTerrain = new List<TerrainKind> { TerrainKind.Grass },
                    levels = new List<BuildingLevelDef>
                    {
                        new BuildingLevelDef
                        {
                            buildTime = 3f,
                            cost = new List<ItemAmount> { new ItemAmount(IngredientKind.Wood, 4) },
                            workerSlots = 2,
                            recipes = new List<RecipeDef>
                            {
                                new RecipeDef { outputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Wheat, 2) }, duration = 4.0f },
                                new RecipeDef { outputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Apple, 1) }, duration = 4.5f },
                            }
                        },
                        new BuildingLevelDef
                        {
                            buildTime = 5f,
                            cost = new List<ItemAmount> { new ItemAmount(IngredientKind.Board, 3), new ItemAmount(IngredientKind.Stone, 4) },
                            workerSlots = 3,
                            recipes = new List<RecipeDef>
                            {
                                new RecipeDef { outputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Wheat, 3) }, duration = 3.5f },
                                new RecipeDef { outputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Apple, 2) }, duration = 4.0f },
                            }
                        },
                    }
                },
                // 餐廳
                new BuildingDef
                {
                    kind = ArchitectureKind.Kitchen,
                    displayName = "餐廳",
                    description = "製作麵包與蘋果派，供倉庫自動補充工人的體力與個人士氣。",
                    sprite = LoadSprite("Assets/Application/Image/Architecture/Kitchen.png"),
                    role = BuildingRole.Production,
                    buildableTerrain = new List<TerrainKind> { TerrainKind.All },
                    levels = new List<BuildingLevelDef>
                    {
                        new BuildingLevelDef
                        {
                            buildTime = 4f,
                            cost = new List<ItemAmount> { new ItemAmount(IngredientKind.Wood, 6), new ItemAmount(IngredientKind.Stone, 4) },
                            workerSlots = 2,
                            recipes = new List<RecipeDef>
                            {
                                new RecipeDef
                                {
                                    inputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Wheat, 2) },
                                    outputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Bread, 1) },
                                    duration = 4.5f
                                },
                            }
                        },
                        new BuildingLevelDef
                        {
                            buildTime = 5f,
                            cost = new List<ItemAmount> { new ItemAmount(IngredientKind.Board, 4), new ItemAmount(IngredientKind.Slate, 2) },
                            workerSlots = 3,
                            recipes = new List<RecipeDef>
                            {
                                new RecipeDef
                                {
                                    inputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Wheat, 2) },
                                    outputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Bread, 1) },
                                    duration = 4.0f
                                },
                                new RecipeDef
                                {
                                    inputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Wheat, 2), new ItemAmount(IngredientKind.Apple, 2) },
                                    outputs = new List<ItemAmount> { new ItemAmount(IngredientKind.ApplePie, 1) },
                                    duration = 5.5f
                                },
                            }
                        },
                    }
                },
                // 合成台
                new BuildingDef
                {
                    kind = ArchitectureKind.SynthesisTable,
                    displayName = "合成台",
                    description = "Lv1 提煉銅礦；Lv2 合成銅條；Lv3 合成銅線。",
                    sprite = LoadSprite("Assets/Application/Image/Architecture/SynthesisTable.png"),
                    role = BuildingRole.Production,
                    buildableTerrain = new List<TerrainKind> { TerrainKind.Wild, TerrainKind.Grass, TerrainKind.RockyGround },
                    levels = new List<BuildingLevelDef>
                    {
                        new BuildingLevelDef
                        {
                            buildTime = 4f,
                            cost = new List<ItemAmount> { new ItemAmount(IngredientKind.Board, 4), new ItemAmount(IngredientKind.Slate, 4) },
                            workerSlots = 2,
                            recipes = new List<RecipeDef>
                            {
                                new RecipeDef { outputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Copper, 2) }, duration = 4.0f },
                            }
                        },
                        new BuildingLevelDef
                        {
                            buildTime = 5f,
                            cost = new List<ItemAmount> { new ItemAmount(IngredientKind.Board, 4), new ItemAmount(IngredientKind.Copper, 4) },
                            workerSlots = 3,
                            recipes = new List<RecipeDef>
                            {
                                new RecipeDef { outputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Copper, 2) }, duration = 3.5f },
                                new RecipeDef
                                {
                                    inputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Copper, 3) },
                                    outputs = new List<ItemAmount> { new ItemAmount(IngredientKind.CopperStrip, 1) },
                                    duration = 4.5f
                                },
                            }
                        },
                        new BuildingLevelDef
                        {
                            buildTime = 6f,
                            cost = new List<ItemAmount> { new ItemAmount(IngredientKind.LaminateBoard, 3), new ItemAmount(IngredientKind.CopperStrip, 2) },
                            workerSlots = 4,
                            recipes = new List<RecipeDef>
                            {
                                new RecipeDef { outputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Copper, 2) }, duration = 3.0f },
                                new RecipeDef
                                {
                                    inputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Copper, 3) },
                                    outputs = new List<ItemAmount> { new ItemAmount(IngredientKind.CopperStrip, 1) },
                                    duration = 4.0f
                                },
                                new RecipeDef
                                {
                                    inputs = new List<ItemAmount> { new ItemAmount(IngredientKind.CopperStrip, 1), new ItemAmount(IngredientKind.Board, 2) },
                                    outputs = new List<ItemAmount> { new ItemAmount(IngredientKind.Copperwire, 2) },
                                    duration = 5.0f
                                },
                            }
                        },
                    }
                },
                // 歌舞廳（士氣建築）
                new BuildingDef
                {
                    kind = ArchitectureKind.DanceHall,
                    displayName = "歌舞廳",
                    description = "持續提升全星球士氣，加快所有工人的採集、合成與搬運速度。",
                    sprite = LoadSprite("Assets/Application/Image/Architecture/DanceHall.png"),
                    role = BuildingRole.Morale,
                    buildableTerrain = new List<TerrainKind> { TerrainKind.All },
                    levels = new List<BuildingLevelDef>
                    {
                        new BuildingLevelDef
                        {
                            buildTime = 4f,
                            cost = new List<ItemAmount> { new ItemAmount(IngredientKind.Wood, 6), new ItemAmount(IngredientKind.Stone, 6) },
                            morale = 20f,
                        },
                        new BuildingLevelDef
                        {
                            buildTime = 6f,
                            cost = new List<ItemAmount> { new ItemAmount(IngredientKind.Board, 4), new ItemAmount(IngredientKind.Slate, 4) },
                            morale = 40f,
                        },
                    }
                },
                // 倉庫（分倉，縮短搬運距離）
                new BuildingDef
                {
                    kind = ArchitectureKind.StoreHouse,
                    displayName = "倉庫",
                    description = "與主倉庫共享物資，可縮短附近建築的搬運距離。",
                    sprite = LoadSprite("Assets/Application/Image/Architecture/StoreHouse.png"),
                    role = BuildingRole.Storage,
                    buildableTerrain = new List<TerrainKind> { TerrainKind.All },
                    levels = new List<BuildingLevelDef>
                    {
                        new BuildingLevelDef
                        {
                            buildTime = 3f,
                            cost = new List<ItemAmount> { new ItemAmount(IngredientKind.Wood, 6), new ItemAmount(IngredientKind.Stone, 6) },
                        }
                    }
                },
            };
            EditorUtility.SetDirty(catalog);
        }

        /// <summary>填入開發用的工人、體力與倉庫平衡數值。</summary>
        /// <param name="b">要填入開發用平衡數值的設定資產。</param>
        private static void PopulateBalance(LevelBalance b)
        {
            b.workerMoveSpeed = 55f;
            b.carryCapacity = 5;
            b.pickupDuration = 0.35f;
            b.inputBufferCycles = 2;
            b.maxStamina = 100f;
            b.staminaDrainPerSecond = 0.5f;
            b.minEfficiency = 0.5f;
            b.fullEfficiencyStamina = 50f;
            b.eatDuration = 1.2f;
            b.defaultMinStamina = 30f;
            b.moraleBonusPerPoint = 0.01f;
            b.personalMoraleDecayPerMinute = 3f;
            b.personalMoraleCap = 50f;
            b.storageCapPerItem = 9999;
            EditorUtility.SetDirty(b);
        }

        /// <summary>填入關卡介面與世界物件使用的圖片和配色。</summary>
        /// <param name="skin">關卡介面使用的圖片、字型與配色。</param>
        private static void PopulateSkin(LevelUISkin skin)
        {
            skin.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Application/Fonts/SDF/MSJHBD SDF.asset");
            skin.panel = LoadSprite("Assets/Application/Image/Common/Panel/Panel.png");
            skin.buttonPrimary = LoadSprite("Assets/Application/Image/Common/Button/GreenSquare.png");
            skin.buttonSecondary = LoadSprite("Assets/Application/Image/Common/Button/OrangeSquare.png");
            skin.buttonDanger = LoadSprite("Assets/Application/Image/Common/Button/RenSquare.png");
            skin.buttonNeutral = LoadSprite("Assets/Application/Image/Common/Button/WhiteSquare.png");
            skin.slot = LoadSprite("Assets/Application/Image/Common/Panel/IngredientPanel.png");
            skin.barBackground = LoadSprite("Assets/Application/Image/Common/LoadingBar/BlackRectAngleBar.png");
            skin.barFill = LoadSprite("Assets/Application/Image/Common/LoadingBar/GreenRectAngleBar.png");
            skin.slicedPixelsPerUnit = 5f;
            skin.planetOutline = LoadSprite("Assets/Application/Image/Piece/Mask/CircleBorder.png");
            skin.workerSprite = LoadSprite("Assets/Application/Image/Common/Background/BlueCircle.png");
            skin.constructionSprite = LoadSprite("Assets/Application/Image/Architecture/StoreHouse.png");

            skin.terrainSprites = new List<TerrainSpriteEntry>();
            var terrains = new[] { TerrainKind.Grass, TerrainKind.Wild, TerrainKind.Forest, TerrainKind.RockyGround, TerrainKind.Snow };
            var radians = new[] { 45, 36, 30, 24 };
            foreach (var t in terrains)
            {
                foreach (var r in radians)
                {
                    var spr = LoadSprite("Assets/Application/Image/Piece/Mask/" + t + r + ".png");
                    if (spr != null)
                        skin.terrainSprites.Add(new TerrainSpriteEntry { terrain = t, radian = r, sprite = spr });
                }
            }
            EditorUtility.SetDirty(skin);
        }

        /// <summary>填入第一關的地形、資源與目標設定。</summary>
        /// <param name="cfg">要填入或顯示的關卡設定。</param>
        private static void PopulateLevel1(LevelConfig cfg)
        {
            cfg.levelId = "1-1";
            cfg.displayName = "森林初探";
            cfg.story = "米利的飛船墜落在翠綠星球！先建造伐木場採集原木，指派搬運工運回主倉庫，再升級伐木場將原木合成木板。";
            cfg.difficulty = 1;
            cfg.planetSize = Planet.PlanetSize.PieceOf8;
            cfg.lands = new List<LandSetup>
            {
                new LandSetup { terrain = TerrainKind.Grass, prebuilt = ArchitectureKind.House, prebuiltLevel = 1 },
                new LandSetup { terrain = TerrainKind.Forest },
                new LandSetup { terrain = TerrainKind.Grass },
                new LandSetup { terrain = TerrainKind.Wild },
                new LandSetup { terrain = TerrainKind.Forest },
                new LandSetup { terrain = TerrainKind.Grass },
                new LandSetup { terrain = TerrainKind.Wild },
                new LandSetup { terrain = TerrainKind.Snow },
            };
            cfg.initialWorkers = 3;
            cfg.canAddPopulation = true;
            cfg.initialStorage = new List<ItemAmount>
            {
                new ItemAmount(IngredientKind.Wood, 12),
                new ItemAmount(IngredientKind.Stone, 12),
                new ItemAmount(IngredientKind.Bread, 5),
            };
            cfg.baseMorale = 0f;
            cfg.allowedBuildings = new List<ArchitectureKind>
            {
                ArchitectureKind.Sawmill,
                ArchitectureKind.Quarry,
                ArchitectureKind.DanceHall,
                ArchitectureKind.StoreHouse,
            };
            cfg.objectiveMode = ObjectiveMode.All;
            cfg.objectives = new List<ObjectiveDef>
            {
                new ObjectiveDef { type = ObjectiveType.ProduceTotal, item = IngredientKind.Wood, amount = 6 },
                new ObjectiveDef { type = ObjectiveType.BuildingLevel, building = ArchitectureKind.Sawmill, amount = 2 },
                new ObjectiveDef { type = ObjectiveType.HoldInStorage, item = IngredientKind.Board, amount = 2 },
            };
            cfg.timeLimitSeconds = 0f;
            cfg.rewards = new List<string> { "家園藍圖：伐木場", "解鎖關卡 1-2" };
            EditorUtility.SetDirty(cfg);
        }

        /// <summary>填入第二關的地形、資源與目標設定。</summary>
        /// <param name="cfg">要填入或顯示的關卡設定。</param>
        private static void PopulateLevel2(LevelConfig cfg)
        {
            cfg.levelId = "1-2";
            cfg.displayName = "強化工坊";
            cfg.story = "為了修復油箱外殼，需要同時生產石板與木板，並將伐木場升級至 Lv3 合成強化木板。別忘了蓋歌舞廳提升士氣！";
            cfg.difficulty = 2;
            cfg.planetSize = Planet.PlanetSize.PieceOf8;
            cfg.lands = new List<LandSetup>
            {
                new LandSetup { terrain = TerrainKind.Grass, prebuilt = ArchitectureKind.House, prebuiltLevel = 1 },
                new LandSetup { terrain = TerrainKind.Forest },
                new LandSetup { terrain = TerrainKind.Wild },
                new LandSetup { terrain = TerrainKind.Grass },
                new LandSetup { terrain = TerrainKind.Forest },
                new LandSetup { terrain = TerrainKind.RockyGround },
                new LandSetup { terrain = TerrainKind.Grass },
                new LandSetup { terrain = TerrainKind.Wild },
            };
            cfg.initialWorkers = 3;
            cfg.canAddPopulation = true;
            cfg.initialStorage = new List<ItemAmount>
            {
                new ItemAmount(IngredientKind.Wood, 18),
                new ItemAmount(IngredientKind.Stone, 18),
                new ItemAmount(IngredientKind.Board, 4),
                new ItemAmount(IngredientKind.Bread, 6),
            };
            cfg.baseMorale = 0f;
            cfg.allowedBuildings = new List<ArchitectureKind>
            {
                ArchitectureKind.Sawmill,
                ArchitectureKind.Quarry,
                ArchitectureKind.Field,
                ArchitectureKind.Kitchen,
                ArchitectureKind.DanceHall,
                ArchitectureKind.StoreHouse,
            };
            cfg.objectiveMode = ObjectiveMode.All;
            cfg.objectives = new List<ObjectiveDef>
            {
                new ObjectiveDef { type = ObjectiveType.HoldInStorage, item = IngredientKind.Slate, amount = 3 },
                new ObjectiveDef { type = ObjectiveType.HoldInStorage, item = IngredientKind.LaminateBoard, amount = 2 },
            };
            cfg.timeLimitSeconds = 600f;
            cfg.rewards = new List<string> { "家園藍圖：餐廳", "解鎖關卡 1-3" };
            EditorUtility.SetDirty(cfg);
        }

        /// <summary>填入第三關的地形、資源與目標設定。</summary>
        /// <param name="cfg">要填入或顯示的關卡設定。</param>
        private static void PopulateLevel3(LevelConfig cfg)
        {
            cfg.levelId = "1-3";
            cfg.displayName = "銅線製造";
            cfg.story = "飛船啟動前需要最後一批銅線！建立完整原料、加工與合成產線，並善用主倉庫升級增加人力。";
            cfg.difficulty = 3;
            cfg.planetSize = Planet.PlanetSize.PieceOf10;
            cfg.lands = new List<LandSetup>
            {
                new LandSetup { terrain = TerrainKind.Grass, prebuilt = ArchitectureKind.House, prebuiltLevel = 1 },
                new LandSetup { terrain = TerrainKind.Forest },
                new LandSetup { terrain = TerrainKind.Wild },
                new LandSetup { terrain = TerrainKind.Grass },
                new LandSetup { terrain = TerrainKind.RockyGround },
                new LandSetup { terrain = TerrainKind.Forest },
                new LandSetup { terrain = TerrainKind.Grass },
                new LandSetup { terrain = TerrainKind.Wild },
                new LandSetup { terrain = TerrainKind.Snow },
                new LandSetup { terrain = TerrainKind.Grass },
            };
            cfg.initialWorkers = 4;
            cfg.canAddPopulation = true;
            cfg.initialStorage = new List<ItemAmount>
            {
                new ItemAmount(IngredientKind.Wood, 24),
                new ItemAmount(IngredientKind.Stone, 24),
                new ItemAmount(IngredientKind.Board, 10),
                new ItemAmount(IngredientKind.Slate, 8),
                new ItemAmount(IngredientKind.LaminateBoard, 5),
                new ItemAmount(IngredientKind.ApplePie, 6),
            };
            cfg.baseMorale = 0f;
            cfg.allowedBuildings = new List<ArchitectureKind>
            {
                ArchitectureKind.Sawmill,
                ArchitectureKind.Quarry,
                ArchitectureKind.SynthesisTable,
                ArchitectureKind.Field,
                ArchitectureKind.Kitchen,
                ArchitectureKind.DanceHall,
                ArchitectureKind.StoreHouse,
            };
            cfg.objectiveMode = ObjectiveMode.All;
            cfg.objectives = new List<ObjectiveDef>
            {
                new ObjectiveDef { type = ObjectiveType.BuildingLevel, building = ArchitectureKind.SynthesisTable, amount = 3 },
                new ObjectiveDef { type = ObjectiveType.HoldInStorage, item = IngredientKind.Copperwire, amount = 4 },
            };
            cfg.timeLimitSeconds = 900f;
            cfg.rewards = new List<string> { "家園藍圖：合成台", "家園藍圖：歌舞廳" };
            EditorUtility.SetDirty(cfg);
        }

        /// <summary>建立並儲存掛有關卡控制器的場景。</summary>
        /// <param name="db">關卡系統使用的資料庫。</param>
        private static void CreatePlayableScene(LevelGameDatabase db)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 4.2f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = db.skin != null ? db.skin.backgroundColor : new Color(0.47f, 0.76f, 0.73f);
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            camGo.AddComponent<AudioListener>();

            var esGo = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            var ctrlGo = new GameObject("LevelGameController");
            var ctrl = ctrlGo.AddComponent<LevelGameController>();
            ctrl.database = db;
            ctrl.mainCamera = cam;

            var dir = Path.GetDirectoryName(ScenePath);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        /// <summary>載入指定路徑的資產，若不存在則建立新資產。</summary>
        /// <typeparam name="T">要載入或建立的資產類型。</typeparam>
        /// <param name="path">Unity 資產路徑。</param>
        private static T CreateOrLoad<T>(string path) where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;
            var asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        /// <summary>從資產路徑載入 Sprite。</summary>
        /// <param name="path">Unity 資產路徑。</param>
        private static Sprite LoadSprite(string path)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        /// <summary>確保指定父資料夾下存在子資料夾。</summary>
        /// <param name="parent">新物件的父容器，或要清除子物件的容器。</param>
        /// <param name="folderName">要確認存在的子資料夾名稱。</param>
        private static void EnsureFolder(string parent, string folderName)
        {
            if (!AssetDatabase.IsValidFolder(parent + "/" + folderName))
                AssetDatabase.CreateFolder(parent, folderName);
        }
    }
}
