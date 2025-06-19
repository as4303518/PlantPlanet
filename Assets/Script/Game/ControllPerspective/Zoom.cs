using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class Zoom : MonoBehaviour
{


    [SerializeField]
    /// <summary>
    /// 縮放值(藉此控制上限)0-1
    /// </summary>
    private float zoomValue=1;
    [SerializeField]
    private Camera cam = null;
    /// <summary>
    /// 攝影機縮放級距
    /// </summary>
    [SerializeField]
    private float cameraOrthographicZoom=2.5f;
    /// <summary>
    /// 攝影機y軸變化級距  2.1
    /// </summary>
    [SerializeField]
    private float cameraVexYZoom=2.1f;

    private CancellationTokenSource zoomToken= new CancellationTokenSource();

    private void Start()
    {
        DetectScaleState(zoomToken.Token).Forget();
    }

    /// <summary>
    /// 偵測縮放狀態
    /// </summary>
    private async UniTask DetectScaleState(CancellationToken token)
    {

        while (true)
        {
            await UniTask.Yield(token);
#if UNITY_ANDROID || UNITY_IOS
            if (Input.touchCount == 2)
            {
                Touch touch0 = Input.GetTouch(0);
                Touch touch1 = Input.GetTouch(1);

                // 當前兩指位置
                Vector2 touch0Cur = touch0.position;
                Vector2 touch1Cur = touch1.position;

                // 前一幀的位置
                Vector2 touch0Prev = touch0.position - touch0.deltaPosition;
                Vector2 touch1Prev = touch1.position - touch1.deltaPosition;

                // 前後距離
                float prevMagnitude = (touch0Prev - touch1Prev).magnitude;
                float curMagnitude = (touch0Cur - touch1Cur).magnitude;

                float delta = curMagnitude - prevMagnitude;

                // 改變相機縮放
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
        }//---while

    }
    /// <summary>
    /// 根據設置的值改變攝影機的數值狀態
    /// </summary>
    private void SetCameraStateFromZoomValue(float zoom)
    {
        cam.transform.localPosition = new Vector3(0, zoom*cameraVexYZoom, cam.transform.position.z);
        cam.orthographicSize =2+ (1-zoom)*cameraOrthographicZoom;

    }




}
