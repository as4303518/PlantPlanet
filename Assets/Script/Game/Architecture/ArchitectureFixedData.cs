using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;
using PlantPlanet.User;
using Cysharp.Threading.Tasks;
using PlantPlanet.Support;
using System.IO;
using Unity.VisualScripting;


namespace PlantPlanet.Game
{
    public  class ArchitectureFixedData
    {
        // Start is called before the first frame update
        /// <summary>
        /// (暫定靜態資料)建築的詳細資訊
        /// </summary>
        public static  Dictionary<ArchitectureKind, ArchitectureInfo> staticArchitectureDictionary = new Dictionary<ArchitectureKind, ArchitectureInfo>()
        {

            { ArchitectureKind.Housing,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.Store,
            canBuildTerrain= new List<LandKind>(){ LandKind.All },
            buildAndExchangeCondition=new Dictionary<GameMode,Dictionary<uint, ConsumeCondition> >()
            {
                { GameMode.Task,new Dictionary<uint, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                            {
                            additionEffect= ArchitectureAdditionEffect.PopulationGrowth,
                            effecience=1,
                            levelUpConsume= new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Stone, 20), new VolumeAndCount(IngredientKind.Wood, 20)},
                            }
                        },//-----1

                        {2,new ConsumeCondition()
                            {
                            additionEffect= ArchitectureAdditionEffect.PopulationGrowth,
                            effecience=1,
                            levelUpConsume= new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Slate, 20), new VolumeAndCount(IngredientKind.Board, 20)},
                            }
                        },//-----2
                         
