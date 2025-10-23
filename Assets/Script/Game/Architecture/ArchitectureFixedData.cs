using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;
using PlantPlanet.User;
using Newtonsoft.Json;
using Unity.VisualScripting;
using Cysharp.Threading.Tasks;
using System.Text;
using Common.Support;
using Common.StaticExpansion;
using PlantPlanet.Expansion;



namespace PlantPlanet.Game
{
    public static class ArchitectureFixedData
    {
        /// <summary>
        /// 特殊功能的建築
        /// </summary>
        public static ArchitectureKind[] SpecialProductionArchitecture =
            new ArchitectureKind[] {
            ArchitectureKind.Farm,
            ArchitectureKind.Field,
            ArchitectureKind.Orchard
      };
        // Start is called before the first frame update
        /// <summary>
        /// (暫定靜態資料)建築的詳細資訊
        /// </summary>
        public static Dictionary<ArchitectureKind, ArchitectureInfo> staticArchitectureDictionary = new Dictionary<ArchitectureKind, ArchitectureInfo>()
        {

            { ArchitectureKind.House, 
                new ArchitectureInfo( )
            {
            type= ArchitectureType.Store,
            canBuildTerrain= new List<TerrainKind>(){ TerrainKind.All },
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<byte, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                            {
                            buildTime=10,
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(IngredientKind.Stone, 20), new VolumeAndCount(IngredientKind.Wood, 20)
                            },
                        }
                        },//-----1
                        {2,
                            new ConsumeCondition()
                            {
                             buildTime =1,
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(IngredientKind.LaminateBoard, 5), new VolumeAndCount(IngredientKind.Slate, 5)
                            }
                            }
                        },//-----2
                        {3,
                            new ConsumeCondition()
                            {
                             buildTime =20,
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(IngredientKind.LaminateBoard, 20), new VolumeAndCount(IngredientKind.Slate, 20)
                            }
                        }
                        },
                            {4,
                            new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(IngredientKind.LaminateBoard, 20), new VolumeAndCount(IngredientKind.Slate, 20)
                            }
                        }
                        }
                }
                },//------task mode
                {GameMode.HomeLand,new Dictionary<byte, ConsumeCondition>(){
                        {1, new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(IngredientKind.Stone, 20), new VolumeAndCount(IngredientKind.Wood, 20)
                            }
                        }
                     },
                        {2,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(IngredientKind.Stone, 30), new VolumeAndCount(IngredientKind.Slate, 3)
                            }
                        }
                        },//-----2
                         
                        {3,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(IngredientKind.LaminateBoard, 20), new VolumeAndCount(IngredientKind.Slate, 20)
                            }
                            }
                        }
                }
                }//------GameMode.HomeLand
            }
            }
            },//-------ArchitectureKind.House 家(火箭)

            { ArchitectureKind.Sawmill,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.Production,
            canBuildTerrain= new List<TerrainKind>(){ TerrainKind.All },
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<byte, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                            {
                            buildTime=10,
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(IngredientKind.Stone, 20), new VolumeAndCount(IngredientKind.Wood, 20)
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                            new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Wood,1) },
                                consumeTime=7f
                            }
                            }
                        }
                        },//-----1
                        {2,
                            new ConsumeCondition()
                            {
                             buildTime =1,
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(IngredientKind.LaminateBoard, 5), new VolumeAndCount(IngredientKind.Slate, 5)
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Board,1) },
                                consumeExchange=new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Wood,5) },
                                consumeTime=12f
                            }
                            }
                            }
                        },//-----2
                        {3,
                            new ConsumeCondition()
                            {
                             buildTime =20,
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(IngredientKind.LaminateBoard, 20), new VolumeAndCount(IngredientKind.Slate, 20)
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.LaminateBoard,1) },
                                consumeExchange=new List<VolumeAndCount>(){ new VolumeAndCount(IngredientKind.Slate,3),new VolumeAndCount(IngredientKind.Board,5) },
                                consumeTime=15f
                            },
                                new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Stone,1) },
                                consumeTime=5f
                            },
                            }
                        }
                        },
                            {4,
                            new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(IngredientKind.LaminateBoard, 20), new VolumeAndCount(IngredientKind.Slate, 20)
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.LaminateBoard,1) },
                                consumeExchange=new List<VolumeAndCount>(){ new VolumeAndCount(IngredientKind.Slate,2),new VolumeAndCount(IngredientKind.Board,5) },
                                consumeTime=12f
                            },
                                new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Wood,1) },
                                consumeTime=3f
                            },
                            }
                        }
                        }
                }
                },//------task mode
                {GameMode.HomeLand,new Dictionary<byte, ConsumeCondition>(){
                        {1, new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(IngredientKind.Stone, 20), new VolumeAndCount(IngredientKind.Wood, 20)
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                            new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Stone,1) },
                                consumeTime=30f
                            }
                            }
                        }
                     },
                        {2,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(IngredientKind.Stone, 30), new VolumeAndCount(IngredientKind.Slate, 3)
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Slate,1) },
                                consumeExchange=new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Stone,5) },
                                consumeTime=60f
                            }
                            }
                        }
                        },//-----2
                         
                        {3,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(IngredientKind.LaminateBoard, 20), new VolumeAndCount(IngredientKind.Slate, 20)
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.LaminateBoard,1) },
                                consumeExchange=new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Slate,3),new VolumeAndCount(IngredientKind.Board,5) },
                                consumeTime=30f
                            },
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Stone,1) },
                                consumeTime=26f
                            },
                            }
                            }
                        }
                }
                }//------GameMode.HomeLand
            }
            }
            },//-------ArchitectureKind.Sawmill 伐木場 生產

            { ArchitectureKind.Quarry,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.Production,
            canBuildTerrain= new List<TerrainKind>(){ TerrainKind.Wild },
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<byte, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(IngredientKind.Wood, 15)
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                            new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Stone,1) },
                                consumeTime=7f
                            }
                            }
                        }
                        },//-----1

                        {2,
                            new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(IngredientKind.Stone, 20), new VolumeAndCount(IngredientKind.Wood, 20)
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Slate,1) },
                                consumeExchange=new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Stone,5) },
                                consumeTime=12f
                            }
                            }
                            }

                        },//-----2
                         
                        {3,
                            new ConsumeCondition()
                            {

                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(IngredientKind.Slate, 10), new VolumeAndCount(IngredientKind.LaminateBoard, 10)
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.LaminateBoard,1) },
                                consumeExchange=new List<VolumeAndCount>(){ new VolumeAndCount(IngredientKind.Slate,3),new VolumeAndCount(IngredientKind.Board,5) },
                                consumeTime=15f
                            },
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Stone,1) },
                                consumeTime=5f
                            },


                            }
                        }
                        }
                }
                },//------task mode

                {GameMode.HomeLand,new Dictionary<byte, ConsumeCondition>(){
                        {1, new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(IngredientKind.Stone, 20), new VolumeAndCount(IngredientKind.Wood, 20)
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                            new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Stone,1) },
                                consumeTime=30f
                            }
                            }
                        }
                     },

                        {2,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(IngredientKind.Board, 20)
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Slate,1) },
                                consumeExchange=new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Stone,5) },
                                consumeTime=60f
                            }
                            }
                        }
                        },//-----2
                         
                        {3,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(IngredientKind.Board, 20), new VolumeAndCount(IngredientKind.Slate, 20)
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.LaminateBoard,1) },
                                consumeExchange=new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Slate,3),new VolumeAndCount(IngredientKind.Board,5) },
                                consumeTime=30f
                            },
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Stone,1) },
                                consumeTime=26f
                            },
                            }
                            }
                        }
                }
                }//------GameMode.HomeLand
            }
            }
            },//-------ArchitectureKind.Quarry 採石場 生產
            
            { ArchitectureKind.StoreHouse,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.Store,
            canBuildTerrain= new List<TerrainKind>(){ TerrainKind.All },
            buildAndExchangeCondition=new Dictionary<GameMode,Dictionary<byte, ConsumeCondition> >()
            {
                { GameMode.Task,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                            {
                            levelUpConsume= new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Stone, 20), new VolumeAndCount(IngredientKind.Wood, 20)},
                            }
                        },//-----1

                        {2,new ConsumeCondition()
                            {
                            levelUpConsume= new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Slate, 20), new VolumeAndCount(IngredientKind.Board, 20)},
                            }
                        },//-----2
                         
                        {3, new ConsumeCondition()
                            {
                            levelUpConsume= new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.LaminateBoard, 40)},
                        }
                        },//-----3
                         
                    }
                    },

                { GameMode.HomeLand,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                            {
                            levelUpConsume= new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Stone, 20), new VolumeAndCount(IngredientKind.Wood, 20)},
                            }
                        },//-----1

                        {2, new ConsumeCondition()
                            {
                            levelUpConsume= new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Slate, 40), new VolumeAndCount(IngredientKind.Board, 40)},
                            }
                        },//-----2
                         
                        {3,new ConsumeCondition()
                            {
                            levelUpConsume= new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.LaminateBoard, 100)},
                            }
                        },//-----3
                    }
                    }
                },//---Home Land mode
                }//---task mode
            },//-------ArchitectureKind.StoreHouse 倉庫 儲存

            { ArchitectureKind.Field,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.Production,
            canBuildTerrain= new List<TerrainKind>(){ TerrainKind.Grass },
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<byte, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Stone, count=5 }
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {

                            new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Wheat,1) },
                                consumeTime=30f
                            },
                            new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Apple,1) },
                                consumeTime=20f
                            },
                            new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Chicken,1) },
                                consumeTime=20f
                            },
                            }
                        }
                        },//-----1
                        {2,
                            new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=8 },
                                new VolumeAndCount(){ kind= IngredientKind.Stone, count=7 }
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Tomato,1) },
                                consumeTime=50f
                            },
                                new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Mango,1) },
                                consumeTime=30f
                            }
                            }
                            }
                        },//-----2
                        {3,
                            new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=8 },
                                new VolumeAndCount(){ kind= IngredientKind.Stone, count=7 }
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Rice,1) },
                                consumeTime=80f
                            },
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Pear,1) },
                                consumeTime=60f
                            },
                            }
                        }
                        }
                }
                },//------task mode
                 { GameMode.HomeLand,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Soil, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Stone, count=5 }
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {

                            new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Wheat,1) },
                                consumeTime=30f
                            },
                            new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Apple,1) },
                                consumeTime=20f
                            },

                            }
                        }
                        },//-----1
                        {2,
                            new ConsumeCondition()
                            {
                             levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(){ kind= IngredientKind.Soil, count=10 },
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=3 },
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Tomato,1) },
                                consumeTime=50f
                            },
                                new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Mango,1) },
                                consumeTime=30f
                            }
                            }
                            }
                        },//-----2
                        {3,
                            new ConsumeCondition()
                            {
                             levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(){ kind= IngredientKind.Soil, count=20 },
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=8 },
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Rice,1) },
                                consumeTime=80f
                            },
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Pear,1) },
                                consumeTime=60f
                            },
                            }
                        }
                        }
                }
                }//------GameMode.HomeLand
            }
            }
            },//-------ArchitectureKind.Field 田地 生產

            { ArchitectureKind.Farm,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.Production,
            canBuildTerrain= new List<TerrainKind>(){ TerrainKind.Grass },
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<byte, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Stone, count=5 }
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {

                            new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Pig,1) },
                                consumeTime=30f
                            }
                            }
                        }
                        },//-----1
                        {2,
                            new ConsumeCondition()
                            {
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Cow,1) },
                                consumeTime=50f
                            },
                                new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Chicken,1) },
                                consumeTime=30f
                            }
                            }
                            }
                        },//-----2
                        {3,
                            new ConsumeCondition()
                            {
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Sheep,1) },
                                consumeTime=80f
                            },
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Duck,1) },
                                consumeTime=60f
                            },
                            }
                        }
                        }
                }
                },//------task mode
                 { GameMode.HomeLand,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Soil, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Stone, count=5 }
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {

                            new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Wheat,1) },
                                consumeTime=30f
                            },
                            new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Apple,1) },
                                consumeTime=20f
                            },

                            }
                        }
                        },//-----1
                        {2,
                            new ConsumeCondition()
                            {
                             levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(){ kind= IngredientKind.Soil, count=10 },
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=3 },
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Tomato,1) },
                                consumeTime=50f
                            },
                                new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Mango,1) },
                                consumeTime=30f
                            }
                            }
                            }
                        },//-----2
                        {3,
                            new ConsumeCondition()
                            {
                             levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(){ kind= IngredientKind.Soil, count=20 },
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=8 },
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Rice,1) },
                                consumeTime=80f
                            },
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Pear,1) },
                                consumeTime=60f
                            },
                            }
                        }
                        }
                }
                }//------GameMode.HomeLand
            }
            }
            },//-------ArchitectureKind.Farm 農場 生產

            { ArchitectureKind.MiningField,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.Production,
            canBuildTerrain= new List<TerrainKind>(){ TerrainKind.RockyGround },
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<byte, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.LaminateBoard, count=10 }
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                            new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,1) },
                                consumeTime=10f
                            }
                            }
                        }
                        },//-----1
                        {2,
                            new ConsumeCondition()
                            {
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.CopperStrip,1) },
                                consumeExchange=new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,5) },
                                consumeTime=12f
                            }
                            }
                            }
                        },//-----2
                        {3,
                            new ConsumeCondition()
                            {
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copperwire,3) },
                                consumeExchange=new List<VolumeAndCount>(){ new VolumeAndCount(IngredientKind.CopperStrip,1),new VolumeAndCount(IngredientKind.Board,5) },
                                consumeTime=15f
                            },
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,1) },
                                consumeTime=7f
                            },
                            }
                        }
                        }
                }
                },//------task mode
                {GameMode.HomeLand,new Dictionary<byte, ConsumeCondition>(){
                            {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.LaminateBoard, count=10 }
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                            new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,1) },
                                consumeTime=10f
                            }
                            }
                        }
                        },//-----1
                        {2,
                            new ConsumeCondition()
                            {
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.CopperStrip,1) },
                                consumeExchange=new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,5) },
                                consumeTime=12f
                            }
                            }
                            }
                        },//-----2
                        {3,
                            new ConsumeCondition()
                            {
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copperwire,3) },
                                consumeExchange=new List<VolumeAndCount>(){ new VolumeAndCount(IngredientKind.CopperStrip,1),new VolumeAndCount(IngredientKind.Board,5) },
                                consumeTime=15f
                            },
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,1) },
                                consumeTime=7f
                            },
                            }
                        }
                        }
                }
                }//------GameMode.HomeLand
            }
            }
            },//-------ArchitectureKind.MiningField 採礦場 生產

            { ArchitectureKind.SynthesisTable,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.Fabrication,
            canBuildTerrain= new List<TerrainKind>(){ TerrainKind.Wild,TerrainKind.Grass },
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<byte, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.LaminateBoard, count=10 }
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                            new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,1) },
                                consumeTime=10f
                            }
                            }
                        }
                        },//-----1
                        {2,
                            new ConsumeCondition()
                            {
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.CopperStrip,1) },
                                consumeExchange=new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,5) },
                                consumeTime=12f
                            }
                            }
                            }
                        },//-----2
                        {3,
                            new ConsumeCondition()
                            {
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copperwire,3) },
                                consumeExchange=new List<VolumeAndCount>(){ new VolumeAndCount(IngredientKind.CopperStrip,1),new VolumeAndCount(IngredientKind.Board,5) },
                                consumeTime=15f
                            },
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,1) },
                                consumeTime=7f
                            },
                            }
                        }
                        }
                }
                },//------task mode
                {GameMode.HomeLand,new Dictionary<byte, ConsumeCondition>(){
                            {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.LaminateBoard, count=10 }
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                            new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,1) },
                                consumeTime=10f
                            }
                            }
                        }
                        },//-----1
                        {2,
                            new ConsumeCondition()
                            {
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.CopperStrip,1) },
                                consumeExchange=new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,5) },
                                consumeTime=12f
                            }
                            }
                            }
                        },//-----2
                        {3,
                            new ConsumeCondition()
                            {
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copperwire,3) },
                                consumeExchange=new List<VolumeAndCount>(){ new VolumeAndCount(IngredientKind.CopperStrip,1),new VolumeAndCount(IngredientKind.Board,5) },
                                consumeTime=15f
                            },
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,1) },
                                consumeTime=7f
                            },
                            }
                        }
                        }
                }
                }//------GameMode.HomeLand
            }
            }
            },//-------ArchitectureKind.SynthesisTable 合成台 製作

            { ArchitectureKind.Furnace,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.Fabrication,
            canBuildTerrain= new List<TerrainKind>(){ TerrainKind.Wild,TerrainKind.Grass },
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<byte, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.LaminateBoard, count=10 }
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                            new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,1) },
                                consumeTime=10f
                            }
                            }
                        }
                        },//-----1
                        {2,
                            new ConsumeCondition()
                            {
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.CopperStrip,1) },
                                consumeExchange=new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,5) },
                                consumeTime=12f
                            }
                            }
                            }
                        },//-----2
                        {3,
                            new ConsumeCondition()
                            {
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copperwire,3) },
                                consumeExchange=new List<VolumeAndCount>(){ new VolumeAndCount(IngredientKind.CopperStrip,1),new VolumeAndCount(IngredientKind.Board,5) },
                                consumeTime=15f
                            },
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,1) },
                                consumeTime=7f
                            },
                            }
                        }
                        }
                }
                },//------task mode
                {GameMode.HomeLand,new Dictionary<byte, ConsumeCondition>(){
                            {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.LaminateBoard, count=10 }
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                            new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,1) },
                                consumeTime=10f
                            }
                            }
                        }
                        },//-----1
                        {2,
                            new ConsumeCondition()
                            {
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.CopperStrip,1) },
                                consumeExchange=new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,5) },
                                consumeTime=12f
                            }
                            }
                            }
                        },//-----2
                        {3,
                            new ConsumeCondition()
                            {
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copperwire,3) },
                                consumeExchange=new List<VolumeAndCount>(){ new VolumeAndCount(IngredientKind.CopperStrip,1),new VolumeAndCount(IngredientKind.Board,5) },
                                consumeTime=15f
                            },
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,1) },
                                consumeTime=7f
                            },
                            }
                        }
                        }
                }
                }//------GameMode.HomeLand
            }
            }
            },//-------ArchitectureKind.Furnace 熔爐 製作

            { ArchitectureKind.CuttingMachine,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.Fabrication,
            canBuildTerrain= new List<TerrainKind>(){ TerrainKind.Wild,TerrainKind.Grass },
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<byte, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.LaminateBoard, count=10 }
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                            new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,1) },
                                consumeTime=10f
                            }
                            }
                        }
                        },//-----1
                        {2,
                            new ConsumeCondition()
                            {
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.CopperStrip,1) },
                                consumeExchange=new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,5) },
                                consumeTime=12f
                            }
                            }
                            }
                        },//-----2
                        {3,
                            new ConsumeCondition()
                            {
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copperwire,3) },
                                consumeExchange=new List<VolumeAndCount>(){ new VolumeAndCount(IngredientKind.CopperStrip,1),new VolumeAndCount(IngredientKind.Board,5) },
                                consumeTime=15f
                            },
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,1) },
                                consumeTime=7f
                            },
                            }
                        }
                        }
                }
                },//------task mode
                {GameMode.HomeLand,new Dictionary<byte, ConsumeCondition>(){
                            {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.LaminateBoard, count=10 }
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                            new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,1) },
                                consumeTime=10f
                            }
                            }
                        }
                        },//-----1
                        {2,
                            new ConsumeCondition()
                            {
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.CopperStrip,1) },
                                consumeExchange=new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,5) },
                                consumeTime=12f
                            }
                            }
                            }
                        },//-----2
                        {3,
                            new ConsumeCondition()
                            {
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copperwire,3) },
                                consumeExchange=new List<VolumeAndCount>(){ new VolumeAndCount(IngredientKind.CopperStrip,1),new VolumeAndCount(IngredientKind.Board,5) },
                                consumeTime=15f
                            },
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,1) },
                                consumeTime=7f
                            },
                            }
                        }
                        }
                }
                }//------GameMode.HomeLand
            }
            }
            },//-------ArchitectureKind.CuttingMachine 切割機 製作

            { ArchitectureKind.Kitchen,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.Fabrication,
            canBuildTerrain= new List<TerrainKind>(){ TerrainKind.Wild,TerrainKind.Grass },
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<byte, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                            new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>()
                                {
                                    new VolumeAndCount(IngredientKind.ApplePie,1)
                                },
                                consumeExchange=new List<VolumeAndCount>()
                                {
                                    new VolumeAndCount(IngredientKind.Apple,5) ,
                                    new VolumeAndCount(IngredientKind.Wheat,10)
                                },
                                consumeTime=10f
                             },

                             new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>()
                                {
                                    new VolumeAndCount(IngredientKind.MangoIce,1)
                                },
                                consumeExchange=new List<VolumeAndCount>()
                                {
                                    new VolumeAndCount(IngredientKind.Milk,1) ,
                                    new VolumeAndCount(IngredientKind.Mango,3)
                                },
                                consumeTime=10f
                             },
                             new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>()
                                {
                                    new VolumeAndCount(IngredientKind.FriedEgg,1)
                                },
                                consumeExchange=new List<VolumeAndCount>()
                                {
                                    new VolumeAndCount(IngredientKind.Egg,2) ,
                                },
                                consumeTime=10f
                             },

                            }
                        }
                        },//-----1
                        {2,
                            new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.LaminateBoard, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.CopperStrip, count=5 }
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.ChickenDrumstickRice,1) },
                                consumeExchange=new List<VolumeAndCount>()
                                {
                                    new VolumeAndCount(IngredientKind.Rice,5),
                                    new VolumeAndCount(IngredientKind.ChickenMeat,1),
                                    new VolumeAndCount(IngredientKind.Egg,1)
                                },
                                consumeTime=12f
                            },
                             new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.DuckBreastwithOrangeSauce,1) },
                                consumeExchange=new List<VolumeAndCount>()
                                {
                                    new VolumeAndCount(IngredientKind.Rice,5),
                                    new VolumeAndCount(IngredientKind.Orange,1),
                                    new VolumeAndCount(IngredientKind.DuckMeat,1)
                                },
                                consumeTime=12f
                            }
                            }
                            }
                        },//-----2
                        {3,
                            new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.IronPlate, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.CopperStrip, count=5 }
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                   new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.PorkRibsRice,1) },
                                consumeExchange=new List<VolumeAndCount>()
                                {
                                    new VolumeAndCount(IngredientKind.Rice,5),
                                    new VolumeAndCount(IngredientKind.Pork,1),
                                    new VolumeAndCount(IngredientKind.Egg,1)
                                },
                                consumeTime=12f
                            },
                             new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.RoastPorkRice, 1) },
                                consumeExchange=new List<VolumeAndCount>()
                                {
                                    new VolumeAndCount(IngredientKind.Rice,5),
                                    new VolumeAndCount(IngredientKind.Beef,1),
                                    new VolumeAndCount(IngredientKind.Egg,1)
                                },
                                consumeTime=12f
                            }
                            }
                        }
                        }
                }
                },//------task mode
                {GameMode.HomeLand,new Dictionary<byte, ConsumeCondition>(){
                            {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.LaminateBoard, count=10 }
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                            new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,1) },
                                consumeTime=10f
                            }
                            }
                        }
                        },//-----1
                        {2,
                            new ConsumeCondition()
                            {
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption()
                            {
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.CopperStrip,1) },
                                consumeExchange=new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,5) },
                                consumeTime=12f
                            }
                            }
                            }
                        },//-----2
                        {3,
                            new ConsumeCondition()
                            {
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copperwire,3) },
                                consumeExchange=new List<VolumeAndCount>(){ new VolumeAndCount(IngredientKind.CopperStrip,1),new VolumeAndCount(IngredientKind.Board,5) },
                                consumeTime=15f
                            },
                                new ProductionAndConsumption(){
                                productIngredient =new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Copper,1) },
                                consumeTime=7f
                            },
                            }
                        }
                        }
                }
                }//------GameMode.HomeLand
            }
            }
            },//-------ArchitectureKind.Kitchen 廚房 製作

            { ArchitectureKind.Laboratory,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.Fabrication,
            canBuildTerrain= new List<TerrainKind>(){  TerrainKind.Grass },
            becomeTerrain= TerrainKind.Forest,
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<byte, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.CopperStrip, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Copperwire, count=5 }
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                               new ProductionAndConsumption()
                               {
                                frequency= ProductionAndConsumption.FabricateFrequency.Collaborative,
                                 consumeExchange=new List<VolumeAndCount>()
                                 {
                                     new VolumeAndCount(){  kind= IngredientKind.Copperwire,count=10},
                                     new VolumeAndCount(){  kind= IngredientKind.Opticallenses,count=5},
                                 },
                                  productIngredient=new List<VolumeAndCount>()
                                  {
                                     new VolumeAndCount(){  kind= IngredientKind.Rice,count=1},
                                  }
                               }
                            }
                        }
                        }
                }
                },//------task mode
                {GameMode.HomeLand,new Dictionary<byte, ConsumeCondition>(){
                            {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.LaminateBoard, count=10 }
                            }
                        }
                        }
                }
                }//------GameMode.HomeLand
            }
            }
            },//-------ArchitectureKind.Laboratory  研究室 (製作)

              { ArchitectureKind.RDCenter,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.Fabrication,
            canBuildTerrain= new List<TerrainKind>(){  TerrainKind.Grass },
            becomeTerrain= TerrainKind.Forest,
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<byte, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.CopperStrip, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Copperwire, count=5 }
                            },
                            productionAndConsumptionList=new List<ProductionAndConsumption>()
                            {
                               new ProductionAndConsumption()
                               {
                                frequency= ProductionAndConsumption.FabricateFrequency.Once,
                                 consumeExchange=new List<VolumeAndCount>()
                                 {
                                     new VolumeAndCount(){  kind= IngredientKind.Copperwire,count=10},
                                     new VolumeAndCount(){  kind= IngredientKind.Opticallenses,count=5},
                                 },
                                  productIngredient=new List<VolumeAndCount>()
                                  {
                                     new VolumeAndCount(){  kind= IngredientKind.Mango,count=1},
                                  }
                               }
                            }
                        }
                        }
                }
                },//------task mode
                {GameMode.HomeLand,new Dictionary<byte, ConsumeCondition>(){
                            {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.LaminateBoard, count=10 }
                            }
                        }
                        }
                }
                }//------GameMode.HomeLand
            }
            }
            },//-------ArchitectureKind.RDCenter  研究中心 (製作)

            { ArchitectureKind.Market,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.Sale,
            canBuildTerrain= new List<TerrainKind>(){  TerrainKind.All },
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<byte, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        },//-----1
                        {2,
                            new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.LaminateBoard, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.CopperStrip, count=5 }
                            }
                            }
                        },//-----2
                        {3,
                            new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.IronPlate, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.CopperStrip, count=5 }
                            }
                        }
                        }
                }
                },//------task mode
                {GameMode.HomeLand,new Dictionary<byte, ConsumeCondition>(){
                            {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.LaminateBoard, count=10 }
                            }
                        }
                        },//-----1
                        {2,
                            new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.LaminateBoard, count=10 }
                            }
                            }
                        },//-----2
                        {3,
                            new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.LaminateBoard, count=10 }
                            }
                            }
                        }
                }
                }//------GameMode.HomeLand
            }
            }
            },//-------ArchitectureKind.Market 市場 銷售

            { ArchitectureKind.TreePlantFarm,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.Consume,
            canBuildTerrain= new List<TerrainKind>(){  TerrainKind.Grass, TerrainKind.Wild, TerrainKind.RockyGround },
            becomeTerrain= TerrainKind.Forest,
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<byte, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        }
                }
                },//------task mode
                {GameMode.HomeLand,new Dictionary<byte, ConsumeCondition>(){
                            {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.LaminateBoard, count=10 }
                            }
                        }
                        }
                }
                }//------GameMode.HomeLand
            }
            }
            },//-------ArchitectureKind.TreePlantFarm 植樹場(變樹林)(消耗)

            { ArchitectureKind.ShovelTreeFarm,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.Consume,
            canBuildTerrain= new List<TerrainKind>(){  TerrainKind.Forest },
             becomeTerrain= TerrainKind.Grass,
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<byte, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        }
                }
                },//------task mode
                {GameMode.HomeLand,new Dictionary<byte, ConsumeCondition>(){
                            {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.LaminateBoard, count=10 }
                            }
                        }
                        }
                }
                }//------GameMode.HomeLand
            }
            }
            },//-------ArchitectureKind.ShovelTreeFarm 鏟樹場(變草地)(消耗)

            { ArchitectureKind.GrassPlantFarm,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.Consume,
            canBuildTerrain= new List<TerrainKind>(){  TerrainKind.Wild },
            becomeTerrain= TerrainKind.Grass,
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<byte, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        }
                }
                },//------task mode
                {GameMode.HomeLand,new Dictionary<byte, ConsumeCondition>(){
                            {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.LaminateBoard, count=10 }
                            }
                        }
                        }
                }
                }//------GameMode.HomeLand
            }
            }
            },//-------ArchitectureKind.GrassPlantFarm  植草場(變草地)(消耗)

            { ArchitectureKind.DanceHall,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.ImproveMorale,
            canBuildTerrain= new List<TerrainKind>(){  TerrainKind.Wild },
             extraAdditions=new ExtraAddition[]
             {
              new ExtraAddition()//效果範圍 當前星球
              { 
                addStyle= ExtraAddition.additionStyle.CurrentPlanet,
                initEffectValue=0.3f,
                effectValue=0.2f,
                 addType= ArchitectureType.ImproveMorale,
              },
              new ExtraAddition()// 獎勵範圍 所有星球 ,條件左右都是產能跟製造建築 全球一律 1 4 7 10會加成
              {
                addStyle= ExtraAddition.additionStyle.Global,
                initEffectValue=0.3f,
                effectValue=0.2f,
                 addType= ArchitectureType.ImproveMorale,
                  condition= ExtraAddition.additionCondition.BothSides,
                  conditionArchTypeArr=new ArchitectureType[]
                   { 
                        ArchitectureType.Production,
                        ArchitectureType.Fabrication
                   }
              }
             },
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<byte, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        },
                        {2,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        },
                        {3,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        }
                }
                },//------task mode
                {GameMode.HomeLand,new Dictionary<byte, ConsumeCondition>(){
                            {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.LaminateBoard, count=10 }
                            }
                        }
                        },
                            {2,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        },
                            {3,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        }
                }
                }//------GameMode.HomeLand
            }
            }
            },//-------ArchitectureKind.DanceHall  歌舞廳(提升士氣)

            { ArchitectureKind.GameRoom,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.ImproveSpeed,
            canBuildTerrain= new List<TerrainKind>(){  TerrainKind.Wild },
             extraAdditions=new ExtraAddition[]
             {
              new ExtraAddition()//效果範圍 當前星球
              {
                addStyle= ExtraAddition.additionStyle.CurrentPlanet,
                initEffectValue=0.3f,
                effectValue=0.2f,
                 addType= ArchitectureType.ImproveSpeed,
              },
              new ExtraAddition()// 獎勵範圍 當前星球 ,條件這個星球的所有草地
              {
                addStyle= ExtraAddition.additionStyle.CurrentPlanetLand,
                initEffectValue=0.3f,
                effectValue=0.2f,
                 addType= ArchitectureType.ImproveMorale,
                  condition= ExtraAddition.additionCondition.CurrentPlanet,
                  conditionTerrainKindArr=new TerrainKind[]
                  {
                       TerrainKind.Grass
                  }
              }
             },
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<byte, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        },
                        {2,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        },
                        {3,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        }
                }
                },//------task mode
                {GameMode.HomeLand,new Dictionary<byte, ConsumeCondition>(){
                            {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.LaminateBoard, count=10 }
                            }
                        }
                        },
                            {2,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        },
                            {3,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        }
                }
                }//------GameMode.HomeLand
            }
            }
            },//-------ArchitectureKind.GameRoom  遊戲廳(提升速度)

            { ArchitectureKind.AmusementPark,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.ImproveProduct,
            canBuildTerrain= new List<TerrainKind>(){  TerrainKind.Grass },
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<byte, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        },
                        {2,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        },
                        {3,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        }
                }
                },//------task mode
                {GameMode.HomeLand,new Dictionary<byte, ConsumeCondition>(){
                            {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.LaminateBoard, count=10 }
                            }
                        }
                        },
                            {2,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        },
                            {3,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        }
                }
                }//------GameMode.HomeLand
            }
            }
            },//-------ArchitectureKind.AmusementPark  遊樂園(提升產能)

            { ArchitectureKind.Nightclub,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.ImproveProduct,
            canBuildTerrain= new List<TerrainKind>(){  TerrainKind.All },
             extraAdditions=new ExtraAddition[]
             {
              new ExtraAddition()//效果範圍 當前星球
              {
                addStyle= ExtraAddition.additionStyle.CurrentPlanet,
                initEffectValue=0.3f,
                effectValue=0.2f,
                 addType= ArchitectureType.ImproveSpeed,
              },
              new ExtraAddition()// 獎勵範圍 當前星球 ,條件這個星球的所有草地
              {
                addStyle= ExtraAddition.additionStyle.CurrentPlanetLand,
                initEffectValue=0.3f,
                effectValue=0.2f,
                 addType= ArchitectureType.ImproveMorale,
                  condition= ExtraAddition.additionCondition.Right,
                  conditionTerrainKindArr=new TerrainKind[]
                  {
                       TerrainKind.Forest
                  }
              }
             },
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<byte, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<byte, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        },
                        {2,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        },
                        {3,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        }
                }
                },//------task mode
                {GameMode.HomeLand,new Dictionary<byte, ConsumeCondition>(){
                            {1,new ConsumeCondition()
                            {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.LaminateBoard, count=10 }
                            }
                        }
                        },
                            {2,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        },
                            {3,new ConsumeCondition()
                        {
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ kind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ kind= IngredientKind.Slate, count=5 }
                            }
                        }
                        }
                }
                }//------GameMode.HomeLand
            }
            }
            },//-------ArchitectureKind.Nightclub  夜店(提升產能)

        };

        #region fixed function
        public static ArchitectureInfo GetInfo(this ArchitectureKind kind)
        {
            if (staticArchitectureDictionary.ContainsKey(kind))
                return staticArchitectureDictionary[kind];
            else 
            {
                Debug.LogWarning("未找到建築=>" + kind);
                return default;
            }
        
        }

        /// <summary>
        /// 根據建築的類型尋找對應的資訊
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public static List<ArchitectureInfo> GetArchitectureInfoList(ArchitectureType type)
        {
            
            return staticArchitectureDictionary.Values.Where(dic => dic.type == type).ToList();
        }
        /// <summary>
        /// 根據建築的類型尋找對應的資訊
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public static float GetArchitectureBuildTime(this ArchitectureKind kind, byte level)
        {
            return staticArchitectureDictionary[kind].buildAndExchangeCondition[MUser.curMode][level].buildTime;
        }
        /// <summary>
        /// 根據建築的類型與等級尋找對應的資訊
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public static ConsumeCondition GetArchitectureConsumeInfo(this ArchitectureKind kind, byte level)
        {
            return staticArchitectureDictionary[kind].buildAndExchangeCondition[MUser.curMode][level];
        }
      /*  /// <summary>
        /// 根據建築的類型尋找對應的資訊
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public static ConsumeCondition GetArchitectureConsumeInfo(GameMode mode, ArchitectureKind kind, byte level)
        {
            return staticArchitectureDictionary[kind].buildAndExchangeCondition[mode][level];
        }*/

        /// <summary>
        /// 根據建築的類型尋找對應的資訊
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public static ArchitectureType GetArchitectureType(this ArchitectureKind kind)
        {
            if (staticArchitectureDictionary.ContainsKey(kind))
                return staticArchitectureDictionary[kind].type;
            else return ArchitectureType.None;
        }

        /// <summary>
        /// 獲得該建築的生產陣列
        /// 按照等級，壘加升級的效果
        /// </summary>
        /// <returns></returns>
        public static List<ProductionAndConsumption> GetArchitectureProduceList(this ArchitectureKind kind,byte level)
        {
            List<ProductionAndConsumption> list=new List<ProductionAndConsumption>();

            for (byte i=1;i<=level;i++) 
            {
                var fixedData = kind.GetArchitectureConsumeInfo(i).productionAndConsumptionList;
                if (i == 1)
                    list.AddRange(fixedData);
                else 
                {
                    for (int a = 0; a < fixedData.Count; a++)
                    {
                        ProductionAndConsumption fpac = fixedData[a];
                        ProductionAndConsumption lpac = default;
                        bool isSame = false;
                        int num = 0;
                        for (num=0; num< list.Count; num++)
                        {
                             lpac = list[num];
                            if (fpac == lpac) 
                            { 
                                isSame = true;
                                break;
                            }
                        }

                        if (isSame)
                        {
                            list[num] = fpac;
                        }
                        else
                        {
                            list.Add(fpac);
                        }
                    }
                }
            }
            Debug.Log("成品=>" + JsonConvert.SerializeObject(list));
            return list;
        }


        /// <summary>
        /// 透過建築種類跟等級獲得當下的人口
        /// </summary>
        /// <param name="kind"></param>
        /// <param name="level"></param>
        /// <returns></returns>
        public static byte GetArchitecturePopulationFormLevelOfKind(this ArchitectureKind kind, byte level) 
        {
            if (kind.GetArchitectureType() != ArchitectureType.Production
                && kind.GetArchitectureType() != ArchitectureType.Fabrication)
                return 0;

            byte population = 0;
            var archType = kind.GetArchitectureType();

            var isSpecial = SpecialProductionArchitecture.Contains(kind);

            switch (archType)
            {
                case ArchitectureType.Production:
                case ArchitectureType.Fabrication:

                    if (isSpecial)
                        population = (byte)((Mathf.FloorToInt(level - 1) / 2) + 1);
                    else
                        population = (byte)((Mathf.FloorToInt(level-1)/ 3) +1);


                    break;
            }
            return population<=0?(byte)0:population;
        }

        /// <summary>
        /// 透過建築種類跟等級獲得當下的加成加總
        /// 還沒有乘上實際的加總,單純輸出數值(ex:建築數量，土地數量等),
        /// </summary>
        /// <param name="kind"></param>
        /// <param name="level"></param>
        /// <returns></returns>
        public static List<float> GetArchitectureEffectTotalFormLevelOfKind(this ArchitectureKind kind, byte level)
        {
            if (kind.GetArchitectureType() != ArchitectureType.ImproveMorale
                && kind.GetArchitectureType() != ArchitectureType.ImproveProduct
                && kind.GetArchitectureType() != ArchitectureType.ImproveSpeed)
                return null;
            var extraList = kind.GetInfo().extraAdditions;
            List<float> totals = new List<float>();

            for (int i = 0; i < extraList.Length; i++) 
            {
                var extra=extraList[i];
                totals.Add(extra.EffectValueOfLevel(level));
            }
            return totals;
        }


        /// <summary>
        /// 是否已經是最大等級
        /// </summary>
        /// <param name="kind"></param>
        /// <param name="level"></param>
        /// <returns></returns>
        public static byte MaxLevel(this ArchitectureKind kind )
        {
            
            return (byte)staticArchitectureDictionary[kind].buildAndExchangeCondition[MUser.curMode].Count;
        }

    }

    [Serializable]
    /// <summary>
    /// 存取所有建築可變資訊(等級
    /// ArchitectureFixedData裡的是初始資料,SaveData裡的是玩家的資料
    /// </summary>
    public  struct ArchitectureInfo
    {
        /// <summary>
        /// 建築類型
        /// </summary>
        public ArchitectureType type;
        /// <summary>
        /// 可建造的地形
        /// </summary>
        public List<TerrainKind> canBuildTerrain;
        /// <summary>
        /// 轉換的地貌(給消耗型建築使用)
        /// </summary>
        public TerrainKind becomeTerrain;
        /// <summary>
        /// 建造條件(不同模式的建造條件不同) 消耗與生產條件 
        /// 遊戲模式    等級   對應升級花費  與  生產消耗
        /// </summary>
        public Dictionary<GameMode, Dictionary<byte, ConsumeCondition>> buildAndExchangeCondition;
        /// <summary>
        /// 提升效果建築的加成計算
        /// 等級提升條件(每個加成建築的第一個都是根據等級提升
        /// 剩下的都是關鍵等級
        /// </summary>
        public ExtraAddition[] extraAdditions;

        /// <summary>
        /// 對於建築的說明
        /// </summary>
        public string description;

        /// <summary>
        /// 獲取該建築等級最高上限
        /// </summary>
        /// <returns></returns>
        public int GetLevelCap(GameMode mode)
        {
            return buildAndExchangeCondition[mode].Count;
        }
        /// <summary>
        /// 獲得會出現的材料陣列
        /// </summary>
        /// <returns></returns>
        public List<IngredientKind> TidyUseIngredientAtAll() 
        {
            HashSet<IngredientKind> list=new HashSet<IngredientKind>();
            var curConsumeCondition = buildAndExchangeCondition[MUser.curMode];


            for (int i = 0; i < curConsumeCondition.Count; i++) 
            {
                var condition = curConsumeCondition.Values.ToArray()[i];
                list.AddRange(condition.TidyUseIngredientAtAll());
            }
        
            return list.ToList();
        }

        /// <summary>
        /// 建築材料對應的功能
        /// </summary>
        /// <param name="archInfo"></param>
        /// <returns></returns>
        public List<(ArchitectureType, IngredientKind)> GetArchitectureIngredientFunction()
        {
            HashSet<(ArchitectureType, IngredientKind)> ingreds = new HashSet<(ArchitectureType, IngredientKind)>();

            if (type == ArchitectureType.Fabrication || type == ArchitectureType.Production)
            {
                foreach (var consume in buildAndExchangeCondition[MUser.curMode].Values)

                    if (consume.productionAndConsumptionList != null)
                        foreach (var pac in consume.productionAndConsumptionList)
                        {
                            foreach (var ing in pac.productIngredient.TidyUseIngredientAtAll())
                                ingreds.Add((ArchitectureType.Production, ing));

                            if (pac.consumeExchange != null)
                                foreach (var ing in pac.consumeExchange.TidyUseIngredientAtAll())
                                    ingreds.Add((ArchitectureType.Consume, ing));
                        }
            }
            else
            {
                ingreds.Add((type, IngredientKind.None));
            }
            var ingredLIst = ingreds.ToList();

            ingredLIst.Sort(
                (v1, v2) => {
                    if (v1.Item1 == ArchitectureType.Consume)
                        return 1;
                    return -1;
                });
            return ingredLIst;
        }



        /*public static bool operator !=(ArchitectureInfo a, ArchitectureInfo b)
        {
            return !(a == b);
        }

        public static bool operator ==(ArchitectureInfo a, ArchitectureInfo b)
        {
            return a == b;
        }*/
        //建築做成prefab(每個房子有細節要做微調

        //建造時間
        //所需消耗的材料
        //圖檔路徑?
        //解鎖的條件 等級?材料?任務進度?
        //建築等級
        #endregion

    }

    /*
    /// <summary>
    /// 建築消耗條件
    /// </summary>
    public struct ArchitectureConsumeCondition
    {
        /// <summary>
        /// 建築建造條件
        /// </summary>
        public List<(IngredientKind, byte)> BuildCondtion;

        /// <summary>
        /// 根據不同等級，所獲得的材料與擴充的功能等
        /// byte為等級,List<ConsumeCondition>解鎖功能對應生產與消耗(有可能解鎖複數，修改原本的消耗或時間之類)
        /// </summary>
        public Dictionary<byte, ConsumeCondition> productToLevel;

    }
    */

    [Serializable]
    /// <summary>
    /// 消耗條件與對應生產
    /// </summary>
    public struct ConsumeCondition
    {
        /// <summary>
        /// 建造時間
        /// </summary>
        public float buildTime;

        /// <summary>
        /// 升級消耗(1等的是建造條件)
        /// </summary>
        public List<VolumeAndCount> levelUpConsume;

        /// <summary>
        /// 對應的生產與消耗，附加時間
        /// </summary>
        public List<ProductionAndConsumption> productionAndConsumptionList;

        /// <summary>
        /// 是否可以升等
        /// 可以返回true
        /// </summary>
        public bool CanLevelUp => !levelUpConsume.Any(v => v.count > MUser.mUserData.GetIngredientCount(v.kind));
        /// <summary>
        /// 整理這棟建築這個等級的所有使用的材料
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IngredientKind> TidyUseIngredientAtAll()
        {
            HashSet<IngredientKind> list=new HashSet<IngredientKind>();

            if (productionAndConsumptionList != null && productionAndConsumptionList.Count > 0)
                for (int i = 0; i < productionAndConsumptionList.Count; i++) 
                    list.AddRange(productionAndConsumptionList[i].TidyUseIngredientAtAll());

            return list;
        }


    }

    /// <summary>
    /// 對應生產與消耗
    /// </summary>
    public struct ProductionAndConsumption:IComparer<ProductionAndConsumption>, IComparable<ProductionAndConsumption>
    {
        /// <summary>
        /// 對應生產
        /// </summary>
        public List<VolumeAndCount> productIngredient;

        /// <summary>
        /// 對應消耗
        /// </summary>
        public List<VolumeAndCount> consumeExchange;

        /// <summary>
        /// 消耗時間
        /// </summary>
        public float consumeTime;

        /// <summary>
        /// 製造與消耗統計
        /// </summary>
        public FabricateFrequency frequency;

        /// <summary>
        /// 以主要生產產品為主
        /// </summary>
        /// <returns></returns>
        public IngredientKind GetMainProductionProduct()
        {
            IngredientKind kind = IngredientKind.None;
            if (productIngredient == null || productIngredient.Count <= 0)
            {
                Debug.LogWarning("找不到生產主力產品=>"+JsonConvert.SerializeObject(this));
                return kind;
            }
            else
                kind = productIngredient[0].kind;
            return kind;
        }
        /// <summary>
        /// 主要生產或消耗的材料
        /// </summary>
        /// <returns></returns>
        public IngredientKind GetMainProduct() 
        {
            IngredientKind kind = IngredientKind.None;
            if (consumeExchange != null && consumeExchange.Count > 0)
                kind = productIngredient?.Count <= consumeExchange?.Count ? productIngredient[0].kind : consumeExchange[0].kind;
            else
                kind = productIngredient[0].kind;
            return kind;
        }

        /// <summary>
        /// 整理pac所有使用的材料
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IngredientKind> TidyUseIngredientAtAll() 
        {
            HashSet<IngredientKind>list= new HashSet<IngredientKind>();
            list.AddRange(productIngredient.TidyUseIngredientAtAll());
            list.AddRange(consumeExchange.TidyUseIngredientAtAll());
            return list;
        }

        /// <summary>
        /// 可以製造的次數
        /// </summary>
        public enum FabricateFrequency 
        { 
            /// <summary>
            /// 一次性
            /// (研究室,通常是科技研發畜牧跟農場解鎖)
            /// </summary>
            Once,
            /// <summary>
            /// 協力研發(像世紀帝國蓋房子那樣)
            /// (科技實驗室，衛星，星軌飛船，星軌巴士)可能之後改成火箭有這個功能
            /// </summary>
            Collaborative,
            /// <summary>
            /// 單人
            /// (通常生產，製造，農場培育)
            /// </summary>
            Single
        }
        public static bool operator ==(ProductionAndConsumption a, ProductionAndConsumption b)
        {

            if(a.productIngredient==null||b.productIngredient==null)
                return false;

            var proArrA = a.productIngredient?.Select(v => v.kind).ToArray();
            var proArrB = b.productIngredient?.Select(v => v.kind).ToArray();

            /*  IngredientKind[] conArrA = a.consumeExchange?.Select(v => v.kind).ToArray();
              IngredientKind[] conArrB = b.consumeExchange?.Select(v => v.kind).ToArray();
              if(conArrA==null)conArrA=new IngredientKind[0];
              if(conArrB == null) conArrB = new IngredientKind[0];*/

            var conArrA = a.consumeExchange?.Select(v => v.kind).ToArray() ?? Array.Empty<IngredientKind>();
            var conArrB = b.consumeExchange?.Select(v => v.kind).ToArray() ?? Array.Empty<IngredientKind>();

            return proArrA.SequenceEqual(proArrB) && conArrA.SequenceEqual(conArrB);
        }

        public static bool operator !=(ProductionAndConsumption a, ProductionAndConsumption b)
        {
            if (a.productIngredient == null || b.productIngredient == null)
                return false;

            var proArrA = a.productIngredient?.Select(v => v.kind).ToArray();
            var proArrB = b.productIngredient?.Select(v => v.kind).ToArray();

            var conArrA = a.consumeExchange?.Select(v => v.kind).ToArray() ?? Array.Empty<IngredientKind>();
            var conArrB = b.consumeExchange?.Select(v => v.kind).ToArray() ?? Array.Empty<IngredientKind>();
            return proArrA.SequenceEqual(proArrB) && conArrA.SequenceEqual(conArrB);
        }

        public override bool Equals(object obj)
        {
            if (!(obj is ProductionAndConsumption other))
                return false;

            return this == other;
        }

        public override int GetHashCode()
        {
            // 注意：SequenceEqual 比較內容，但 GetHashCode 只取部分代表值
            int hash = 17;

            if (productIngredient != null)
            {
                foreach (var item in productIngredient)
                    hash = hash * 31 + item.kind.GetHashCode();
            }

            if (consumeExchange != null)
            {
                foreach (var item in consumeExchange)
                    hash = hash * 31 + item.kind.GetHashCode();
            }

            return hash;
        }
        public int CompareTo(ProductionAndConsumption other)
        {

            if (this==other) return 0;
            if (this.GetMainProductionProduct() > other.GetMainProductionProduct())
                return 1;
            else
                return -1;
        }
        public int Compare(ProductionAndConsumption a, ProductionAndConsumption b)
        {

            if (a == b) return 0;
            if (a.GetMainProductionProduct() > b.GetMainProductionProduct())
                return 1;
            else
                return -1;
        }

    }

    /// <summary>
    /// 記錄量價(為了方便json顯示)
    /// </summary>
    public struct VolumeAndCount
    {
        /// <summary>
        /// 物品種類
        /// </summary>
        public IngredientKind kind;
        /// <summary>
        /// 數量
        /// </summary>
        public int count;


        public VolumeAndCount(IngredientKind _kind, int _count)
        {
            kind = _kind;
            count = _count;
        }

    }

    /// <summary>
    /// 提升類建築額外加成
    /// </summary>
    public struct ExtraAddition 
    {
        /// <summary>
        /// 加成類型
        /// </summary>
        public additionStyle addStyle;

        /// <summary>
        /// 加成的值的類型
        /// </summary>
        public ArchitectureType addType;

        /// <summary>
        /// 初始加成值
        /// </summary>
        public float initEffectValue;
        /// <summary>
        /// 每次升級加成值
        /// </summary>
        public float effectValue;

        /// <summary>
        /// 加成條件
        /// </summary>
        public additionCondition condition;

        /// <summary>
        /// 條件地形  (也是根據數量*上數值的條件
        /// </summary>
        public TerrainKind[] conditionTerrainKindArr;
        /// <summary>
        /// 條件建築類型 (也是根據數量*上數值的條件
        /// </summary>
        public ArchitectureType[] conditionArchTypeArr;

        /// <summary>
        /// 功能介紹
        /// ex 需求條件:左邊建築類行為(生產，製造)當前星球的每棟(生產,製造)類型建築增加士氣0.5
        /// </summary>
        /// <param name="level"></param>
        /// <returns></returns>
        public async UniTask  Introduce(byte level,Action<string>cb)
        {
            List<UniTask> list = new List<UniTask>();

            StringBuilder Build = new StringBuilder();
            string[] strArr = Enumerable.Repeat("", 20).ToArray();
            string[] formatArr = null;//因應format需求 需要format的count到結束的count
            int count = 0;

            if (condition != additionCondition.None) 
            {

                list.Add(UICodeName.RequirementsConditions.eTranslate(str => strArr[count]=str.SetColorGradientLabel( ColorGradient.YellowToOrangeVer)));
                count++;
                var cond = (UICodeName)Enum.Parse(typeof(UICodeName), condition.ToString());
                list.Add(cond.eTranslate(str => strArr[count] = str));
                count ++;
                list.Add( JoinConditionKindString(strArr,count, _count => count = _count));
                strArr[count-1] += "\n\n";
                list.Add(UICodeName.AfterAchieveCondition.eTranslate(str => strArr[count] = str.SetColorGradientLabel(ColorGradient.YellowToOrangeVer)));
                count++;

            }
            
            var style = (UICodeName)Enum.Parse(typeof(UICodeName), addStyle.ToString());
            list.Add(style.eTranslate(str => strArr[count] = str));
            count++;
            switch (addStyle) 
            {
                case additionStyle.GlobalLand:
                case additionStyle.CurrentPlanetLand:
                case additionStyle.GlobalArchType:
                case additionStyle.CurrentPlanetArchType:
                     formatArr = Enumerable.Repeat("", 5).ToArray();//因應format需求 需要format的count到結束的count
                    list.Add( JoinConditionKindString(formatArr,0, null,false));
                    break;
            }
            list.Add(addType.eTranslate(str => strArr[count] = str));
            count++;
            strArr[count] = EffectValueOfLevel(level).ToString().SetColorGradientLabel( ColorGradient.LToDBlueVer);
            count++;

            await UniTask.WhenAll(list);

           // Debug.Log("測試2=>"+JsonConvert.SerializeObject(strArr));

            for (int i=0;i<strArr.Length;i++)
            {
                Build.Append(strArr[i]);
            }

            if (formatArr != null)
                cb( string.Format(Build.ToString(), formatArr));
            else
                cb(Build.ToString());
        }

       
        /// <summary>
        /// 傳入條件類型
        /// </summary>
        /// <returns></returns>
        private async UniTask JoinConditionKindString(string[] strArr,int startIndex,Action<int> cb,bool needTitle=true)
        {
            List<UniTask>list= new List<UniTask>(); 
            int count = startIndex;
            if (conditionTerrainKindArr != null || conditionArchTypeArr != null)
            {
                UICodeName type = conditionTerrainKindArr != null ? UICodeName.TerrainTypeIs : UICodeName.ArchitectureTypeIs;
                if (needTitle)
                {
                    list.Add(type.eTranslate(str => strArr[count] = str));
                    count++;
                }

                switch (type)
                {
                    case UICodeName.TerrainTypeIs:
                        for (int i = 0; i < conditionTerrainKindArr.Length; i++)
                        {
                            var terrain = conditionTerrainKindArr[i];
                            list.Add(terrain.eTranslate(str => strArr[count] = str.SetColorGradientLabel( ColorGradient.LToDGreenVer)));
                            count++;
                        }

                        break;
                    case UICodeName.ArchitectureTypeIs:
                        for (int i = 0; i < conditionArchTypeArr.Length; i++)
                        {
                            var archType = conditionArchTypeArr[i];
                            list.Add(archType.eTranslate(str => strArr[count] = str.SetColorGradientLabel(ColorGradient.LToDGreenVer)));
                            count++;
                        }
                        break;
                }
            }
            cb?.Invoke(count);
            await UniTask.WhenAll(list);
        }
        /// <summary>
        /// 根據等級計算條件通過的基礎加乘
        /// </summary>
        /// <param name="level"></param>
        /// <returns></returns>
        public float EffectValueOfLevel(byte level) 
        {
            var value = addStyle switch
            {
                ExtraAddition.additionStyle.Global => initEffectValue + effectValue * (level - 1),
                ExtraAddition.additionStyle.GlobalArchType => initEffectValue + effectValue * Mathf.FloorToInt((level - 1) / 3),
                ExtraAddition.additionStyle.GlobalLand => initEffectValue + effectValue * Mathf.FloorToInt((level - 1) / 3),
                ExtraAddition.additionStyle.CurrentPlanet => initEffectValue + effectValue * (level - 1),
                ExtraAddition.additionStyle.CurrentPlanetArchType => initEffectValue + effectValue * Mathf.FloorToInt((level - 1) / 3),
                ExtraAddition.additionStyle.CurrentPlanetLand => initEffectValue + effectValue * Mathf.FloorToInt((level - 1) / 3),
                _ => 0
            };

            return value;

        }


        /// <summary>
        /// 加成形式
        /// </summary>
        public enum additionStyle
        {
            /// <summary>
            /// 無 偵錯用
            /// </summary>
            None,
            /// <summary>
            /// 全域
            /// </summary>
            Global,
            /// <summary>
            /// 當前星球(通常是這個)
            /// </summary>
            CurrentPlanet,
            /// <summary>
            /// 全球每個建築類型的加成
            /// ex:條件是產能建築 那就每個星球的產能星球*效果
            /// </summary>
            GlobalArchType,
            /// <summary>
            /// 當前每個建築類型的加成
            /// </summary>
            CurrentPlanetArchType,
            /// <summary>
            /// 全球每個地形類型的加成
            /// ex:條件是地形類型 那就每個星球的地形類型效果
            /// </summary>
            GlobalLand,
            /// <summary>
            /// 當前每個地形類型的加成
            /// </summary>
            CurrentPlanetLand,

        }
        /// <summary>
        /// 加成判斷
        /// </summary>
        public enum additionCondition 
        { 
            /// <summary>
            /// 無條件 建造直接算加成
            /// </summary>
            None,
            /// <summary>
            /// 全域
            /// </summary>
            Global,
            /// <summary>
            /// 當前星球
            /// </summary>
            CurrentPlanet,
            /// <summary>
            /// 腳下
            /// </summary>
            Present,
            /// <summary>
            /// 左
            /// </summary>
            Left,
            /// <summary>
            /// 右
            /// </summary>
            Right,
            /// <summary>
            /// 兩邊
            /// </summary>
            BothSides,
            /// <summary>
            /// 兩邊其中一邊有就可以
            /// </summary>
            BothSidesOfOne,
        }
    }


    #region enum類型
    /// <summary>
    /// 每個建築  ex:sawmill (伐木場)
    /// </summary>
    public enum ArchitectureKind
    {
        /// <summary>
        /// 無
        /// </summary>
        None,
        /// <summary>
        /// 建造中的建築
        /// 可以規避能力加成，避免建造中也可生產能力
        /// </summary>
        BuildingConstruction,
        /// <summary>
        /// 火箭，民防，倉庫(儲存)
        /// </summary>
        House,
        /// <summary>
        /// 伐木場(生產)
        /// </summary>
        Sawmill,
        /// <summary>
        /// 採石場(生產)
        /// </summary>
        Quarry,
        /// <summary>
        /// 倉庫(儲存)
        /// </summary>
        StoreHouse,
        /// <summary>
        /// 田地(生產)
        /// </summary>
        Field,
        /// <summary>
        /// 農場(生產)
        /// </summary>
        Farm,
        /// <summary>
        /// 果園(生產)
        /// </summary>
        Orchard,
        /// <summary>
        /// 採礦場(生產)
        /// </summary>
        MiningField,
        /// <summary>
        /// 合成台(製作)
        /// </summary>
        SynthesisTable,
        /// <summary>
        /// 熔爐(製作)
        /// </summary>
        Furnace,
        /// <summary>
        /// 切割機(製作)
        /// </summary>
        CuttingMachine,
        /// <summary>
        /// 廚房(製作)
        /// </summary>
        Kitchen,
        /// <summary>
        /// 市場(儲存功能， 交易用)(儲存)
        /// </summary>
        Market,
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
        DetectionMachine,
        /// <summary>
        /// 植樹場(變樹林)(消耗)
        /// </summary>
        TreePlantFarm,
        /// <summary>
        /// 鏟樹場(變草地)(消耗)
        /// </summary>
        ShovelTreeFarm,
        /// <summary>
        /// 植草場(變草地)(消耗)
        /// </summary>
        GrassPlantFarm,
        /// <summary>
        /// 實驗室(消耗)
        /// </summary>
        Laboratory,
        /// <summary>
        /// 研發中心(消耗)
        /// </summary>
        RDCenter,
        /// <summary>
        /// 歌舞廳(提升士氣)
        /// </summary>
        DanceHall,
        /// <summary>
        /// 遊戲廳(提升速度)
        /// </summary>
        GameRoom,
        /// <summary>
        /// 遊樂園(提升產能)
        /// </summary>
        AmusementPark,
        /// <summary>
        /// 夜店(提升產能)
        /// </summary>
        Nightclub,

        #region 特殊(少數關卡或家園星球才有)
        /// <summary>
        /// 台北101(裝飾)
        /// </summary>
        Taipel101,

        #endregion

    }

    /// <summary>
    /// 建築類型
    /// </summary>
    public enum ArchitectureType
    {
        /// <summary>
        /// 無
        /// </summary>
        None,

        /// <summary>
        /// 生產
        /// </summary>
        Production,
        /// <summary>
        /// 製造，合成
        /// </summary>
        Fabrication,

        /// <summary>
        /// 改造消耗型(改造地貌，研究室，研發室
        /// </summary>
        Consume,

        /// <summary>
        /// 儲存    增加人口?
        /// </summary>
        Store,

        /// <summary>
        /// 提升士氣(角色偷懶,怠惰減緩)
        /// </summary>
        ImproveMorale,
        /// <summary>
        /// 提升產能(生產速度)
        /// </summary>
        ImproveProduct,
        /// <summary>
        /// 提升速度(走路速度,建造速度)
        /// </summary>
        ImproveSpeed,

        /// <summary>
        /// 裝飾
        /// </summary>
        Decorate,

        /// <summary>
        /// 銷售(市場)升級能增加更新時間跟打折
        /// </summary>
        Sale,

    }
    /// <summary>
    /// 建築的附加能力(通常會隨等級提升而擁有
    /// 好像不需要，因為可以通過數值判斷
    /// </summary>
    public enum ArchitectureAdditionEffect
    {
        /// <summary>
        /// 增加效率(提供士氣，運送速度，運貨量等
        /// </summary>
        Efficiency,

        /// <summary>
        /// 增加建築工作人口
        /// </summary>
        PopulationGrowth,
        /// <summary>
        /// 種植或畜牧欄位增加
        /// </summary>
        AddField,
        /// <summary>
        /// 增加物件兌換的總類(ex:1等只有木板，2等有加強木板...等等)或修改已有物品的數值
        /// </summary>
        AddProductKindOrModificationConsumeValue,
        /// <summary>
        /// 減少製造時間
        /// </summary>
        ReducedManufactureTime,
        /// <summary>
        /// 減少生產時間
        /// </summary>
        ReducedProductionTime,
        /// <summary>
        /// 增加產能
        /// </summary>
        IncreasedProduction,
        /// <summary>
        /// 減少消耗
        /// </summary>
        ReduceConsume

    }
    #endregion




}