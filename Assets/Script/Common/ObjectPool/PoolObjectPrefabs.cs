using Common.Support;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;




/// <summary>
/// 物件池加載的Prefab
/// </summary>

[CreateAssetMenu
    (
    fileName = "PoolObjectPrefabsManager",
    menuName = "CustomCreate/PoolObjectPrefabsManager"
    )
    ]
public class PoolObjectPrefabs : ScriptableObject
{
    public PoolObject Piece_Prefab;
    public PoolObject BuildingConstructionPrefab;
    public PoolObject TipPopupPrefab;
    public PoolObject NpcPrefab;



}
