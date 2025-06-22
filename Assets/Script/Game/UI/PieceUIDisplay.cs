using Cysharp.Threading.Tasks;
using PlantPlanet.Support;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 控制顯示土地UI，如土地的數值，土地的按鈕，建造建築等UI
    /// </summary>
    public class PieceUIDisplay : MonoBehaviour, IDisposable
    {

        /// <summary>
        /// 土地按鈕
        /// </summary>
        [SerializeField]
        private Button pieceBtn;

        private PieceUIDisplayFunc mFunc;

        /// <summary>
        /// 建築列表彈窗
        /// </summary>
        [Header("Popup")]
        [SerializeField]
        private GameObject acrhitectureListPopup = null;

        public async UniTask Init(PieceUIDisplayFunc _func)
        {
            mFunc = _func;
            await UpdateUI(mFunc.radian);
        }

        private async UniTask UpdateUI(float radian)
        {
            await SetPieceButton(radian);
            pieceBtn.onClick.AddListener(SetPieceBtnClick);
        }
        /// <summary>
        /// 土地按鈕回調
        /// </summary>
        private  void SetPieceBtnClick()
        {
            Debug.Log("點擊物件");
            //mFunc.OpenCreateArchitectureListPopup( ArchitectureKind.Sawmill).Forget();
        }
        /// <summary>
        /// 設置土地的按鈕
        /// </summary>
        /// <param name="radian"></param>
        /// <returns></returns>
        private async UniTask SetPieceButton(float radian)
        {
            var pieceImg = pieceBtn.GetComponent<Image>();
            Sprite tarSprite = null;
            await LoadAssetManager.LoadAsset<Sprite>
                (
                ResourcesPath.GamePath + string.Format("Planet/Image/Piece/Mask/Radian{0}.png", radian),
                res => tarSprite = res
                );
            pieceImg.sprite = tarSprite;
            pieceImg.SetNativeSize();
            pieceImg.alphaHitTestMinimumThreshold = 0.1f;
            pieceImg.color = new Color(0, 0, 0, 0);

        }

        public void Dispose()
        {
            pieceBtn.onClick.RemoveAllListeners();
        }
        /// <summary>
        /// 回傳材料量
        /// </summary>
        /// <returns></returns>
        public async UniTask DisplayIngredientCount() 
        { 
            await UniTask.Yield();
        }



    }

    public struct PieceUIDisplayFunc
    {
        /// <summary>
        /// 點擊土地到指定角度
        /// </summary>
        public Func<ArchitectureKind, UniTask> OpenCreateArchitectureListPopup;

        /// <summary>
        /// 弧度
        /// </summary>
        public float angle;

        /// <summary>
        /// 弧度
        /// </summary>
        public float radian;

        public PieceUIDisplayFunc(float _radian,float _angle ,Func<ArchitectureKind, UniTask> _OnClickPieceLandToSpecifyAngle)
        {
            radian = _radian;
            angle = _angle;
            OpenCreateArchitectureListPopup = _OnClickPieceLandToSpecifyAngle;


        }


    }


   /* public interface IPieceUI 
    {
        /// <summary>
        /// 初始化UI
        /// </summary>
        /// <returns></returns>
        public  UniTask Init(float radian);
        /// <summary>
        /// 顯示該土地的材料量
        /// </summary>
        /// <param name="radian"></param>
        /// <returns></returns>
        public UniTask DisplayIngredientCount();


    }*/

}//------------- namespace