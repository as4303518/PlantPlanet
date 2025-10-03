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
    /// 攝影機旋轉視角的角度
    /// </summary>
    public Transform perspectiveObj=>mRotateObj.transform;

    /// <summary>
    /// 縮放
    /// 可以測定當前的滑鼠位置是否是讓星球旋轉 反方向 
    /// (因為zoom變化，讓絕對位置pos 下面越變越顯示越多)
    /// </summary>
    [SerializeField]
    private Zoom zoom;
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

    #region 紀錄
    /// <summary>
    /// 第一次的點
    /// </summary>
    private Vector2 lastPosition;
    /// <summary>
    /// ���j�ɶ�
    /// </summary>
    private float lastTime;
    /// <summary>
    /// 加速度
    /// </summary>
    private Vector2 velocity;
    /// <summary>
    /// 是否觸碰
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
    /// 反方向
    /// 玩家觀感問題，因為星球旋轉會隨著縮放而有位置差異
    /// </summary>
    public bool Reverse=false;

    /// <summary>
    /// 滑鼠向量
    /// </summary>
    public void TrackMouse()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isTouching = true;

            lastPosition = Input.mousePosition;
            //1440
            if(lastPosition.y>1440*(1-zoom.zoomValue))
                Reverse = true;
            else
                Reverse=false;

            lastTime = Time.unscaledTime;
            velocity = Vector2.zero;
        }
        else if (Input.GetMouseButton(0) && isTouching)
        {
            float deltaTime = Time.unscaledTime - lastTime;
            if (deltaTime > 0)
            {
                Vector2 currentPosition = Input.mousePosition;

                Vector2 deltaPos = Vector2.zero;

                if(Reverse)
                 deltaPos = currentPosition - lastPosition;
                else
                    deltaPos = lastPosition-currentPosition;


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
    ///是否獲得移速(限制最大速度)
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
