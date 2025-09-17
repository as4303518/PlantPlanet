using Cysharp.Threading.Tasks;
using PlantPlanet.Game;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public interface IArchitecture 
{

    /// <summary>
    /// 清除建築
    /// </summary>
    public void OnClickDestoryArchitecture();

    /// <summary>
    /// 點擊建築
    /// </summary>
    public  void OnClickArchitecture();

    public UniTask OnBuildArchitectureTween();

    public UniTask OnDestoryArchitectureTween();

}


public interface IArchitectureFunc
{
    /// <summary>
    /// 對應的土地
    /// 設定土地按鈕，設定土地貼圖變化,調整土地狀態等
    /// </summary>
    public PieceLand Land { get; }

    /// <summary>
    /// 個別建築種類
    /// </summary>
    public ArchitectureKind Kind { get; }

    /// <summary>
    /// 個別建築種類
    /// </summary>
    public byte Level { get; set; }


}

