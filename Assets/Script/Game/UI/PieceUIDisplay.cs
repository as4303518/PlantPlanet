using Cysharp.Threading.Tasks;
using PlantPlanet.Support;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/// <summary>
/// 控制顯示土地UI，如土地的數值，土地的按鈕，建造建築等UI
/// </summary>
public class PieceUIDisplay : MonoBehaviour,IDisposable
{

    /// <summary>
    /// 土地按鈕
    /// </summary>
    [SerializeField]
    private Button pieceBtn;

    private async UniTask Init(float radian) 
    { 
        await UpdateUI(radian);
    }

    private async UniTask UpdateUI(float radian)
    {
        await SetPieceButton(radian);
        pieceBtn.onClick.AddListener(SetPieceBtnClick);
    }
    /// <summary>
    /// 土地按鈕回調
    /// </summary>
    private void SetPieceBtnClick()
    {
        Debug.Log("點擊物件");
    }
    /// <summary>
    /// 設置土地的按鈕
    /// </summary>
    /// <param name="radian"></param>
    /// <returns></returns>
    private async  UniTask SetPieceButton(float radian)
    {
        var pieceImg=pieceBtn.GetComponent<Image>();
        Sprite tarSprite = null; 
        await LoadAssetManager.LoadAsset<Sprite>
            (
            ResourcesPath.GamePath+string.Format("Planet/Image/Piece/Mask/Radian{0}.png",radian),
            res=>tarSprite=res
            );
        pieceImg.sprite = tarSprite;
        pieceImg.SetNativeSize();
        pieceImg.alphaHitTestMinimumThreshold = 0.1f;
        pieceImg.color = new Color(0, 0, 0, 0);

    }

    public void Dispose()
    {
        pieceBtn.onClick.RemoveAllListeners();
    }


}
