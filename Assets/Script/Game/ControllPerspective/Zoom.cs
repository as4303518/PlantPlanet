using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class Zoom : MonoBehaviour
{


    [SerializeField]
    /// <summary>
    /// 滑鼠滾輪的值
    /// </summary>
    public float zoomValue=1;
    [SerializeField]
    private Camera cam = null;

    /// <summary>
    /// 相機初始高度
    /// </summary>
    [SerializeField]
    private float cameraInitialVexYZoom = -2.5f;

    /// <summary>
    /// 最高增加上限
    /// </summary>
    [SerializeField]
    private float cameraOrthographicZoom=2.5f;
    /// <summary>
    /// 高度
    /// </summary>
    [SerializeField]
    private float cameraVexYZoom=2.1f;

    public bool canMove = true;

    private CancellationTokenSource zoomToken= new CancellationTokenSource();

    public void Init()
    {
       // DetectScaleState(zoomToken.Token).Forget();
    }

    private void Update()
    {
        if (!canMove) return;
        DetectScaleState();
    }

    /// <summary>
    /// �����Y�񪬺A
    /// </summary>
    private void DetectScaleState()
    {

#if UNITY_ANDROID || UNITY_IOS
            if (Input.touchCount == 2)
            {
                Touch touch0 = Input.GetTouch(0);
                Touch touch1 = Input.GetTouch(1);

                // ��e�����m
                Vector2 touch0Cur = touch0.position;
                Vector2 touch1Cur = touch1.position;

                // �e�@�V����m
                Vector2 touch0Prev = touch0.position - touch0.deltaPosition;
                Vector2 touch1Prev = touch1.position - touch1.deltaPosition;

                // �e��Z��
                float prevMagnitude = (touch0Prev - touch1Prev).magnitude;
                float curMagnitude = (touch0Cur - touch1Cur).magnitude;

                float delta = curMagnitude - prevMagnitude;

                // ���ܬ۾��Y��
                //  cam.orthographicSize -= delta * zoomSpeed;
                //   cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, minZoom, maxZoom);
            }
#endif
#if UNITY_EDITOR
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            zoomValue += scroll;
            zoomValue = Mathf.Clamp01(zoomValue);
            SetCameraStateFromZoomValue(zoomValue);
#endif

    }
    /// <summary>
    /// 設置zoom值反饋到攝影機的設定上
    /// </summary>
    private void SetCameraStateFromZoomValue(float zoom)
    {
        cam.transform.localPosition = new Vector3(0, cameraInitialVexYZoom+zoom *cameraVexYZoom, cam.transform.position.z);
        cam.orthographicSize =2+ (1-zoom)*cameraOrthographicZoom;

    }




}
