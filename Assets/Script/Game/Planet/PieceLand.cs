using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Cysharp.Threading.Tasks;
using UnityEngine.Playables;
using PlantPlanet.Support;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 每片土地的腳本
    /// </summary>
    /// 
    public class PieceLand : MonoBehaviour
    {

        //建築資訊
        //由土地生成建築?

        /// <summary>
        /// 土地種類(可改變
        /// </summary>
        public LandKind landType;

        /// <summary>
        /// 自然資源(會被挖光 會以建築的形式做分類
        /// </summary>
        private IngredientData naturalSource;//到時候應該會是包含這個資料的建築
        /// <summary>
        /// 土地位於的角度
        /// </summary>
        public float anglePosition { get { return aData.angleToZ; } }
        /// <summary>
        /// 是否會阻礙通行
        /// </summary>
        private bool obstacle = false;

        public bool getObstacle { get { return obstacle; } }
        /// <summary>
        /// UI控制
        /// </summary>
        [SerializeField]
        private PieceUIDisplay pieceUI=null;

        private PieceLandData aData;

        public async UniTask Init(PieceLandData _data)
        {
            aData = _data;
            UpdateData();
            await UpdateUI();
            await pieceUI.Init(new PieceUIDisplayFunc(aData.radian,aData.angleToZ,CreateArchitectureToPiece)) ;
        }

        private void UpdateData()
        {
            var modification = aData.landType % 3;
            landType = (LandKind)Enum.Parse(typeof(LandKind), Enum.GetNames(typeof(LandKind))[modification]);
        }

        private async UniTask UpdateUI()
        {
            Sprite whiteCircle = null;
            Sprite resQuestMask = null;
            Color pieceCol = Color.white;

            await LoadAssetManager.LoadAsset<Sprite>
                (
                ResourcesPath.GamePath+string.Format("Planet/Image/Piece/Mask/Radian{0}.png",aData.radian), 
                res => resQuestMask = res
                );
            await LoadAssetManager.LoadAsset<Sprite>
                (
                ResourcesPath.GamePath + "Planet/Image/Piece/Mask/Circle.png", 
                res => whiteCircle = res
                );

            var modification = aData.landType % 3;

            switch (modification)
            {
                case (int)LandKind.Wild:
                    pieceCol = Color.yellow;
                    break;
                case (int)LandKind.Grass:
                    pieceCol = Color.green;
                    break;
                case (int)LandKind.Mine:
                    obstacle = true;
                    pieceCol = Color.gray;
                    break;
            }

            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            sr.sprite = whiteCircle;
            sr.color = pieceCol;
            sr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;

            SpriteMask sm = GetComponent<SpriteMask>();
            sm.sprite = resQuestMask;
            sm.alphaCutoff = 0.273f;


        }

        /// <summary>
        /// 生成建築到土地上
        /// </summary>
        /// <returns></returns>
        public async UniTask CreateArchitectureToPiece(ArchitectureKind architecture)
        {
            
            await UniTask.Yield();

        }

        //必須做ingredient的硬資料 分類哪些是障礙物,哪些是甚麼種類之類


        //建築或資源樣貌(可能是自然資源的石頭之類或樹


        /// <summary>
        /// 土地加載后所需的資料
        /// </summary>
        public struct PieceLandData
        {
            /// <summary>
            /// 土地種類(含顏色跟enum
            /// </summary>
            public int landType;
            /// <summary>
            /// 材料種類
            /// </summary>
            public IngredientData naturalSource;
            /// <summary>
            /// z軸角度
            /// </summary>
            public float angleToZ;
            /// <summary>
            /// 弧度 45 36
            /// </summary>
            public float radian;


            public PieceLandData(int _landType, IngredientData _naturalSource, float _angle,float _radian)
            {
                landType = _landType;
                naturalSource = _naturalSource;
                angleToZ = _angle;
                radian = _radian;
             }

        }


    }
    /// <summary>
    /// 土地種類
    /// </summary>
    public enum LandKind
    {
        None,
        /// <summary>
        /// 全部都適合
        /// </summary>
        All,
        /// <summary>
        /// 荒野(適合開採石頭，做製造類建築)
        /// </summary>
        Wild,
        /// <summary>
        /// 草原(農場，畜牧業)
        /// </summary>
        Grass,
        /// <summary>
        /// 森林(砍樹，做製造類建築)
        /// </summary>
        Forest,
        /// <summary>
        /// 礦洞(開採進階礦場)
        /// </summary>
        Mine,
        /// <summary>
        /// 雪地(適合做倉庫，可以存放特別多東西，特殊建築也有加乘)
        /// </summary>
        Snow,
    }

   


}//-- PlantPlanet.Game
