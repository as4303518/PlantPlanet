using UnityEngine;

public class Zoom : MonoBehaviour
{
    /// <summary>
    /// 縮放比例（0 = 最遠, 1 = 最近）
    /// </summary>
    [SerializeField]
    public float zoomValue = 1f;

    [SerializeField]
    private Camera cam = null;

    /// <summary>
    /// 相機初始高度
    /// </summary>
    [SerializeField]
    private float cameraInitialVexYZoom = -2.5f;

    /// <summary>
    /// 基礎近距離 orthographicSize
    /// </summary>
    [SerializeField]
    private float baseOrthographicSize = 2f;

    /// <summary>
    /// 最高增加上限
    /// </summary>
    [SerializeField]
    private float cameraOrthographicZoom = 2.5f;

    /// <summary>
    /// 高度變化幅度
    /// </summary>
    [SerializeField]
    private float cameraVexYZoom = 2.1f;

    /// <summary>
    /// 設計基準寬高比（原本 1080x1920 = 0.5625；在 390x844 更瘦長螢幕上會自動放大 orthographicSize 保持水平可視寬度一致）
    /// </summary>
    [SerializeField]
    private float referenceAspect = 1080f / 1920f;

    [SerializeField]
    private float touchZoomSpeed = 0.002f;

    public bool canMove = true;

    private float lastAppliedAspect = -1f;
    private float lastAppliedZoom = -1f;

    private void Start()
    {
        Init();
    }

    public void Init()
    {
        if (cam == null) cam = Camera.main;
        ApplyCameraState(force: true);
    }

    private void Update()
    {
        if (cam == null) return;

        // 螢幕解析度或比例改變時（例如切到 390x844），自動重新套用攝影機補償
        if (!Mathf.Approximately(cam.aspect, lastAppliedAspect))
        {
            ApplyCameraState(force: true);
        }

        if (!canMove) return;
        DetectScaleState();
    }

    /// <summary>
    /// 偵測縮放輸入（支援編輯器/PC 滾輪與手機雙指縮放）
    /// </summary>
    private void DetectScaleState()
    {
        bool changed = false;

#if UNITY_ANDROID || UNITY_IOS
        if (Input.touchCount == 2)
        {
            Touch touch0 = Input.GetTouch(0);
            Touch touch1 = Input.GetTouch(1);

            Vector2 touch0Prev = touch0.position - touch0.deltaPosition;
            Vector2 touch1Prev = touch1.position - touch1.deltaPosition;

            float prevMagnitude = (touch0Prev - touch1Prev).magnitude;
            float curMagnitude = (touch0.position - touch1.position).magnitude;
            float delta = curMagnitude - prevMagnitude;

            if (!Mathf.Approximately(delta, 0f))
            {
                zoomValue = Mathf.Clamp01(zoomValue + delta * touchZoomSpeed);
                changed = true;
            }
        }
#endif

#if UNITY_EDITOR || UNITY_STANDALONE
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (!Mathf.Approximately(scroll, 0f))
        {
            zoomValue = Mathf.Clamp01(zoomValue + scroll);
            changed = true;
        }
#endif

        if (changed)
        {
            ApplyCameraState(force: false);
        }
    }

    private void ApplyCameraState(bool force)
    {
        if (cam == null) return;
        if (!force && Mathf.Approximately(zoomValue, lastAppliedZoom) && Mathf.Approximately(cam.aspect, lastAppliedAspect))
            return;

        SetCameraStateFromZoomValue(zoomValue);
        lastAppliedZoom = zoomValue;
        lastAppliedAspect = cam.aspect;
    }

    /// <summary>
    /// 設置 zoom 值並依螢幕寬高比自動補償 orthographicSize（避免 390x844 瘦長螢幕左右裁切星球）
    /// </summary>
    private void SetCameraStateFromZoomValue(float zoom)
    {
        float aspectScale = (cam.aspect > 0f && cam.aspect < referenceAspect)
            ? referenceAspect / cam.aspect
            : 1f;

        var localPos = cam.transform.localPosition;
        cam.transform.localPosition = new Vector3(localPos.x, cameraInitialVexYZoom + zoom * cameraVexYZoom, localPos.z);
        cam.orthographicSize = (baseOrthographicSize + (1f - zoom) * cameraOrthographicZoom) * aspectScale;
    }
}
