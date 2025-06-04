using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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


















}
