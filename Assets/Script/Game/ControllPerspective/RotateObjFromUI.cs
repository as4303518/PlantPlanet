using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;



/// <summary>
/// 透過滑動特定UI旋轉
/// </summary>
public class RotateObjFromUI : MonoBehaviour, IDisposable
{
    /// <summary>
    /// 滑動效果UI
    /// </summary>
    [SerializeField]
    private ScrollRect dragScrollRect;

    [SerializeField]
    private GameObject mRotateObj;
    [SerializeField]
    private float rotateSpeed;

    [SerializeField]
    private float specifyAngle=0;
    /// <summary>
    /// 檢測是否可選旋轉攝影機角度
    /// </summary>
    private bool detectRotateCameraPerSpective;

    private CancellationTokenSource rotatePlanetToken = new CancellationTokenSource();

    private void Start()
    {


    }

    private void Update()
    {

        ScrollRectToCameraRotate(rotatePlanetToken.Token).Forget();

    }
    /// <summary>
    /// 旋轉攝影機
    /// </summary>
    /// <param name="token"></param>
    /// <returns></returns>
    private async UniTask ScrollRectToCameraRotate(CancellationToken token)
    {

        if (dragScrollRect.velocity.x != 0 && !detectRotateCameraPerSpective)
        {
            detectRotateCameraPerSpective = true;
            while (dragScrollRect.velocity.x != 0)
            {
                Debug.Log("二維進度=>"+ dragScrollRect.velocity);
                mRotateObj.transform.Rotate(new Vector3(0,0, dragScrollRect.velocity.x * Time.deltaTime/100*rotateSpeed));
                await UniTask.Yield(token);
            }
            detectRotateCameraPerSpective =false;
            dragScrollRect.content.anchorMin = Vector3.zero;
            dragScrollRect.content.anchorMax= Vector3.zero;
        }
        else return;
        
    }
    /// <summary>
    /// 指定某個角度(通常是玩家點擊某個物件或UI，玩家要專注於某個建築才執行)
    /// </summary>
    /// <param name="angle"></param>
    public async UniTask FocusAngle(float angle) 
    {
        dragScrollRect.velocity = Vector2.zero;
        await mRotateObj.transform.DOLocalRotate(new Vector3(0, 0, angle), 0.2f).AsyncWaitForCompletion();
        //mRotateObj.transform.localEulerAngles=new Vector3(0,0, angle);

    }

    /// <summary>
    /// 開始拖曳
    /// </summary>
    /// <param name="obj"></param>
    private void OnBeginDrag(GameObject obj)
    {
        //beginMousePos = Input.mousePosition;
        //停止旋轉
        Debug.Log("開始拖曳");

    }


    /// <summary>
    /// 拖曳中
    /// </summary>
    /// <param name="obj"></param>
    private void OnDrag(GameObject obj)
    {

        Debug.Log("拖曳中=>"+Input.mousePosition);

    }


    /// <summary>
    /// 拖曳結束
    /// </summary>
    /// <param name="obj"></param>
    private void OnEndDrag(GameObject obj)
    {
        Debug.Log("拖曳結束");

    }

    public void Dispose()
    {
        rotatePlanetToken.Dispose();

    }



}
