using Common.Support;
using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Common.Support
{

    public class CalculateTime 
    {
        /// <summary>
        /// 顯示進度的事件
        /// </summary>
        public event Action<string, float> OnDisplayProgress = null;
        /// <summary>
        /// 完成計時後的事件
        /// </summary>
        public event Action OnUpdate = null;
        /// <summary>
        /// 完成計時後的事件
        /// </summary>
        public event Action OnComplete = null;

        /// <summary>
        /// 當前值
        /// 三種情況(正常建造,秒建造好，有進度加成的提前建造)
        /// </summary>
        private float curValue;
        /// <summary>
        /// 當前值顯示
        /// </summary>
        public float CurValue => curValue;

        /// <summary>
        /// 減少的值
        /// </summary>
        private float recudeValue;
        /// <summary>
        /// 設置減少的速度
        /// </summary>
        public float SetRecudeValue { set 
            {
                recudeValue = value;
            } }
        /// <summary>
        /// 最大值
        /// </summary>
        private float maxValue;

        /// <summary>
        /// 計時token
        /// </summary>
        private CancellationTokenSource token;

        public CalculateTime(float _maxValue, float _recudeValue=0 ,float _curValue=-1)
        {
            
            curValue = _curValue<0?_maxValue:_curValue;
            recudeValue = _recudeValue;
            maxValue = _maxValue;
            token = null;
        }

        /// <summary>
        ///    重新開始開始時間(返回當前時間字串)
        /// </summary>
        public async UniTask ReStartCalc(Action<string, float> keepCb, Action complete = null)
        {
            curValue =maxValue;
            await StartCalc(keepCb, complete);
        }

        /// <summary>
        ///    開始時間(返回當前時間字串)
        /// </summary>
        public async UniTask StartCalc(Action<string,float> keepCb,Action complete=null)
        {
            token?.Cancel();
            token = new CancellationTokenSource();
            await CountDown(keepCb);
            OnComplete?.Invoke();
            complete?.Invoke();
        }

        /// <summary>
        /// 暫停重製歸零
        /// </summary>
        public void StopResetToZero()
        {
            StopCalc();
            curValue = maxValue;
        }
        /// <summary>
        /// 倒數計時
        /// </summary>
        /// <returns></returns>
        private async UniTask CountDown(Action<string, float> cb = null)
        {
            while (curValue >= 0)
            {
                // var time = Time.deltaTime;
                // await UniTask.WaitForSeconds(time, cancellationToken: token.Token);
                await UniTask.Yield(token.Token);
                //  Debug.Log("當前數值=>" + curValue);
                //  Debug.Log("減的秒數=>" + recudeValue * Time.deltaTime);
                curValue -= recudeValue * Time.deltaTime;
                OnDisplayProgress?.Invoke(GetDisplayTime(), GetLoadingPercent());
                OnUpdate?.Invoke();
                cb?.Invoke(GetDisplayTime(), GetLoadingPercent());
            }
        }
        /// <summary>
        /// 獲得當前完成的趴數
        /// </summary>
        /// <returns></returns>
        public float GetLoadingPercent()
        {
            /*Debug.Log("最大=>"+maxValue);
            Debug.Log("當前=>"+curValue);
            Debug.Log("減=>"+recudeValue);*/
            return (maxValue - curValue) / maxValue;
        }

        /// <summary>
        /// 顯示當前秒數
        /// </summary>
        /// <returns></returns>
        public string GetDisplayTime()
        {
            //如果沒有減少計時正在暫停
            if (recudeValue <= 0) return Mathf.FloorToInt( GetLoadingPercent()) + "%";

            var second = Mathf.CeilToInt(curValue / recudeValue);
            return TimeFormatter.FormatRemainingSecondsAuto(second);
        }

        /// <summary>
        /// 暫停時間
        /// </summary>
        public void StopCalc()
        {
            token?.Cancel();
            //token?.Dispose();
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