using Common.Support;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using PlantPlanet.Support;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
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
        private CustomButton pieceBtn;
        /// <summary>
        /// 按鈕的母物件
        /// </summary>
        [SerializeField]
        private RectTransform buttonParent;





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
            buttonParent.gameObject.SetActive(false);
             SetPieceButtonShape();
            
        }

        /// <summary>
        /// 設置土地形狀(對應角度)
        /// </summary>
        /// <param name="radian"></param>
        /// <returns></returns>
        private void SetPieceButtonShape()
        {
            var pieceImg = pieceBtn.GetComponent<Image>();
            pieceImg.sprite =mFunc.radianSpr;
            pieceImg.SetNativeSize();
            pieceImg.alphaHitTestMinimumThreshold = 0.1f;
            pieceImg.color = new Color(0, 0, 0, 0);

        }


        /// <summary>
        /// 設置主UI圖像按鈕
        /// </summary>
        /// <param name="OnClickAction"></param>
        public void SetPieceBtn(UnityAction OnClickAction=null)
        {
            pieceBtn.onClick.RemoveAllListeners();
            if(OnClickAction!=null)pieceBtn.onClick.AddListener(OnClickAction);
        }
      /*  /// <summary>
        /// 功能彈窗
        /// </summary>
        /// <param name="OnClickAction"></param>
        public void SetArchFuncPopupBtn(UnityAction OnClickAction = null)
        {
             .onClick.RemoveAllListeners();
            if (OnClickAction != null) pieceBtn.onClick.AddListener(OnClickAction);
        }
        /// <summary>
        /// 建築資訊
        /// </summary>
        /// <param name="OnClickAction"></param>
        public void SetArchInfoBtn(UnityAction OnClickAction = null)
        {
            archInfoBtn.gameObject.SetActive(true);
            pieceBtn.onClick.RemoveAllListeners();
            if (OnClickAction != null) pieceBtn.onClick.AddListener(OnClickAction);
        }*/
        /// <summary>
        /// 設置按鈕外貌與功能
        /// </summary>
        /// <param name="dataArr"></param>
        /// <returns></returns>
        public async UniTask SetButtonFunction(params ButtonFunctionPackage[] dataArr) 
        {
            CloseFunctionBtn();
            List<UniTask> list = new List<UniTask>();
            for (int i = 0; i < dataArr.Length; i++) 
            {
                var data=dataArr[i];
                var btn=buttonParent.GetChild(i).GetComponent<CustomButton>();

               list.Add( btn.SetButtonSettingFormData(data,()=>btn.gameObject.SetActive(true)));
            }
            await UniTask.WhenAll(list);
        }

        /// <summary>
        /// 關閉功能按鈕的狀態
        /// 有些建築不需要功能彈窗
        /// </summary>
        public void CloseFunctionBtn()
        {
            buttonParent.EveryChild(c => 
            { 
                c.GetComponent<CustomButton>().onClick.RemoveAllListeners();
                c.gameObject.SetActive(false);
            });
        }
        /// <summary>
        /// 聚焦效果的UI tween
        /// </summary>

        private CancellationTokenSource UITweenToken=new CancellationTokenSource();

        /// <summary>
        /// 顯示聚焦效果的 UI
        /// </summary>
        /// <param name="isFocus"></param>
        public void StartFocusUI(bool isFocus=true) 
        {
            UITweenToken?.Cancel();
            UITweenToken = new CancellationTokenSource();

            if (isFocus)
                PieceLandUITweenIn(UITweenToken.Token).Forget();
            else
                PieceLandUITweenOut(UITweenToken.Token).Forget();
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

        /// <summary>
        /// piece ui 動畫
        /// </summary>
        /// <returns></returns>
        private async UniTask PieceLandUITweenIn(CancellationToken token) 
        {
            buttonParent.gameObject.SetActive(true);
            buttonParent.gameObject.SetUICanvasGroup(1);

            buttonParent.gameObject.eSetUICanvasGroup(1,duration:0.25f,token:token).Forget();
            if (buttonParent.childCount > 0)
            {
                for (int i = 0; i < buttonParent.childCount; i++)
                {
                    var rect = buttonParent.GetChild(i).GetComponent<RectTransform>();
                    rect.anchoredPosition = new Vector2(60, rect.anchoredPosition.y);
                }
                for (int i = 0; i < buttonParent.childCount; i++)
                {
                    var rect = buttonParent.GetChild(i).GetComponent<RectTransform>();
                    rect.DOAnchorPosX(0, 0.25f).WithCancellation(token).Forget();
                     await UniTask.WaitForSeconds(0.05f,cancellationToken:token);
                }
            }
        }
        /// <summary>
        /// piece ui 動畫
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>

        private async UniTask PieceLandUITweenOut(CancellationToken token)
        {
            buttonParent.gameObject.SetUICanvasGroup(1);
           await buttonParent.gameObject.eSetUICanvasGroup(
                0,
                ()=>buttonParent.gameObject.SetActive(false), 
                duration: 0.25f, 
                token: token);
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