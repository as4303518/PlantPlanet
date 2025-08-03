using Cysharp.Threading.Tasks;
using DG.Tweening;
using PlantPlanet.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;



/// <summary>
/// 指定物件旋轉
/// </summary>
public class RotateObjFromUI : MonoBehaviour, IDisposable
{

    /// <summary>
    /// 旋轉的物件
    /// </summary>
    [SerializeField]
    private GameObject mRotateObj;

    /// <summary>
    /// 旋轉速度
    /// </summary>
    [SerializeField]
    private float rotateSpeed=10;
    /// <summary>
    /// 是否正在慣性定律
    /// </summary>
    private bool detectRotateCameraPerSpective=false;
    /// <summary>
    /// 是否可以移動
    /// </summary>
    public bool canMove = true;

    #region �ưʬ����Ѽ�
    /// <summary>
    /// �W���ưʦ�m
    /// </summary>
    private Vector2 lastPosition;
    /// <summary>
    /// ���j�ɶ�
    /// </summary>
    private float lastTime;
    /// <summary>
    /// �ưʲ��t
    /// </summary>
    private Vector2 velocity;
    /// <summary>
    /// �O�_Ĳ�I
    /// </summary>
    private bool isTouching = false;
    #endregion

    /// <summary>
    /// 物件旋轉taken
    /// </summary>
    private CancellationTokenSource rotatePlanetToken = new CancellationTokenSource();

    private void Update()
    {
        if(!canMove)return;
        TrackMouse();
        ScrollRectToCameraRotate(rotatePlanetToken.Token).Forget();
    }

    /// <summary>
    /// 旋轉物件
    /// </summary>
    /// <param name="token"></param>
    /// <returns></returns>
    private async UniTask ScrollRectToCameraRotate(CancellationToken token)
    {

        if (GetReleasedVelocity().x != 0 && !detectRotateCameraPerSpective)
        {
            detectRotateCameraPerSpective = true;

            while (GetReleasedVelocity().x != 0)
            {
                velocity *=0.99f ;
                if (Mathf.Abs( velocity.x) <= 0.01f) velocity = Vector2.zero;
                mRotateObj.transform.Rotate(new Vector3(0, 0, GetReleasedVelocity().x * Time.deltaTime / 100 * rotateSpeed));
                await UniTask.Yield(token);
            }
            detectRotateCameraPerSpective = false;
        }
        else return;

    }

    #region �P�_�ưʤ�k
    /// <summary>
    /// 向量滑動分層
    /// </summary>
    private void TrackSlide()
    {
#if UNITY_STANDALONE
        TrackMouse();
#endif

#if (UNITY_ANDROID || UNITY_IOS)
        TrackTouch();
#endif

    }

    /// <summary>
    /// 手指向量
    /// </summary>
    public void TrackTouch()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            switch (touch.phase)
            {
                case TouchPhase.Began:
                    isTouching = true;
                    lastPosition = touch.position;
                    lastTime = Time.unscaledTime;
                    velocity = Vector2.zero;
                    break;

                case TouchPhase.Moved:
                    float deltaTime = Time.unscaledTime - lastTime;
                    if (deltaTime > 0)
                    {
                        Vector2 deltaPos = touch.position - lastPosition;
                        velocity = deltaPos / deltaTime;

                        lastPosition = touch.position;
                        lastTime = Time.unscaledTime;
                    }
                    break;

                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    isTouching = false;
                    break;
            }
        }
    }
    /// <summary>
    /// 滑鼠向量
    /// </summary>
    public void TrackMouse()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isTouching = true;
            lastPosition = Input.mousePosition;
            lastTime = Time.unscaledTime;
            velocity = Vector2.zero;
        }
        else if (Input.GetMouseButton(0) && isTouching)
        {
            float deltaTime = Time.unscaledTime - lastTime;
            if (deltaTime > 0)
            {
                Vector2 currentPosition = Input.mousePosition;
                Vector2 deltaPos = currentPosition - lastPosition;
                velocity = deltaPos / deltaTime;

                lastPosition = currentPosition;
                lastTime = Time.unscaledTime;
            }
        }
        else if (Input.GetMouseButtonUp(0) && isTouching)
        {
            isTouching = false;
        }
    }
    /// <summary>
    ///是否獲得宜速(限制最大速度)
    /// </summary>
    public Vector2 GetReleasedVelocity()
    {
        if (Mathf.Abs(velocity.x) > 10000) velocity =new Vector2( Mathf.Clamp(velocity.x, -10000, 10000),0);
        return velocity;
    }
    #endregion
    #region �B�~��k

    /*
    /// <summary>
    /// ���w�Y�Ө���(�q�`�O���a�I���Y�Ӫ����UI�A���a�n�M�`��Y�ӫؿv�~����)
    /// </summary>
    /// <param name="angle"></param>
    public async UniTask FocusAngle(float angle) 
    {
        if (isMoveSpecify&&Mathf.Abs(velocity.x)<5) return;
        isMoveSpecify = true;
        velocity = Vector2.zero;
        await mRotateObj.transform.DOLocalRotate(new Vector3(0, 0, angle), 0.2f).AsyncWaitForCompletion();
        isMoveSpecify = false;
        //mRotateObj.transform.localEulerAngles=new Vector3(0,0, angle);

    }
    */
    #endregion

    public void Dispose()
    {
        rotatePlanetToken.Dispose();

    }



}
