using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 關卡星球攝影機與操作控制器：
    /// 負責滾輪／雙指縮放、HUD 安全視窗置中計算，以及繞星球中心的自然慣性拖曳旋轉
    /// </summary>
    public class PlanetCameraController
    {
        private const float PlanetRadius = 2.05f;
        private const float PlanetVisualRadius = 3.60f;
        private const float SingleLandHalfHeight = 1.55f;
        private const float ZoomInFocusY = 1.65f;
        private const float CameraSmoothRate = 12f;
        private const float VelocitySmoothRate = 18f;
        private const float InertiaDeceleration = 4.2f;
        private const float MaxAngularVelocity = 540f;

        private Camera cam;
        private Transform planetRoot;
        private LevelHUD hud;
        private Action<Vector3> onTapScreenPos;
        private int landCount = 8;

        private float planetRotationZ;
        private float angularVelocity;
        private float targetZoom01;
        private float currentZoom01;
        private bool dragging;
        private bool pinching;
        private bool pointerStartedOverUI;
        private Vector3 dragStartScreen;
        private Vector3 lastMouseScreen;

        /// <summary>目前星球繞 Z 軸旋轉的角度。</summary>
        public float RotationZ => planetRotationZ;

        /// <summary>綁定攝影機、星球根節點與 HUD，並立即初始化鏡頭構圖。</summary>
        public void Bind(Camera mainCamera, Transform root, LevelHUD levelHud, int planetLandCount, Action<Vector3> onTapCallback)
        {
            cam = mainCamera;
            planetRoot = root;
            hud = levelHud;
            onTapScreenPos = onTapCallback;
            landCount = Mathf.Max(1, planetLandCount);

            planetRotationZ = 0f;
            angularVelocity = 0f;
            targetZoom01 = 0f;
            currentZoom01 = 0f;
            dragging = false;
            pinching = false;

            UpdateCameraFraming(true, 0f);
        }

        /// <summary>重設互動與慣性狀態。</summary>
        public void Reset()
        {
            cam = null;
            planetRoot = null;
            hud = null;
            onTapScreenPos = null;
            angularVelocity = 0f;
            dragging = false;
            pinching = false;
        }

        /// <summary>直接設定縮放比例（0 = 全星球、1 = 單塊土地），可選立即套用。</summary>
        public void SetZoomNormalized(float zoom01, bool immediate = false)
        {
            targetZoom01 = Mathf.Clamp01(zoom01);
            if (immediate)
            {
                currentZoom01 = targetZoom01;
                UpdateCameraFraming(true, 0f);
            }
        }

        /// <summary>每幀處理拖曳旋轉、慣性減速、縮放輸入與鏡頭平滑追蹤。</summary>
        public void Tick()
        {
            if (cam == null || planetRoot == null) return;

            float dt = Time.unscaledDeltaTime;
            bool overUI = IsPointerOverUI();

            if (Input.touchCount == 2)
            {
                HandlePinchZoom();
            }
            else
            {
                if (pinching && Input.touchCount == 0) pinching = false;
                HandleScrollZoom(overUI);
                if (!pinching) HandleDragAndTap(overUI, dt);
            }

            if (!dragging && Mathf.Abs(angularVelocity) > 0.01f)
            {
                planetRotationZ += angularVelocity * dt;
                planetRoot.localEulerAngles = new Vector3(0f, 0f, planetRotationZ);
                angularVelocity *= Mathf.Exp(-InertiaDeceleration * dt);
                if (Mathf.Abs(angularVelocity) < 0.5f) angularVelocity = 0f;
            }

            UpdateCameraFraming(false, dt);
        }

        private void HandlePinchZoom()
        {
            Touch t0 = Input.GetTouch(0);
            Touch t1 = Input.GetTouch(1);
            bool touchOverUI = EventSystem.current != null &&
                (EventSystem.current.IsPointerOverGameObject(t0.fingerId) || EventSystem.current.IsPointerOverGameObject(t1.fingerId));
            if (touchOverUI) return;

            dragging = false;
            pinching = true;
            angularVelocity = 0f;

            Vector2 prevPos0 = t0.position - t0.deltaPosition;
            Vector2 prevPos1 = t1.position - t1.deltaPosition;
            float prevDist = Vector2.Distance(prevPos0, prevPos1);
            float currDist = Vector2.Distance(t0.position, t1.position);
            float refDim = Mathf.Max(200f, Mathf.Min(Screen.width, Screen.height));
            targetZoom01 = Mathf.Clamp01(targetZoom01 + (currDist - prevDist) / refDim * 1.8f);
        }

        private void HandleScrollZoom(bool overUI)
        {
            if (overUI) return;
            float scroll = Input.mouseScrollDelta.y;
            if (Mathf.Abs(scroll) > 0.01f)
                targetZoom01 = Mathf.Clamp01(targetZoom01 + scroll * 0.12f);
        }

        private void HandleDragAndTap(bool overUI, float dt)
        {
            if (Input.GetMouseButtonDown(0))
            {
                pointerStartedOverUI = overUI;
                if (!pointerStartedOverUI)
                {
                    dragging = true;
                    angularVelocity = 0f;
                    dragStartScreen = Input.mousePosition;
                    lastMouseScreen = Input.mousePosition;
                }
            }
            else if (Input.GetMouseButton(0) && dragging)
            {
                Vector3 currScreen = Input.mousePosition;
                float deltaAngle = ComputeDragAngleDelta(lastMouseScreen, currScreen);
                lastMouseScreen = currScreen;

                if (Mathf.Abs(deltaAngle) > 0.0001f)
                {
                    planetRotationZ += deltaAngle;
                    planetRoot.localEulerAngles = new Vector3(0f, 0f, planetRotationZ);
                }

                if (dt > 0.0001f)
                {
                    float instantVel = Mathf.Clamp(deltaAngle / dt, -MaxAngularVelocity, MaxAngularVelocity);
                    float blend = 1f - Mathf.Exp(-VelocitySmoothRate * dt);
                    angularVelocity = Mathf.Lerp(angularVelocity, instantVel, blend);
                }
            }
            else if (Input.GetMouseButtonUp(0) && dragging)
            {
                dragging = false;
                if (!pointerStartedOverUI && Vector3.Distance(dragStartScreen, Input.mousePosition) < 12f)
                {
                    angularVelocity = 0f;
                    if (onTapScreenPos != null) onTapScreenPos(Input.mousePosition);
                }
            }
        }

        private static bool IsPointerOverUI()
        {
            if (EventSystem.current == null) return false;
            if (Input.touchCount > 0)
                return EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
            return EventSystem.current.IsPointerOverGameObject();
        }

        private float ComputeDragAngleDelta(Vector3 prevScreen, Vector3 currScreen)
        {
            Vector3 delta = currScreen - prevScreen;
            if (delta.sqrMagnitude < 0.0001f) return 0f;

            Vector3 center3 = cam.WorldToScreenPoint(planetRoot.position);
            Vector2 center = new Vector2(center3.x, center3.y);
            Vector2 prevDir = new Vector2(prevScreen.x, prevScreen.y) - center;
            Vector2 currDir = new Vector2(currScreen.x, currScreen.y) - center;

            if (prevDir.sqrMagnitude > 576f && currDir.sqrMagnitude > 576f)
                return Vector2.SignedAngle(prevDir, currDir);

            float degPerPixel = 180f / Mathf.Max(320f, Screen.width);
            return -delta.x * degPerPixel;
        }

        private void UpdateCameraFraming(bool immediate, float dt)
        {
            if (cam == null) return;

            float topFrac = 0f;
            float bottomFrac = 0f;
            if (hud != null) hud.GetSafeViewportInsets(out topFrac, out bottomFrac);

            float safeH = Mathf.Max(0.25f, 1f - topFrac - bottomFrac);
            float safeW = 0.94f;
            float aspect = Mathf.Max(0.2f, cam.aspect);

            float singleLandHalfWidth = Mathf.Clamp(PlanetRadius * Mathf.Sin(Mathf.PI / landCount) + 0.45f, 0.95f, 1.35f);
            float maxOrthoSize = Mathf.Max(PlanetVisualRadius / safeH, PlanetVisualRadius / (safeW * aspect));
            float minOrthoSize = Mathf.Min(
                Mathf.Max(SingleLandHalfHeight / safeH, singleLandHalfWidth / (safeW * aspect)),
                maxOrthoSize);

            if (immediate)
            {
                currentZoom01 = targetZoom01;
            }
            else
            {
                float t = 1f - Mathf.Exp(-CameraSmoothRate * dt);
                currentZoom01 = Mathf.Lerp(currentZoom01, targetZoom01, t);
            }

            float targetSize = Mathf.Lerp(maxOrthoSize, minOrthoSize, currentZoom01);
            float focusWorldY = Mathf.Lerp(0f, ZoomInFocusY, currentZoom01);
            float safeCenterY = (bottomFrac + (1f - topFrac)) * 0.5f;

            if (immediate)
            {
                cam.orthographicSize = targetSize;
                float targetCamY = focusWorldY + (0.5f - safeCenterY) * 2f * targetSize;
                Vector3 pos = cam.transform.position;
                cam.transform.position = new Vector3(0f, targetCamY, pos.z);
            }
            else
            {
                float t = 1f - Mathf.Exp(-CameraSmoothRate * dt);
                float nextSize = Mathf.Lerp(cam.orthographicSize, targetSize, t);
                cam.orthographicSize = nextSize;
                float targetCamY = focusWorldY + (0.5f - safeCenterY) * 2f * nextSize;
                Vector3 pos = cam.transform.position;
                pos.x = Mathf.Lerp(pos.x, 0f, t);
                pos.y = Mathf.Lerp(pos.y, targetCamY, t);
                cam.transform.position = pos;
            }
        }
    }
}