                        {3, new ConsumeCondition()
                            {
                            additionEffect= ArchitectureAdditionEffect.PopulationGrowth,
                            effecience=1,
                            levelUpConsume= new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.LaminateBoard, 40)},

                        }
                        },//-----3
                         
                    }
                    },

                { GameMode.HomeLand,new Dictionary<uint, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                            {
                            additionEffect= ArchitectureAdditionEffect.PopulationGrowth,
                            levelUpConsume= new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Stone, 20), new VolumeAndCount(IngredientKind.Wood, 20)},
                            }
                        },//-----1

                        {2, new ConsumeCondition()
                            {
                            additionEffect= ArchitectureAdditionEffect.PopulationGrowth,
                            levelUpConsume= new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.Slate, 40), new VolumeAndCount(IngredientKind.Board, 40)},
                            }
                        },//-----2
                         
                        {3,new ConsumeCondition()
                            {
                            additionEffect= ArchitectureAdditionEffect.PopulationGrowth,
                            levelUpConsume= new List<VolumeAndCount>(){new VolumeAndCount(IngredientKind.LaminateBoard, 100)},
                            }
                        },//-----3
                         
                    }
                    }
                },//---Home Land mode

                }//---task mode
            },//-------ArchitectureKind.StoreHouse 倉庫

            { ArchitectureKind.Quarry,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.Production,
            canBuildTerrain= new List<LandKind>(){ LandKind.Grass },
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<uint, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<uint, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                            {
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            levelUpConsume=new List<VolumeAndCount>()
                            {

                            },
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            productionAndConsumption=new List<ProductionAndConsumption>()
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

                {GameMode.HomeLand,new Dictionary<uint, ConsumeCondition>(){
                        {1, new ConsumeCondition()
                            {
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
            },//-------ArchitectureKind.Quarry 採石場

            { ArchitectureKind.Sawmill,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.Production,
            canBuildTerrain= new List<LandKind>(){ LandKind.Grass },
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<uint, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<uint, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                            {
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                            },
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                {GameMode.HomeLand,new Dictionary<uint, ConsumeCondition>(){
                        {1, new ConsumeCondition()
                            {
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
            },//-------ArchitectureKind.Sawmill 伐木場

            { ArchitectureKind.MiningField,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.Fabrication,
            canBuildTerrain= new List<LandKind>(){ LandKind.Mine },
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<uint, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<uint, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                            {
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ ingredientKind= IngredientKind.LaminateBoard, count=10 }
                            },
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                {GameMode.HomeLand,new Dictionary<uint, ConsumeCondition>(){
                            {1,new ConsumeCondition()
                            {
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ ingredientKind= IngredientKind.LaminateBoard, count=10 }
                            },
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
            },//-------ArchitectureKind.MiningField 礦場

            { ArchitectureKind.Field,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.Production,
            canBuildTerrain= new List<LandKind>(){ LandKind.Grass },
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<uint, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<uint, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                            {
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ ingredientKind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ ingredientKind= IngredientKind.Stone, count=5 }
                            },
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                 { GameMode.HomeLand,new Dictionary<uint, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                            {
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ ingredientKind= IngredientKind.Soil, count=5 },
                                new VolumeAndCount(){ ingredientKind= IngredientKind.Stone, count=5 }
                            },
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                             levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(){ ingredientKind= IngredientKind.Soil, count=10 },
                                new VolumeAndCount(){ ingredientKind= IngredientKind.Board, count=3 },
                            },
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                             levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(){ ingredientKind= IngredientKind.Soil, count=20 },
                                new VolumeAndCount(){ ingredientKind= IngredientKind.Board, count=8 },
                            },
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
            },//-------ArchitectureKind.Field 田地

            { ArchitectureKind.Farm,
                new ArchitectureInfo( )
            {
            type= ArchitectureType.Production,
            canBuildTerrain= new List<LandKind>(){ LandKind.Grass },
            buildAndExchangeCondition=new Dictionary<GameMode, Dictionary<uint, ConsumeCondition>>()
            {
                { GameMode.Task,new Dictionary<uint, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                            {
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ ingredientKind= IngredientKind.Board, count=5 },
                                new VolumeAndCount(){ ingredientKind= IngredientKind.Stone, count=5 }
                            },
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                            additionEffect= ArchitectureAdditionEffect.AddField,
                            effecience=1,
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                 { GameMode.HomeLand,new Dictionary<uint, ConsumeCondition>(){
                        {1,new ConsumeCondition()
                            {
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                            levelUpConsume=new List<VolumeAndCount>()
                            {
                                new VolumeAndCount(){ ingredientKind= IngredientKind.Soil, count=5 },
                                new VolumeAndCount(){ ingredientKind= IngredientKind.Stone, count=5 }
                            },
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                             levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(){ ingredientKind= IngredientKind.Soil, count=10 },
                                new VolumeAndCount(){ ingredientKind= IngredientKind.Board, count=3 },
                            },
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
                            additionEffect= ArchitectureAdditionEffect.AddProductKindOrModificationConsumeValue,
                             levelUpConsume=new List<VolumeAndCount>()
                            {
                                  new VolumeAndCount(){ ingredientKind= IngredientKind.Soil, count=20 },
                                new VolumeAndCount(){ ingredientKind= IngredientKind.Board, count=8 },
                            },
                            productionAndConsumption=new List<ProductionAndConsumption>()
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
            },//-------ArchitectureKind.Field 田地


        };

        /// <summary>
        /// (未來json匯入時的資料庫)建築的詳細資訊
        /// </summary>
        public Dictionary<ArchitectureKind, ArchitectureInfo> ArchitectureDictionary = new Dictionary<ArchitectureKind, ArchitectureInfo>();


        /// <summary>
        /// 根據建築的類型尋找對應的資訊
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public   List<ArchitectureInfo> GetArchitectureInfo(ArchitectureType type)
        {

            return staticArchitectureDictionary.Values.Where(dic => dic.type == type).ToList();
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
        public List<LandKind> canBuildTerrain;
        /// <summary>
        /// 建造條件(不同模式的建造條件不同) 消耗與生產條件 
        /// 遊戲模式    等級   對應升級花費  與  生產消耗
        /// </summary>
        public Dictionary<GameMode, Dictionary<uint, ConsumeCondition>> buildAndExchangeCondition;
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
        public List<(IngredientKind, uint)> BuildCondtion;

        /// <summary>
        /// 根據不同等級，所獲得的材料與擴充的功能等
        /// uint為等級,List<ConsumeCondition>解鎖功能對應生產與消耗(有可能解鎖複數，修改原本的消耗或時間之類)
        /// </summary>
        public Dictionary<uint, ConsumeCondition> productToLevel;

    }
    */

    [Serializable]
    /// <summary>
    /// 消耗條件與對應生產
    /// </summary>
    public struct ConsumeCondition
    {
        /// <summary>
        /// 附加效果功能
        /// </summary>
        public ArchitectureAdditionEffect additionEffect;
        /// <summary>
        /// 效率
        /// </summary>
        public float effecience;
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
        public List<ProductionAndConsumption> productionAndConsumption;

    }

    /// <summary>
    /// 對應生產與消耗
    /// </summary>
    public struct ProductionAndConsumption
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

    }
    /// <summary>
    /// 記錄量價(為了方便json顯示)
    /// </summary>
    public struct VolumeAndCount
    {
        /// <summary>
        /// 物品種類
        /// </summary>
        public IngredientKind ingredientKind;
        /// <summary>
        /// 數量
        /// </summary>
        public int count;
        public VolumeAndCount(IngredientKind kind, int _count)
        {
            ingredientKind = kind;
            count = _count;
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
        /// 火箭，民防，倉庫
        /// </summary>
        Housing,
        /// <summary>
        /// 伐木場
        /// </summary>
        Sawmill,
        /// <summary>
        /// 採石場
        /// </summary>
        Quarry,
        /// <summary>
        /// 倉庫
        /// </summary>
        StoreHouse,
        /// <summary>
        /// 田地
        /// </summary>
        Field,
        /// <summary>
        /// 農場
        /// </summary>
        Farm,
        /// <summary>
        /// 廚房
        /// </summary>
        Restaurant,
        /// <summary>
        /// 採礦場
        /// </summary>
        MiningField,
        /// <summary>
        /// 植樹場(變樹林)
        /// </summary>
        TreePlantFarm,
        /// <summary>
        /// 鏟樹場(變草地)
        /// </summary>
        ShovelTreeFarm,
        /// <summary>
        /// 植草場(變草地)
        /// </summary>
        GrassPlantFarm,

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
        /// 改造消耗型(改造地貌，改造完消失，所以沒有升級這種事情
        /// </summary>
        Consume,
        /// <summary>
        /// 儲存
        /// </summary>
        Store,
        /// <summary>
        /// 提升士氣(產能+速度)
        /// </summary>
        ImproveMorale,
        /// <summary>
        /// 提升產能
        /// </summary>
        ImproveProduct,
        /// <summary>
        /// 提升速度
        /// </summary>
        ImproveSpeed,
        /// <summary>
        /// 裝飾
        /// </summary>
        Decorate,

    }
    /// <summary>
    /// 建築的附加能力(通常會隨等級提升而擁有
    /// </summary>
    public enum ArchitectureAdditionEffect
    {
        /// <summary>
        /// 增加物件兌換的總類(ex:1等只有木板，2等有加強木板...等等)或修改已有物品的數值
        /// </summary>
        AddProductKindOrModificationConsumeValue,
        /// <summary>
        /// 增加建築工作人口
        /// </summary>
        PopulationGrowth,
        /// <summary>
        /// 減少製造時間
        /// </summary>
        ReducedManufactureTime,
        /// <summary>
        /// 減少生產時間
        /// </summary>
        ReducedProductionTime,
        /// <summary>
        /// 增加效率(提供士氣，運送速度，運貨量等
        /// </summary>
        Efficiency,
        /// <summary>
        /// 增加產能
        /// </summary>
        IncreasedProduction,
        /// <summary>
        /// 減少消耗
        /// </summary>
        ReduceConsume,
        /// <summary>
        /// 種植或畜牧欄位增加
        /// </summary>
        AddField,
    }
    #endregion




}