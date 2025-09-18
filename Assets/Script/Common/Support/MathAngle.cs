using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static PlantPlanet.Game.Move;

public static class MathAngle 
{

    /// <summary>
    /// 0~360
    /// </summary>
    /// <param name="angle"></param>
    /// <returns></returns>
    public static float CalcAngleFor0To360(float angle)
    {

        float angleRemainder = angle % 360;

        if (angleRemainder<0) { 
          angleRemainder+=360;
        }
        
        return angleRemainder;

    }
    /// <summary>
    /// -180~180
    /// </summary>
    /// <param name="angle"></param>
    /// <returns></returns>
    public static float CalcAngleForNegativeTo180(float angle)
    {

        float angleRemainder = angle % 360;

        if (angleRemainder > 180)
        {
            angleRemainder -= 360;
        }
        if (angleRemainder < -180)
        {
            angleRemainder += 360;
        }

        return angleRemainder;

    }
    /// <summary>
    /// -360~360
    /// </summary>
    /// <param name="angle"></param>
    /// <returns></returns>
    public static float CalcAngleForNegativeTo360(float angle)
    {
        float angleRemainder = angle % 360;
        return angleRemainder;
    }

    /// <summary>
    /// 計算兩者的差值
    /// 因為最大的角度差距是180，所以超過180的都可以視作絕對值再減360再絕對值的角度差
    /// </summary>
    /// <param name="currentAngle"></param>
    /// <param name="targetAngle"></param>
    /// <returns></returns>
    public static float GetAngleDifference(float currentAngle, float targetAngle)
    {
        float diff = Mathf.Abs(targetAngle - currentAngle) % 360f;
        return diff > 180f ? 360f - diff : diff;
    }



    /// <summary>
    /// 判斷角度相對目標角度的方向
    /// </summary>
    /// <param name="angle"></param>
    /// <returns></returns>
    public static CharaDirection JudgeMoveDirection(float mAngle,float tarAngle)
    {
        if (CalcAngleFor0To360(tarAngle - mAngle) <= 180)
        {
            return CharaDirection.Left;
        }
        else
        {
            return CharaDirection.Right;
        }
    }











}
