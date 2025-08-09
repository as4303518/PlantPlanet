using PlantPlanet.Game;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IArchitecture 
{
    /// <summary>
    /// 個別建築種類
    /// </summary>
    public ArchitectureKind Kind { get;  }

    public uint Level { get; }

    /// <summary>
    /// 清除建築
    /// </summary>
    public void OnDestoryArchitecture();

    /// <summary>
    /// 點擊建築
    /// </summary>
    public  void OnClickArchitecture();






}
