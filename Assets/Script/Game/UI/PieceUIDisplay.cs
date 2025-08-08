using Cysharp.Threading.Tasks;
using PlantPlanet.Support;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 土地的UI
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

        public void Init(PieceUIDisplayFunc _func)
        {
            mFunc = _func;
             UpdateUI();
        }

        private void UpdateUI()
        {
             SetPieceButton();
            
        }

        /// <summary>
        /// 設置土地形狀(對應角度)
        /// </summary>
        /// <param name="radian"></param>
        /// <returns></returns>
        private void SetPieceButton()
        {
            var pieceImg = pieceBtn.GetComponent<Image>();
            pieceImg.sprite =mFunc.radianSpr;
            pieceImg.SetNativeSize();
            pieceImg.alphaHitTestMinimumThreshold = 0.1f;
            pieceImg.color = new Color(0, 0, 0, 0);

        }

        public void SetPieceBtn(UnityAction OnClickAction=null)
        {
            pieceBtn.onClick.RemoveAllListeners();
            if(OnClickAction!=null)pieceBtn.onClick.AddListener(OnClickAction);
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
        /// 角度
        /// </summary>
        public Sprite radianSpr;

        /// <summary>
        /// 角度
        /// </summary>
        public float angle;


        public PieceUIDisplayFunc(float _angle , Sprite _radianSpr)
        {
            angle = _angle;
            radianSpr = _radianSpr;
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