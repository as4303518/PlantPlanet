using Common.Support;
using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Common.Support
{

    public struct CalculateTime
    {
        /// <summary>
        /// 當前值
        /// </summary>
        private float curValue;
        /// <summary>
        /// 減少的值
        /// </summary>
        private float recudeValue;
        /// <summary>
        /// 設置減少的速度
        /// </summary>
        public float SetRecudeValue { set { recudeValue = value; } }
        /// <summary>
        /// 最大值
        /// </summary>
        private float maxValue;


        private CancellationTokenSource token;

        public CalculateTime(float _maxValue, float _recudeValue = 0, float _curValue = 0)
        {
            curValue = _curValue;
            recudeValue = _recudeValue;
            maxValue = _maxValue;
            token = new CancellationTokenSource();
        }

        /// <summary>
        ///    開始時間(返回當前時間字串)
        /// </summary>
        public void StartCalc(Action<string> cb)
        {
            CountDown(cb).Forget();
        }
        /// <summary>
        /// 暫停時間
        /// </summary>
        public void StopCalc()
        {
            token.Cancel();
        }

        /// <summary>
        /// 獲得當前完成的趴數
        /// </summary>
        /// <returns></returns>
        public float GetLoadingPercent()
        {
            return (maxValue - curValue) / maxValue;
        }

        /*/// <summary>
        /// 取消訂閱
        /// </summary>
        public void OnDisable(params Action<string>[] sub)
        {
            for (int i=0;i<sub.Length;i++) OnDisplayText-=sub[i];
        }
        */
        /// <summary>
        /// 顯示當前秒數
        /// </summary>
        /// <returns></returns>
        private string GetDisplayTime()
        {
            //如果沒有減少計時正在暫停
            if (recudeValue <= 0) return GetLoadingPercent().ToString("F2") + "%";

            var second = Mathf.FloorToInt(curValue / recudeValue);
            return TimeFormatter.FormatRemainingSecondsAuto(second);
        }

        /// <summary>
        /// 倒數計時
        /// </summary>
        /// <returns></returns>
        private async UniTask CountDown(Action<string> cb)
        {
            while (curValue > 0)
            {
                await UniTask.WaitForSeconds(1, cancellationToken: token.Token);
                curValue -= recudeValue;
                cb(GetDisplayTime());
            }
        }











    }
}