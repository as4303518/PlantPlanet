using Common.Support;
using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CustomButton : Button
{
    /// <summary>
    /// 可再次點擊的時間
    /// </summary>
    public float againClickTime=1;

    //後面還有點擊的統一音效設置

    public override void OnPointerClick(PointerEventData eventData)
    {
        if (!IsInteractable())
            return;
        if(againClickTime>0)interactable = false;
        base.OnPointerClick(eventData); // 執行原本的 onClick.Invoke()
        WaitClickTime().Forget();
    }

    private async UniTask WaitClickTime()
    {
        await this.WaitSecond(againClickTime, () => { interactable = true; });

    }




}
