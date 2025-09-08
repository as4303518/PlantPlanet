using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Globalization;
using System.Threading;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


namespace Common.Support
{
    public static class TweenExpansions
    {
        /// <summary>
        /// 用來停止動畫的臨時 token
        /// </summary>
        private static CancellationTokenSource tempTokenSource = new CancellationTokenSource();

        public static void StopAni()
        {
                tempTokenSource.Cancel();
        }

        /// <summary>
        /// 反白漸漸淡出(白色淡出)
        /// ui版本
        /// </summary>
        /// <returns></returns>
        public static async UniTask tSpriteForWhiteFade(this Image img, float dur=1,bool fadeOut=true,bool switchRaycast = true,Action cb=null)
        {
            var sp=ObjectPoolManager.Instance.Spawn(PoolObjectType.MaskUI);
            sp.GetComponent<MaskUI>().Init(new MaskUI.MaskUIFunc(img,dur,fadeOut,switchRaycast));
            await UniTask.WaitForSeconds(dur);
            cb?.Invoke();
         /*   var whiteMask = new GameObject(obj.name + "_whiteMask", typeof(RectTransform), typeof(Image), typeof(Mask), typeof(CanvasRenderer));
            whiteMask.transform.SetParent(obj.transform, false);
            whiteMask.GetComponent<Mask>().showMaskGraphic = false;
            var whiteMaskImg = whiteMask.GetComponent<Image>();
            //whiteMaskImg.alphaHitTestMinimumThreshold = 0.1f;
            whiteMaskImg.raycastTarget = switchRaycast;
            whiteMaskImg.sprite = obj.sprite;
            whiteMaskImg.SetNativeSize();
            whiteMaskImg.color = new Color(1, 1, 1, 0.1f);
            var whiteMaskRect = whiteMask.GetComponent<RectTransform>();
            var whiteImg = new GameObject(obj.name + "_whiteImg", typeof(RectTransform), typeof(Image), typeof(CanvasRenderer));
            whiteImg.transform.SetParent(whiteMask.transform, false);
            whiteImg.GetComponent<Image>().raycastTarget = switchRaycast;
            whiteImg.GetComponent<RectTransform>().sizeDelta = new Vector2(whiteMaskRect.sizeDelta.x, whiteMaskRect.sizeDelta.y);
            whiteImg.SetCanvasGroup(1);
            await whiteImg.eSetCanvasGroup(0, duration: dur);
            Object.Destroy(whiteMask);*/
        }

        /// <summary>
        /// 反白漸漸淡出(白色淡出)
        /// 物件版本
        /// </summary>
        /// <returns></returns>
        public static async UniTask tSpriteForWhiteFade(this SpriteRenderer render, float dur = 1, bool fadeOut = true, Action cb = null, CancellationTokenSource token = null)
        {
            var sp = ObjectPoolManager.Instance.Spawn(PoolObjectType.MaskObj);
            sp.GetComponent<MaskObj>().Init(new MaskObj.MaskObjFunc(render,dur,fadeOut));
            await UniTask.WaitForSeconds(dur,cancellationToken:token.Token);
            cb?.Invoke();
        }

        /// <summary>
        /// 反白漸漸淡出(白色淡出)
        /// 物件版本
        /// </summary>
        /// <returns></returns>
        public static async UniTask tScale(this Transform trans,Vector3 tarScale, float dur = 1, Vector3 startScale=default , Action cb = null,CancellationTokenSource token=null)
        {
            trans.localScale = startScale;
            var t= trans.DOScale(tarScale, dur).SetEase( Ease.OutElastic);
            if (token != null)
                await t.WithCancellation(token.Token);
            else
                await t.AsyncWaitForCompletion();
            cb?.Invoke();
        }

        public static async UniTask TextWaveEffect(this TMP_Text tmpText,GameObject callObj, float waveSpeed = 2f, float waveHeight = 5f,CancellationTokenSource tokenSource =null) 
        {
            tempTokenSource = new CancellationTokenSource();
            while (true)
            {
                tmpText.ForceMeshUpdate();
                var textInfo = tmpText.textInfo;
                for (int i = 0; i < textInfo.characterCount; i++)
                {
                    var charInfo = textInfo.characterInfo[i];
                    if (!charInfo.isVisible) continue;

                    int vertexIndex = charInfo.vertexIndex;
                    int meshIndex = charInfo.materialReferenceIndex;

                    Vector3[] vertices = textInfo.meshInfo[meshIndex].vertices;
                    float offset = Mathf.Sin(Time.time * waveSpeed + i) * waveHeight;

                    // 修改這個字的四個頂點位置
                    for (int j = 0; j < 4; j++)
                    {
                        vertices[vertexIndex + j].y += offset;
                    }
                }

                // 應用修改
                for (int i = 0; i < textInfo.meshInfo.Length; i++)
                {
                    textInfo.meshInfo[i].mesh.vertices = textInfo.meshInfo[i].vertices;
                    tmpText.UpdateGeometry(textInfo.meshInfo[i].mesh, i);
                }

                if(tokenSource!=null)
                await UniTask.Yield(tokenSource.Token);
                else
                await UniTask.Yield(tempTokenSource.Token);

                if (callObj == null) 
                StopAni();
                
            }

        }



        /* /// <summary>
         /// 兩個顏色間反覆閃爍變換
         /// </summary>
         /// <returns></returns>
         public static IEnumerator ColorFlashing(this MaskableGraphic obj,Color startColor,Color tarColor, float interval)
         {

             obj.color = startColor;
             yield return obj.DOColor(tarColor, interval).SetLoops(-1, LoopType.Yoyo);

         }*/




    }
}
