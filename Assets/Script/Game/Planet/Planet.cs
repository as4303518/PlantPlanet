using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Rendering;
using Cysharp.Threading.Tasks;
using PlantPlanet.Support;
using UnityEngine.UI;
using Common.Support;


namespace PlantPlanet.Game
{

    /// <summary>
    /// 星球的數據,生成土地,npc,自然建築或原本建築
    /// 可與每個土地角度
    /// </summary>
    
    public class Planet : PoolObject
    {
        /// <summary>
        /// 星球上的土地列表(有哪些土地?
        /// </summary>
        /// 
       public List<PieceLand> pieceLIst=new List<PieceLand>();
        /// <summary>
        /// 星球的土地面積(有幾塊土地
        /// </summary>
        public int Size => pieceLIst.Count;
        /// <summary>
        /// 當前弧度
        /// </summary>
        public int Radian => 360 / Size;
        /// <summary>
        /// 方法腳本
        /// </summary>
        private PlanetFunc mFunc;


        //生成星球後 必須讓data知道現在的星球是指這個(可能會生成一個地球篩選器腳本,可以拿到當下星球的所有資料
        public async UniTask Init(PlanetFunc _mfunc)
        {
            mFunc = _mfunc;
            await CreatePiece();
        }


        /// <summary>
        /// 生成土地
        /// </summary>
        /// <returns></returns>
        public async UniTask CreatePiece()
        {
            var size = (int)mFunc.size;
            var radian = 360 / size;

            for (int i=0;i<size;i++) 
            { 
               int mAngle=radian * i;
                
                PoolObject sp = this.Spawn(PoolObjectType.Piece_);
                sp.transform.SetParentAndInit(transform);
                PieceLand pl = sp.GetComponent<PieceLand>();
                var terrainRange = UnityEngine.Random.Range(2, 7);

                await pl.Init
                    (
                    new PieceLand.PieceLandData() 
                    {
                     landType= (TerrainKind)Enum.ToObject(typeof(TerrainKind), terrainRange),
                      angleToZ=mAngle,
                      radian=radian,
                       


                    },
                    new PieceLand.PieceLandFunc
                    (
                        mFunc.OpenCreateArchitectureListPopup,
                        mFunc.OpenCorrespondArchitecturePopup,
                        mFunc.OpenArchInfoPopup
                    )
                    );

                pieceLIst.Add(pl);

            }
        }


        /// <summary>
        /// 星期數據
        /// </summary>
        public struct PlanetData 
        {
            /// <summary>
            /// 土地數據
            /// </summary>
            public List<PieceLand.PieceLandData> landDataList;
        
        
        
        
        
        
        
        }


        public struct PlanetFunc 
        {
            /// <summary>
            /// 點選土地(沒建築時)
            /// </summary>
            public Func<PieceLand, UniTask> OpenCreateArchitectureListPopup;
            /// <summary>
            /// 點選土地(有建築時)
            /// </summary>
            public Func<Architecture, UniTask> OpenCorrespondArchitecturePopup;
            /// <summary>
            /// 點選土地(有建築時)
            /// </summary>
            public Func<PieceLand,Architecture, UniTask> OpenArchInfoPopup;
            /// <summary>
            /// 顯示有幾塊土地
            /// </summary>
            public PlanetSize size;

            /// <summary>
            /// 星球大小
            /// </summary>
            public enum PlanetSize
            {
                /// <summary>
                /// 弧度45 8片土地
                /// </summary>
                PieceOf8 = 8,
                /// <summary>
                /// 弧度36 10片土地
                /// </summary>
                PieceOf10 = 10,
                /// <summary>
                /// 弧度30 12片土地
                /// </summary>
                PieceOf12 = 12,
                /// <summary>
                /// 弧度24 15片土地
                /// </summary>
                PieceOf15 = 15,

            }
        }



    }//--class



}//-- PlantPlanet.Game
