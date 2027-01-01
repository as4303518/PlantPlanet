using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

namespace Common.Support
{
    /// <summary>
    /// 通用倒數計時器（支援暫停、時間倍率與離線時間推進）
    /// </summary>
    public class CalculateTime : IObjectTimeScale, IDisposable
    {
        /// <summary>
        /// 顯示進度的事件 (剩餘時間字串, 完成比例 0~1)
        /// </summary>
        public event Action<string, float> OnDisplayProgress = null;

        /// <summary>
        /// 每幀更新事件
        /// </summary>
        public event Action OnUpdate = null;

        /// <summary>
        /// 計時自然完成後的事件（取消時不觸發）
        /// </summary>
        public event Action OnComplete = null;

        /// <summary>
        /// 當前剩餘值
        /// </summary>
        private float curValue;
        public float CurValue => curValue;

        /// <summary>
        /// 每秒減少速率
        /// </summary>
        private float recudeValue;
        public float ReduceValue => recudeValue;
        public float SetRecudeValue
        {
            set { recudeValue = value; }
        }

        /// <summary>
        /// 最大值
        /// </summary>
        private float maxValue;
        public float MaxValue => maxValue;

        /// <summary>
        /// 個別物件時間倍率（供全域倍速／加速效果使用）
        /// </summary>
        public float TimeScale { get; set; } = 1f;

        /// <summary>
        /// 是否暫停中
        /// </summary>
        public bool IsPaused { get; private set; }

        /// <summary>
        /// 計時 token
        /// </summary>
        private CancellationTokenSource token;

        public CalculateTime(float _maxValue, float _recudeValue = 0, float _curValue = -1)
        {
            maxValue = Mathf.Max(0f, _maxValue);
            curValue = _curValue < 0f ? maxValue : Mathf.Clamp(_curValue, 0f, maxValue);
            recudeValue = _recudeValue;
            token = null;
        }

        /// <summary>
        /// 重新開始計時（回傳 true 表示自然完成，false 表示被取消）
        /// </summary>
        public async UniTask<bool> ReStartCalc(Action<string, float> keepCb, Action complete = null)
        {
            curValue = maxValue;
            return await StartCalc(keepCb, complete);
        }

        /// <summary>
        /// 開始計時（回傳 true 表示自然完成，false 表示被取消）
        /// </summary>
        public async UniTask<bool> StartCalc(Action<string, float> keepCb = null, Action complete = null)
        {
            CancelAndDisposeToken();
            token = new CancellationTokenSource();
            var ct = token.Token;

            bool canceled = await CountDown(keepCb, ct).SuppressCancellationThrow();
            if (canceled) return false;

            curValue = 0f;
            OnComplete?.Invoke();
            complete?.Invoke();
            return true;
        }

        /// <summary>
        /// 離線補算或快轉推進指定秒數（回傳是否已推進至完成）
        /// </summary>
        public bool AdvanceTime(float deltaSeconds)
        {
            if (deltaSeconds <= 0f || IsPaused || TimeScale <= 0f || recudeValue <= 0f)
                return curValue <= 0f;

            curValue = Mathf.Max(0f, curValue - recudeValue * TimeScale * deltaSeconds);
            return curValue <= 0f;
        }

        /// <summary>
        /// 暫停並重設回初始值
        /// </summary>
        public void StopResetToZero()
        {
            StopCalc();
            curValue = maxValue;
        }

        public void StopObjTime()
        {
            IsPaused = true;
        }

        public void ResumeObjTime()
        {
            IsPaused = false;
        }

        /// <summary>
        /// 倒數計時
        /// </summary>
        private async UniTask CountDown(Action<string, float> cb, CancellationToken ct)
        {
            while (curValue > 0f)
            {
                await UniTask.Yield(ct);

                if (!IsPaused && TimeScale > 0f)
                {
                    curValue -= recudeValue * TimeScale * Time.deltaTime;
                }

                string displayTime = GetDisplayTime();
                float percent = GetLoadingPercent();
                OnDisplayProgress?.Invoke(displayTime, percent);
                OnUpdate?.Invoke();
                cb?.Invoke(displayTime, percent);
            }
        }

        /// <summary>
        /// 獲得當前完成的比例（0 ~ 1）
        /// </summary>
        public float GetLoadingPercent()
        {
            if (maxValue <= 0f) return 1f;
            return Mathf.Clamp01((maxValue - curValue) / maxValue);
        }

        /// <summary>
        /// 顯示剩餘時間字串（暫停或速率 <= 0 時顯示完成百分比）
        /// </summary>
        public string GetDisplayTime()
        {
            float effectiveSpeed = recudeValue * TimeScale;
            if (IsPaused || effectiveSpeed <= 0f)
                return Mathf.FloorToInt(GetLoadingPercent() * 100f) + "%";

            if (curValue <= 0f)
                return TimeFormatter.FormatRemainingSecondsAuto(0);

            var second = Mathf.CeilToInt(curValue / effectiveSpeed);
            return TimeFormatter.FormatRemainingSecondsAuto(second);
        }

        /// <summary>
        /// 停止計時並釋放 CancellationTokenSource
        /// </summary>
        public void StopCalc()
        {
            CancelAndDisposeToken();
        }

        private void CancelAndDisposeToken()
        {
            if (token != null)
            {
                token.Cancel();
                token.Dispose();
                token = null;
            }
        }

        /// <summary>
        /// 處置
        /// </summary>
        public void Dispose()
        {
            StopCalc();
            OnDisplayProgress = null;
            OnComplete = null;
            OnUpdate = null;
        }
    }
}
