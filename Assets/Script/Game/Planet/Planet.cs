using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Rendering;
using Cysharp.Threading.Tasks;
using PlantPlanet.Support;
using UnityEngine.UI;


namespace PlantPlanet.Game
{

    /// <summary>
    /// 星球的數據,生成土地,npc,自然建築或原本建築
    /// 可與每個土地角度
    /// </summary>
    
    public class Planet : MonoBehaviour
    {
        /// <summary>
        /// 星球上的土地列表(有哪些土地?
        /// </summary>
        /// 
       public List<PieceLand> pieceLIst=new List<PieceLand>();
        /// <summary>
        /// 星球的土地面積
        /// </summary>
        public int size = 0;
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
            int sizeRange=UnityEngine.Random.Range(2, 3);
            size = sizeRange * 4;
            var radian = 360 / size;
            //Sprite resQuestMask = null;

            //Assets/Application/Game/Planet/Image/Piece/Mask/Radian45.png
            GameObject piece =null;
            await LoadAssetManager.LoadAsset<GameObject>(ResourcesPath.PrefabPath+ "Piece/Piece_.prefab", res => piece = res);

            //await LoadAssetManager.LoadAsset<Sprite>("Assets/Application/Game/Planet/Image/Piece/Mask/Radian45.png", res => resQuestMask = res);
            //Assets/Application/Game/Planet/Image/Piece/Mask/Circle.png

            for (int i=0;i<size;i++) 
            { 
               int mAngle=radian * i;

                //GameObject sp = new GameObject("Piece_" + i, typeof(PieceLand), typeof(SpriteRenderer),typeof(SpriteMask),typeof(SortingGroup));
                GameObject sp = Instantiate(piece);
                sp.transform.SetParent(transform);
                sp.transform.eulerAngles =new Vector3(0,0,mAngle);
                PieceLand pl = sp.GetComponent<PieceLand>();
                var colorRange = UnityEngine.Random.Range(0, 5);

                await pl.Init
                    (
                    new PieceLand.PieceLandData(
                        colorRange, 
                        new IngredientData(IngredientKind.Wood, 1),
                        mAngle,
                        radian,
                        mFunc.OpenCreateArchitectureListPopup
                        )
                    );

                pieceLIst.Add(pl);

            }



        }
        public struct PlanetFunc 
        {
            /// <summary>
            /// 點選土地
            /// </summary>
            public Func<PieceLand, UniTask> OpenCreateArchitectureListPopup;
        }



    }//--class



}//-- PlantPlanet.Game
