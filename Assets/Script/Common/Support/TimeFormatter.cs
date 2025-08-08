using System;
using UnityEngine;

namespace Common.Support
{

    public static class TimeFormatter
    {

        #region 全域
        /// <summary>
        /// 自動根據剩餘時間決定顯示格式（秒、分、時、天）
        /// </summary>
        /// <param name="targetTimestamp">Unix timestamp，可為毫秒或秒</param>
        /// <returns>格式化剩餘時間字串</returns>
        public static string FormatRemainingTimeAuto(long targetTimestamp)
        {
            // 如果是秒數（10位數），轉成毫秒
            if (targetTimestamp < 1_000_000_000_000)
                targetTimestamp *= 1000;

            long currentTimestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            long remainingMillis = targetTimestamp - currentTimestamp;

            if (remainingMillis <= 0)
                return "已完成";

            TimeSpan span = TimeSpan.FromMilliseconds(remainingMillis);

            if (span.TotalSeconds < 60)
            {
                return $"{(int)span.TotalSeconds} 秒";
            }
            else if (span.TotalMinutes < 60)
            {
                return $"{(int)span.TotalMinutes} 分 {span.Seconds} 秒";
            }
            else if (span.TotalHours < 24)
            {
                return $"{(int)span.TotalHours} 小時 {span.Minutes} 分 {span.Seconds} 秒";
            }
            else
            {
                return $"{span.Days} 天 {span.Hours} 小時 {span.Minutes} 分";
            }
        }

        /// <summary>
        /// 獲得指定完成的時間
        /// </summary>
        /// <param name="timeLong"></param>
        /// <returns></returns>
        public static long GetFinishTime(long timeLong)
        {
            long currentTimestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            return currentTimestamp+timeLong;
        }

        #endregion

        #region 區域

        /// <summary>
        ///  區域計時
        /// </summary>
        /// <param name="totalSeconds"></param>
        /// <returns></returns>
        public static string FormatRemainingSecondsAuto(float totalSeconds)
        {
           // Debug.Log("測試2");
            if (totalSeconds <= 0)
                return "已完成";

            TimeSpan span = TimeSpan.FromSeconds(totalSeconds);

            if (span.TotalSeconds < 60)
            {
                return $"{(int)span.TotalSeconds} 秒";
            }
            else if (span.TotalMinutes < 60)
            {
                return $"{(int)span.TotalMinutes} 分 {span.Seconds} 秒";
            }
            else if (span.TotalHours < 24)
            {
                return $"{(int)span.TotalHours} 小時 {span.Minutes} 分 {span.Seconds} 秒";
            }
            else
            {
                return $"{span.Days} 天 {span.Hours} 小時 {span.Minutes} 分";
            }
        }






        #endregion


    }

}