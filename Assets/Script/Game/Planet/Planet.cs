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

        //生成星球後 必須讓data知道現在的星球是指這個(可能會生成一個地球篩選器腳本,可以拿到當下星球的所有資料

        public async UniTask Init()
        {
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
            var angleVal = 360 / size;
            Sprite resQuestMask = null;

            //Assets/Application/Game/Planet/Image/Piece/Mask/Radian45.png
            await LoadAssetManager.LoadAsset<Sprite>(ResourcesPath.GamePath+"Planet/Image/Piece/Mask/Radian" + angleVal.ToString()+".png", res => resQuestMask = res);

            //await LoadAssetManager.LoadAsset<Sprite>("Assets/Application/Game/Planet/Image/Piece/Mask/Radian45.png", res => resQuestMask = res);
            //Assets/Application/Game/Planet/Image/Piece/Mask/Circle.png

            for (int i=0;i<size;i++) 
            { 
               int mAngle=angleVal * i;
                
                GameObject sp = new GameObject("Piece_" + i, typeof(PieceLand), typeof(SpriteRenderer),typeof(SpriteMask),typeof(SortingGroup),typeof(CircleCollider2D));
                sp.transform.SetParent(transform);
                sp.transform.eulerAngles =new Vector3(0,0,mAngle);
                PieceLand pl = sp.GetComponent<PieceLand>();

                var colorRange = UnityEngine.Random.Range(0, 5);
                var modification = colorRange % 3;

                LandKind lk=LandKind.Rock;
                lk = (LandKind)Enum.Parse(typeof( LandKind),Enum.GetNames(typeof(LandKind))[modification]);
                Color pieceCol = Color.white;

                switch (modification)
                {
                    case (int)LandKind.Wild:
                        pieceCol = Color.yellow;
                        break;
                    case (int)LandKind.Grass:
                        pieceCol = Color.green;
                        break;
                    case (int)LandKind.Rock:
                        pl.obstacle = true;
                        pieceCol = Color.gray;
                        break;
                }

                await pl.Init(lk, new IngredientData(IngredientKind.Wood, 1), mAngle);
                pieceLIst.Add(pl);

                // var resQuestPiece = Resources.LoadAsync<Sprite>("Image/Piece/Mask/Circle");
                //到時是拿對應的土地美術
                Sprite whiteCircle = null;
                await LoadAssetManager.LoadAsset<Sprite>(ResourcesPath.GamePath + "Planet/Image/Piece/Mask/Circle.png" , res => whiteCircle = res);
               // await LoadAssetManager.LoadAsset<Sprite>("Assets/Application/Game/Planet/Image/Piece/Mask/Circle.png", res => whiteCircle = res);
                SpriteRenderer sr= sp.GetComponent<SpriteRenderer>();
                sr.sprite= whiteCircle;
                sr.color = pieceCol;
                sr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                sp.GetComponent<CircleCollider2D>().radius = sr.sprite.bounds.extents.x ;
                SpriteMask sm = sp.GetComponent<SpriteMask>();
                sm.sprite = resQuestMask;
                sm.alphaCutoff = 0.273f;
            }
        }
    }



}//-- PlantPlanet.Game
