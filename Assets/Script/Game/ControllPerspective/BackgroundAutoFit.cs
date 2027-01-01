using UnityEngine;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 讓 2D 背景 SpriteRenderer 自動覆蓋 Orthographic Camera 的整個可視範圍，
    /// 確保在 390x844 瘦長螢幕與最遠縮放（zoomValue = 0）下也不會露出邊緣穿幫。
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class BackgroundAutoFit : MonoBehaviour
    {
        [SerializeField]
        private Camera targetCamera;

        [SerializeField]
        private float paddingScale = 1.05f;

        private SpriteRenderer spriteRenderer;
        private float lastOrthoSize = -1f;
        private float lastAspect = -1f;
        private Vector3 lastCamPos;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (targetCamera == null) targetCamera = Camera.main;
        }

        private void Start()
        {
            FitToCamera(force: true);
        }

        private void LateUpdate()
        {
            FitToCamera(force: false);
        }

        public void FitToCamera(bool force)
        {
            if (targetCamera == null) targetCamera = Camera.main;
            if (targetCamera == null || spriteRenderer == null || spriteRenderer.sprite == null) return;

            var camPos = targetCamera.transform.position;
            if (!force &&
                Mathf.Approximately(targetCamera.orthographicSize, lastOrthoSize) &&
                Mathf.Approximately(targetCamera.aspect, lastAspect) &&
                camPos == lastCamPos)
            {
                return;
            }

            float camHeight = targetCamera.orthographicSize * 2f;
            float camWidth = camHeight * targetCamera.aspect;

            Vector2 spriteSize = spriteRenderer.sprite.bounds.size;
            if (spriteSize.x <= 0f || spriteSize.y <= 0f) return;

            // 等比例放大直到寬高皆完全覆蓋攝影機視野（Aspect Fill）
            float requiredScale = Mathf.Max(camWidth / spriteSize.x, camHeight / spriteSize.y) * paddingScale;
            float finalScale = Mathf.Max(1f, requiredScale);

            transform.localScale = new Vector3(finalScale, finalScale, 1f);
            transform.position = new Vector3(camPos.x, camPos.y, transform.position.z);

            lastOrthoSize = targetCamera.orthographicSize;
            lastAspect = targetCamera.aspect;
            lastCamPos = camPos;
        }
    }
}
