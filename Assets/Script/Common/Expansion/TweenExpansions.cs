using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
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
        /// 物件版本
        /// </summary>
        /// <returns></returns>
        public static async UniTask tMaskHighLight(this SpriteRenderer render,float dur = 1, bool fadeOut = true,Action cb = null, CancellationTokenSource token = null)
        {
            var style = MaskObj.MaskObjStyle.WhiteHighlight;
            var sp = ObjectPoolManager.Instance.Spawn(PoolObjectType.MaskObj);
            await sp.GetComponent<MaskObj>().Init(
                new MaskObj.MaskObjFunc() 
            {
                render = render,
                style = style,
                dur = dur,
                fadeOut = fadeOut,
                token = token

            } );
           // await UniTask.WaitForSeconds(dur,cancellationToken:token.Token);
            cb?.Invoke();
        }

        /// <summary>
        /// 反光效果
        /// </summary>
        /// <returns></returns>
        public static async UniTask tMaskHardHighLight(
            this SpriteRenderer render, float dur = 1, int _frequency = -1,
            Action cb = null, CancellationTokenSource token = null)
        {
            var style = MaskObj.MaskObjStyle.HardHighlight;
            var sp = ObjectPoolManager.Instance.Spawn(PoolObjectType.MaskObj);
            await sp.GetComponent<MaskObj>().Init(
                new MaskObj.MaskObjFunc() 
            {
                    render=render,
                    style=style,
                     dur=dur,
                     frequency=_frequency,
                     token = token
            });
            // await UniTask.WaitForSeconds(dur,cancellationToken:token.Token);
            cb?.Invoke();
        }

        /// <summary>
        /// 溶解效果
        /// </summary>
        /// <returns></returns>
        public static async UniTask tDissolve(
            this SpriteRenderer render,Sprite specSpr, float dur = 1,bool fadeOut =true,
            Action cb = null, CancellationTokenSource token = null)
        {
            var style = MaskObj.MaskObjStyle.Dissolve;
            var sp = ObjectPoolManager.Instance.Spawn(PoolObjectType.MaskObj);
            await sp.GetComponent<MaskObj>().Init(
                new MaskObj.MaskObjFunc()
                {
                    render = render,
                    specifySprite = specSpr,
                    style = style,
                    dur = dur,
                    fadeOut = fadeOut,
                    token=token

                });
            // await UniTask.WaitForSeconds(dur,cancellationToken:token.Token);
            cb?.Invoke();
        }

        /// <summary>
        /// 反白漸漸淡出(白色淡出)
        /// ui版本
        /// </summary>
        /// <returns></returns>
        public static async UniTask tSpriteMaterialEffect(this Image img, float dur = 1, bool fadeOut = true, bool switchRaycast = true, Action cb = null)
        {
            var sp = ObjectPoolManager.Instance.Spawn(PoolObjectType.MaskUI);
            sp.GetComponent<MaskUI>().Init(new MaskUI.MaskUIFunc(img, dur, fadeOut, switchRaycast));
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
        /// 反光效果
        /// </summary>
        /// <returns></returns>
        public static async UniTask tMaskHardHighLight(
            this MaskableGraphic graphic, float dur = -1, int _frequency = -1,
            Action<List<UnityEngine.Object>> recycle=null,Action cb = null, CancellationTokenSource token = null)
        {
            List<UnityEngine.Object> list = new List<UnityEngine.Object>();

            Mask mask = null;
            if (!graphic.TryGetComponent(out mask))
            {
                mask = graphic.AddComponent<Mask>();
                list.Add(mask);
            }

            var whiteLine = new GameObject("MaskWhiteLine", typeof(RectTransform), typeof(Image));
            list.Add(whiteLine);
            whiteLine.transform.SetParentAndInit(graphic.transform);
            var rect=whiteLine.GetComponent<RectTransform>();
            var tarRect=graphic.GetComponent<RectTransform>();

            rect.eulerAngles = new Vector3(0, 0, -30);
            rect.sizeDelta = new Vector2(30, tarRect.rect.height+ 50);
            float xPos = tarRect.rect.width / 2 + 50;
            rect.anchoredPosition = new Vector2(-xPos, 0);

            recycle?.Invoke(list);//如果動畫遭到中斷，要把新增的compenment刪除

            if (dur < 0) dur = xPos / 500+0.3f;

            await rect.DOAnchorPosX(xPos, dur)
                .SetEase( Ease.InCirc)
                .SetLoops(_frequency)
                .WithCancellation(token.Token);

            // await UniTask.WaitForSeconds(dur,cancellationToken:token.Token);
            cb?.Invoke();
        }
        /// <summary>
        /// 放大或縮小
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
        #region  textWaveEffect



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

        /// <summary>
        /// 文字波浪移動(限制次數)
        /// 先不運用在會改變文字字體的text上
        /// </summary>
        /// <param name="tmpText"></param>
        /// <param name="waveCount"></param>
        /// <param name="waveSpeed"></param>
        /// <param name="waveHeight"></param>
        /// <param name="tokenSource"></param>
        /// <returns></returns>
          public static async UniTask TextWaveCountEffect(this TMP_Text tmpText, byte waveCount = 1, float waveSpeed = 20f, float waveHeight = 15f, CancellationTokenSource tokenSource = null)
          {
              if (tmpText == null || waveCount == 0) return;
              CancellationToken ct = tokenSource?.Token ?? CancellationToken.None;

              // 立即固定呼叫時的文字（用來偵測外部變動）
              string initialText = tmpText.text;
            Debug.Log("這時的文字=>"+initialText);

              // 強制更新一次，拿到最新的 textInfo
              tmpText.ForceMeshUpdate(true, true);
              var textInfo = tmpText.textInfo;
              int totalChars = textInfo.characterCount;

              var visibleCharIndices = new List<int>(totalChars);
              for (int i = 0; i < totalChars; i++)
                  if (textInfo.characterInfo[i].isVisible)
                      visibleCharIndices.Add(i);

              if (visibleCharIndices.Count == 0) return;

              int meshCount = textInfo.meshInfo.Length;
              Vector3[][] originalVerts = new Vector3[meshCount][];

              for (int m = 0; m < meshCount; m++)
                  originalVerts[m] = (Vector3[])textInfo.meshInfo[m].vertices.Clone();

              float[] offsets = new float[totalChars];
              bool[] finished = new bool[totalChars];
              int finishedCount = 0;

              float eps = 1e-5f;
              float period = (2f * Mathf.PI) / Mathf.Max(eps, waveSpeed);
              float stagger = period / Math.Max(1, visibleCharIndices.Count);
              float globalStart = Time.time;

              // local animate per char
              async UniTask AnimateChar(int charIndex, int order)
              {
                  try
                  {
                      for (int w = 0; w < waveCount; w++)
                      {
                          float targetStart = globalStart + w * period + order * stagger;
                          while (Time.time < targetStart)
                          {
                              ct.ThrowIfCancellationRequested();
                              await UniTask.Yield(ct);
                          }

                          float t0 = Time.time;
                          while (Time.time - t0 < period)
                          {
                              ct.ThrowIfCancellationRequested();
                              float elapsed = Time.time - t0;
                              float angle = (elapsed / period) * 2f * Mathf.PI;
                              offsets[charIndex] = Mathf.Sin(angle) * waveHeight;
                              await UniTask.Yield(ct);
                          }

                          offsets[charIndex] = 0f;
                      }
                  }
                  catch (OperationCanceledException)
                  {
                      offsets[charIndex] = 0f;
                  }
                  finally
                  {
                      if (!finished[charIndex])
                      {
                          finished[charIndex] = true;
                          System.Threading.Interlocked.Increment(ref finishedCount);
                      }
                  }
              }

              var tasks = new List<UniTask>(visibleCharIndices.Count);
              for (int order = 0; order < visibleCharIndices.Count; order++)
              {
                  int ci = visibleCharIndices[order];
                  tasks.Add(AnimateChar(ci, order));
              }

              try
              {
                  while (finishedCount < visibleCharIndices.Count)
                  {
                      ct.ThrowIfCancellationRequested();

                      // **重要檢查：如果文字被外部改變 (長度/內容) 或 mesh 結構變了 -> 中止動畫**
                      if (!string.Equals(tmpText.text, initialText))
                      {
                          // 外部已經改文字（可能變短），別再繼續改 mesh，還原並退出。
                          break;
                      }

                      // 若 mesh 數量改變也退出
                      var currentTextInfo = tmpText.textInfo;
                      if (currentTextInfo.meshInfo.Length != meshCount || currentTextInfo.characterCount != totalChars)
                      {
                          break;
                      }

                      // restore original verts
                      for (int m = 0; m < meshCount; m++)
                      {
                          var verts = currentTextInfo.meshInfo[m].vertices;
                          for (int v = 0; v < verts.Length; v++)
                              verts[v] = originalVerts[m][v];
                      }

                      // apply offsets
                      foreach (int ci in visibleCharIndices)
                      {
                          float off = offsets[ci];
                          if (Mathf.Approximately(off, 0f)) continue;

                          int meshIdx = currentTextInfo.characterInfo[ci].materialReferenceIndex;
                          int vIdx = currentTextInfo.characterInfo[ci].vertexIndex;
                          // 安全檢查（防止 index out of range）
                          if (meshIdx < 0 || meshIdx >= currentTextInfo.meshInfo.Length) continue;
                          var verts = currentTextInfo.meshInfo[meshIdx].vertices;

                          if (vIdx < 0 || vIdx + 3 >= verts.Length) continue;
                          for (int j = 0; j < 4; j++)
                              verts[vIdx + j] = originalVerts[meshIdx][vIdx + j] + new Vector3(0f, off, 0f);
                      }

                      // write back meshes
                      for (int m = 0; m < meshCount; m++)
                      {
                          currentTextInfo.meshInfo[m].mesh.vertices = currentTextInfo.meshInfo[m].vertices;
                          tmpText.UpdateGeometry(currentTextInfo.meshInfo[m].mesh, m);
                      }

                      await UniTask.Yield(ct);
                  }
              }
              catch (OperationCanceledException) { }
              finally
              {
                  // restore original verts safely (如果 text 已變更，ForceMeshUpdate 會重建正確的 mesh)
                  try
                  {
                      tmpText.ForceMeshUpdate(true, true);
                  }
                  catch { }
              }

              // 等待 per-char tasks 結束並釋放資源
              try
              {
                  await UniTask.WhenAll(tasks);
              }
              catch { }
          }

        #endregion


    }//-------------class
}//----------------namespace
