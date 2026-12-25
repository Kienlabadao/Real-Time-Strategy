using Unity.Cinemachine;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CameraHandler : MonoBehaviour {
    private const float ZOOM_STOPPING_DISTANCE = 0.1f;

    [Header("Camera Settings")]
    [SerializeField, Tooltip("The Cinemachine camera used to control the camera view.")]
    private CinemachineCamera cinemachineCamera;

    [SerializeField, Tooltip("The 2D collider defining the boundaries that restrict camera movement.")]
    private Collider cameraBound;

    [Header("Camera Movement")]
    [SerializeField, Tooltip("Speed at which the camera moves when using keyboard, controller, or UI inputs.")]
    private float inputPanSpeed = 15f;

    [Header("Camera Zoom")]
    [SerializeField, Tooltip("Whether zoom direction is inverted when using mouse scroll wheel (Normal zoom in by scroll up and vice versa).")]
    private bool isMouseScrollZoomInverted = false;

    [SerializeField, Tooltip("Follow offset used by CinemachineFollow when fully zoomed.")]
    private Vector3 fullyZoomedFollowOffset = new(0f, 5f, 0f);

    [SerializeField, Tooltip("Controls how quickly the camera zooms with keyboard, controller, or button inputs.")]
    private float inputZoomSpeed = 5f;

    [SerializeField, Tooltip("Controls how quickly the camera zooms with mouse scroll input.")]
    private float mouseScrollZoomSpeed = 5f;

    [SerializeField, Tooltip("Controls how smoothly the camera transitions towards the target zoom.")]
    private float zoomSmoothingSpeed = 7f;

    [Header("Camera Rotation")]
    [SerializeField, Tooltip("Maximum rotation angle allowed when rotating the camera.")]
    private float maxRotationAngle = 90f;

    [SerializeField, Tooltip("Speed at which the camera rotates.")]
    private float rotationSpeed = 10f;


    [Header("Edge Scrolling")]
    [SerializeField, Tooltip("Whether edge scrolling is enabled by default.")]
    private bool defaultEnableEdgeScrolling = true;

    [SerializeField, Tooltip("Width of the screen edge area that triggers camera scrolling, in pixels.")]
    private float edgeScrollingSize = 30f;

    [SerializeField, Tooltip("Speed at which the camera moves when scrolling near the screen edges.")]
    private float edgeScrollingPanSpeed = 15f;

    private Camera outputCamera;
    private CinemachineFollow cinemachineFollow;

    // Zoom
    private Vector3 startingZoomFollowOffset;
    private Vector3 currentZoomFollowOffset;
    private Vector3 targetZoomFollowOffset;
    // Start off with no zoom
    private float zoomProgress = 0;
    private bool isZoomToFullActionActive = false;

    // Rotation
    private float startingRotationAngle;
    private float currentRotationAngle;
    private float targetRotationAngle;

    // Edge scrolling
    private bool enableEdgeScrolling;

    private void Awake() {
        if (!cinemachineCamera.TryGetComponent(out cinemachineFollow)) {
            Debug.LogError(
                "Cinemachine Camera did not have CinemachineFollow. Zoom functionality will not work!"
            );
        }

        startingZoomFollowOffset = cinemachineFollow.FollowOffset;
        currentZoomFollowOffset = startingZoomFollowOffset;
        targetZoomFollowOffset = startingZoomFollowOffset;

        startingRotationAngle = transform.eulerAngles.y;
        currentRotationAngle = startingRotationAngle;
        targetRotationAngle = currentRotationAngle;

        enableEdgeScrolling = defaultEnableEdgeScrolling;
    }

    private void Start() {
        InputManager.Instance.OnZoomToFullActionStarted += InputManager_OnZoomToFullActionStarted;
        InputManager.Instance.OnZoomToFullActionCanceled += InputManager_OnZoomToFullActionCanceled;

        outputCamera = GetUnityCamera(cinemachineCamera);
    }

    private void OnDestroy() {
        InputManager.Instance.OnZoomToFullActionStarted -= InputManager_OnZoomToFullActionStarted;
        InputManager.Instance.OnZoomToFullActionCanceled -= InputManager_OnZoomToFullActionCanceled;
    }

    private void Update() {
        HandlePanning();
        HandleZooming();
        HandleRotation();
    }

    private void InputManager_OnZoomToFullActionStarted(object sender, System.EventArgs e) {
        isZoomToFullActionActive = true;
    }

    private void InputManager_OnZoomToFullActionCanceled(object sender, System.EventArgs e) {
        zoomProgress = 0;

        isZoomToFullActionActive = false;
    }

    private void HandlePanning() {
        Vector3 moveVector = Vector3.zero;

        moveVector += GetPanningInput();

        if (enableEdgeScrolling) {
            moveVector += GetPanningEdgeScrolling();
        }

        // Account camera rotation into movement
        Vector3 moveDirection = transform.forward * moveVector.z + transform.right * moveVector.x;
        Vector3 movePosition = transform.position + (Time.deltaTime * moveDirection);

        movePosition = ClampCameraPositionToBounds(movePosition);

        transform.position = movePosition;
    }

    private Vector3 GetPanningInput() {
        Vector2 inputVector = InputManager.Instance.GetPanActionInputVector();

        return new Vector3(
            inputVector.x,
            0f,
            inputVector.y
        ) * inputPanSpeed;
    }

    private Vector3 GetPanningEdgeScrolling() {
        Vector3 inputVector = Vector2.zero;
        Vector3 mousePos = InputManager.Instance.GetPointActionPosition();

        if (mousePos.x > Screen.width - edgeScrollingSize) {
            inputVector.x = 1f * edgeScrollingPanSpeed;
        } else if (mousePos.x < edgeScrollingSize) {
            inputVector.x = -1f * edgeScrollingPanSpeed;
        }

        if (mousePos.y > Screen.height - edgeScrollingSize) {
            inputVector.z = 1f * edgeScrollingPanSpeed;
        } else if (mousePos.y < edgeScrollingSize) {
            inputVector.z = -1f * edgeScrollingPanSpeed;
        }

        return inputVector;
    }

    private Vector3 ClampCameraPositionToBounds(Vector3 movePosition) {
        if (cameraBound != null) {
            Bounds bounds = cameraBound.bounds;
            float cameraHalfHeight = GetCameraHeight() / 2;
            float cameraHalfWidth = GetCameraWidth() / 2;

            movePosition.x = Mathf.Clamp(
                movePosition.x,
                bounds.min.x + cameraHalfWidth,
                bounds.max.x - cameraHalfWidth
            );
            movePosition.z = Mathf.Clamp(
                movePosition.z,
                bounds.min.z + cameraHalfHeight,
                bounds.max.z - cameraHalfHeight
            );
        }

        return movePosition;
    }

    private void HandleZooming() {
        SetInputZoomProgress();
        SetMouseScrollZoomProgress();
        zoomProgress = Mathf.Clamp01(zoomProgress);

        targetZoomFollowOffset = Vector3.Slerp(
            startingZoomFollowOffset,
            fullyZoomedFollowOffset,
            zoomProgress
        );

        if (currentZoomFollowOffset != targetZoomFollowOffset) {
            currentZoomFollowOffset = Vector3.Slerp(
                currentZoomFollowOffset,
                targetZoomFollowOffset,
                Time.deltaTime * zoomSmoothingSpeed
            );

            if (Vector3.Distance(
                currentZoomFollowOffset,
                targetZoomFollowOffset
            ) < ZOOM_STOPPING_DISTANCE) {
                currentZoomFollowOffset = targetZoomFollowOffset;
            }

            cinemachineFollow.FollowOffset = currentZoomFollowOffset;
        }
    }

    private void SetInputZoomProgress() {
        float zoomAmount = Time.deltaTime * inputZoomSpeed;

        if (isZoomToFullActionActive) {
            zoomProgress += zoomAmount;
        }
    }

    private void SetMouseScrollZoomProgress() {
        float zoomAmount = Time.deltaTime * mouseScrollZoomSpeed;
        float zoomDelta = isMouseScrollZoomInverted ?
            -(InputManager.Instance.GetZoomActionDelta()) :
            InputManager.Instance.GetZoomActionDelta();

        if (zoomDelta > 0) {
            zoomProgress += zoomAmount;
        } else if (zoomDelta < 0) {
            zoomProgress -= zoomAmount;
        }
    }

    private void HandleRotation() {
        float rotateInputValue = InputManager.Instance.GetRotateActionValue();

        if (rotateInputValue == 0f) {
            targetRotationAngle = startingRotationAngle;
        } else {
            targetRotationAngle = maxRotationAngle * rotateInputValue;
        }

        if (Mathf.Approximately(currentRotationAngle, targetRotationAngle)) {
            return;
        }

        currentRotationAngle = Mathf.LerpAngle(
            currentRotationAngle,
            targetRotationAngle,
            Time.deltaTime * rotationSpeed
        );

        transform.rotation = Quaternion.Euler(0f, currentRotationAngle, 0f);
    }

    private Camera GetUnityCamera(CinemachineCamera cinemachineCamera) {
        CinemachineBrain cinemachineBrain = CinemachineCore.FindPotentialTargetBrain(cinemachineCamera);

        if (cinemachineBrain != null) {
            return cinemachineBrain.OutputCamera;
        } else {
            Debug.LogError($"No matching CinemachineBrain found for '{cinemachineCamera.Name}'. Ensure an active CinemachineBrain exists in the scene with a matching Channel/Layer mask.", cinemachineCamera);

            return null;
        }
    }

    public float GetCameraAspectRatio() {
        return outputCamera.aspect;
    }

    public float GetCameraOrthographicSize() {
        return cinemachineCamera.Lens.OrthographicSize;
    }

    public float GetCameraHeight() {
        return GetCameraOrthographicSize() * 2;
    }

    public float GetCameraWidth() {
        return GetCameraHeight() * GetCameraAspectRatio();
    }
}
