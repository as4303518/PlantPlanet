using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

/// <summary>
/// 指定物件旋轉（已改用 Screen.height 動態比例，支援 390x844 等任意直屏解析度與觸控/滑鼠輸入）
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
    public Transform perspectiveObj => mRotateObj.transform;

    /// <summary>
    /// 縮放（用於計算滑動反轉門檻高度）
    /// </summary>
    [SerializeField]
    private Zoom zoom;

    /// <summary>
    /// 旋轉速度
    /// </summary>
    [SerializeField]
    private float rotateSpeed = 10f;

    /// <summary>
    /// 原本 1440 / 1920 = 0.75，改為螢幕高度比例避免寫死解析度
    /// </summary>
    [SerializeField]
    private float reverseHeightRatio = 0.75f;

    /// <summary>
    /// 是否正在慣性滑動中
    /// </summary>
    private bool detectRotateCameraPerSpective = false;

    /// <summary>
    /// 是否可以移動
    /// </summary>
    public bool canMove = true;

    #region 紀錄
    private Vector2 lastPosition;
    private float lastTime;
    private Vector2 velocity;
    private bool isTouching = false;
    #endregion

    private CancellationTokenSource rotatePlanetToken;

    /// <summary>
    /// 反方向判定（星球中心以下與以上滑動方向相反）
    /// </summary>
    public bool Reverse = false;

    private void Awake()
    {
        rotatePlanetToken = new CancellationTokenSource();
    }

    private void Update()
    {
        if (!canMove) return;
        TrackSlide();
        if (GetReleasedVelocity().x != 0f && !detectRotateCameraPerSpective && rotatePlanetToken != null)
        {
            ScrollRectToCameraRotate(rotatePlanetToken.Token).Forget();
        }
    }

    /// <summary>
    /// 慣性旋轉物件
    /// </summary>
    private async UniTask ScrollRectToCameraRotate(CancellationToken token)
    {
        if (detectRotateCameraPerSpective) return;
        detectRotateCameraPerSpective = true;

        try
        {
            while (GetReleasedVelocity().x != 0f && mRotateObj != null)
            {
                velocity *= 0.99f;
                if (Mathf.Abs(velocity.x) <= 0.01f) velocity = Vector2.zero;

                // 依螢幕寬度正規化角速度，避免在 390px 與 1080px 螢幕上手感差 3 倍
                float widthNorm = Screen.width > 0 ? 1080f / Screen.width : 1f;
                mRotateObj.transform.Rotate(new Vector3(0f, 0f, GetReleasedVelocity().x * widthNorm * Time.deltaTime / 100f * rotateSpeed));

                bool canceled = await UniTask.Yield(token).SuppressCancellationThrow();
                if (canceled) break;
            }
        }
        finally
        {
            detectRotateCameraPerSpective = false;
        }
    }

    #region 滑動輸入偵測

    private void TrackSlide()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        TrackMouse();
#elif UNITY_ANDROID || UNITY_IOS
        TrackTouch();
#endif
    }

    private bool ShouldReverse(float screenPosY)
    {
        float zoomVal = zoom != null ? zoom.zoomValue : 1f;
        float thresholdY = Screen.height * reverseHeightRatio * (1f - zoomVal);
        return screenPosY > thresholdY;
    }

    /// <summary>
    /// 手指觸控向量
    /// </summary>
    public void TrackTouch()
    {
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);
            switch (touch.phase)
            {
                case TouchPhase.Began:
                    isTouching = true;
                    lastPosition = touch.position;
                    Reverse = ShouldReverse(lastPosition.y);
                    lastTime = Time.unscaledTime;
                    velocity = Vector2.zero;
                    break;

                case TouchPhase.Moved:
                    if (!isTouching) break;
                    float deltaTime = Time.unscaledTime - lastTime;
                    if (deltaTime > 0f)
                    {
                        Vector2 deltaPos = Reverse
                            ? touch.position - lastPosition
                            : lastPosition - touch.position;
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
        else if (Input.touchCount > 1)
        {
            // 雙指縮放時暫停單指旋轉
            isTouching = false;
            velocity = Vector2.zero;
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
            Reverse = ShouldReverse(lastPosition.y);
            lastTime = Time.unscaledTime;
            velocity = Vector2.zero;
        }
        else if (Input.GetMouseButton(0) && isTouching)
        {
            float deltaTime = Time.unscaledTime - lastTime;
            if (deltaTime > 0f)
            {
                Vector2 currentPosition = Input.mousePosition;
                Vector2 deltaPos = Reverse
                    ? currentPosition - lastPosition
                    : lastPosition - currentPosition;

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
    /// 限制最大釋放速度
    /// </summary>
    public Vector2 GetReleasedVelocity()
    {
        if (Mathf.Abs(velocity.x) > 10000f)
            velocity = new Vector2(Mathf.Clamp(velocity.x, -10000f, 10000f), 0f);
        return velocity;
    }

    #endregion

    public void Dispose()
    {
        if (rotatePlanetToken != null)
        {
            rotatePlanetToken.Cancel();
            rotatePlanetToken.Dispose();
            rotatePlanetToken = null;
        }
    }

    private void OnDestroy()
    {
        Dispose();
    }
}
