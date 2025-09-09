using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Collections.Generic;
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

        public static async UniTask TextWaveCountEffect(this TMP_Text tmpText, byte waveCount = 1, float waveSpeed = 20f, float waveHeight = 15f, CancellationTokenSource tokenSource = null)
        {
            if (tmpText == null || waveCount == 0) return;
            CancellationToken ct = tokenSource?.Token ?? CancellationToken.None;

            // 一次性取得文字信息並儲存原始頂點
            tmpText.ForceMeshUpdate();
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

            // 每字當前偏移量（Y），以及完成旗標
            float[] offsets = new float[totalChars];
            bool[] finished = new bool[totalChars];
            int finishedCount = 0;

            // 轉換為每一波的時間週期（秒）與 stagger（字與字之間的延遲）
            float eps = 1e-5f;
            float period = (2f * Mathf.PI) / Mathf.Max(eps, waveSpeed); // seconds per cycle
            float stagger = period / Math.Max(1, visibleCharIndices.Count); // 讓波在一個週期內傳遍所有字

            float globalStart = Time.time;

            // local async function：每個字的動畫控制（在 main thread）
            async UniTask AnimateChar(int charIndex, int order)
            {
                try
                {
                    for (int w = 0; w < waveCount; w++)
                    {
                        // 計算這一波這個字的開始時間（絕對）
                        float targetStart = globalStart + w * period + order * stagger;

                        // 等到該字的開始時間
                        while (Time.time < targetStart)
                        {
                            ct.ThrowIfCancellationRequested();
                            await UniTask.Yield(ct);
                        }

                        // 從 0 到 period 的動畫（用 sin）
                        float t0 = Time.time;
                        while (Time.time - t0 < period)
                        {
                            ct.ThrowIfCancellationRequested();
                            float elapsed = Time.time - t0;
                            float angle = (elapsed / period) * 2f * Mathf.PI;
                            offsets[charIndex] = Mathf.Sin(angle) * waveHeight;
                            await UniTask.Yield(ct);
                        }

                        // 確保歸 0（避免微小誤差）
                        offsets[charIndex] = 0f;
                    }
                }
                catch (OperationCanceledException)
                {
                    offsets[charIndex] = 0f;
                }
                finally
                {
                    // 標記完成（單次設定）
                    if (!finished[charIndex])
                    {
                        finished[charIndex] = true;
                        System.Threading.Interlocked.Increment(ref finishedCount);
                    }
                }
            }

            // 啟動每個可見字的動畫任務（不 await 立即）
            var tasks = new List<UniTask>(visibleCharIndices.Count);
            for (int order = 0; order < visibleCharIndices.Count; order++)
            {
                int ci = visibleCharIndices[order];
                tasks.Add(AnimateChar(ci, order));
            }

            // 中央渲染迴圈：每 frame 把 offsets 合併回 mesh 並 update
            try
            {
                while (finishedCount < visibleCharIndices.Count)
                {
                    ct.ThrowIfCancellationRequested();

                    // 先把每個 mesh 的頂點復原到原始狀態
                    for (int m = 0; m < meshCount; m++)
                    {
                        var verts = textInfo.meshInfo[m].vertices;
                        for (int v = 0; v < verts.Length; v++)
                            verts[v] = originalVerts[m][v];
                    }

                    // 再把每個字的 offset 加回去（只改該字的四個頂點）
                    foreach (int ci in visibleCharIndices)
                    {
                        float off = offsets[ci];
                        if (Mathf.Approximately(off, 0f)) continue;

                        int meshIdx = textInfo.characterInfo[ci].materialReferenceIndex;
                        int vIdx = textInfo.characterInfo[ci].vertexIndex;
                        var verts = textInfo.meshInfo[meshIdx].vertices;

                        // 原位置 + offset
                        for (int j = 0; j < 4; j++)
                            verts[vIdx + j] = originalVerts[meshIdx][vIdx + j] + new Vector3(0f, off, 0f);
                    }

                    // 寫回各 mesh
                    for (int m = 0; m < meshCount; m++)
                    {
                        textInfo.meshInfo[m].mesh.vertices = textInfo.meshInfo[m].vertices;
                        tmpText.UpdateGeometry(textInfo.meshInfo[m].mesh, m);
                    }

                    await UniTask.Yield(ct);
                }
            }
            catch (OperationCanceledException) { /* 中斷時會跳到 finally 做還原 */ }
            finally
            {
                // 確保把頂點還原到原始狀態
                for (int m = 0; m < meshCount; m++)
                {
                    var verts = textInfo.meshInfo[m].vertices;
                    for (int v = 0; v < verts.Length; v++)
                        verts[v] = originalVerts[m][v];

                    textInfo.meshInfo[m].mesh.vertices = textInfo.meshInfo[m].vertices;
                    tmpText.UpdateGeometry(textInfo.meshInfo[m].mesh, m);
                }
            }

            // 若你想要在呼叫端等待所有 per-char 任務也完成（通常已經完成），可以：
            await UniTask.WhenAll(tasks);
        }

#endregion


    }
}
