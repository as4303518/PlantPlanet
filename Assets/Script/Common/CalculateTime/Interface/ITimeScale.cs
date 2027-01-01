using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 物件隨時間縮放／暫停做反應
/// </summary>
public interface IObjectTimeScale
{
    float TimeScale { get; set; }
    bool IsPaused { get; }
    void StopObjTime();
    void ResumeObjTime();
}
