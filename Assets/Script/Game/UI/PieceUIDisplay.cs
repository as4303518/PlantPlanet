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
    /// ������ܤg�aUI�A�p�g�a���ƭȡA�g�a�����s�A�سy�ؿv��UI
    /// </summary>
    public class PieceUIDisplay : MonoBehaviour, IDisposable
    {

        /// <summary>
        /// 點選土地按鈕
        /// </summary>
        [SerializeField]
        private Button pieceBtn;
        /// <summary>
        /// 資料
        /// </summary>
        private PieceUIDisplayFunc mFunc;

        public async UniTask Init(PieceUIDisplayFunc _func)
        {
            mFunc = _func;
            await UpdateUI(mFunc.radian);
        }

        private async UniTask UpdateUI(float radian)
        {
            await SetPieceButton(radian);
            pieceBtn.onClick.AddListener(OnClickPieceBtn);
        }
        /// <summary>
        /// 點擊土地
        /// </summary>
        private void OnClickPieceBtn()
        {
            Debug.Log("點擊土地");
            mFunc.OpenCreateArchitectureListPopup( );
        }
        /// <summary>
        /// �]�m�g�a�����s
        /// </summary>
        /// <param name="radian"></param>
        /// <returns></returns>
        private async UniTask SetPieceButton(float radian)
        {
            var pieceImg = pieceBtn.GetComponent<Image>();
            Sprite tarSprite = null;
            await LoadAssetManager.LoadAsset<Sprite>
                (
                ResourcesPath.ImagePath + string.Format("Piece/Mask/Radian{0}.png", radian),
                res => tarSprite = res
                );
            pieceImg.sprite = tarSprite;
            pieceImg.SetNativeSize();
            pieceImg.alphaHitTestMinimumThreshold = 0.1f;
            pieceImg.color = new Color(0, 0, 0, 0);

        }
        /// <summary>
        /// 顯示材料數量
        /// </summary>
        /// <returns></returns>
        public async UniTask DisplayIngredientCount() 
        { 
            await UniTask.Yield();
        }

        public void Dispose()
        {
            pieceBtn.onClick.RemoveAllListeners();
        }

    }

    public struct PieceUIDisplayFunc
    {
        /// <summary>
        /// 打開建築陣列彈窗
        /// </summary>
        public Action OpenCreateArchitectureListPopup;

        /// <summary>
        /// 角度
        /// </summary>
        public float angle;

        /// <summary>
        /// 弧度
        /// </summary>
        public float radian;


        public PieceUIDisplayFunc(float _radian,float _angle ,Action _OnClickPieceLandToSpecifyAngle)
        {
            radian = _radian;
            angle = _angle;
            OpenCreateArchitectureListPopup = _OnClickPieceLandToSpecifyAngle;


        }


    }


   /* public interface IPieceUI 
    {
        /// <summary>
        /// ��l��UI
        /// </summary>
        /// <returns></returns>
        public  UniTask Init(float radian);
        /// <summary>
        /// ��ܸӤg�a�����ƶq
        /// </summary>
        /// <param name="radian"></param>
        /// <returns></returns>
        public UniTask DisplayIngredientCount();


    }*/

}//------------- namespace