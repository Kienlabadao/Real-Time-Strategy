using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraHandler : MonoBehaviour {
    private const float ZOOM_STOPPING_DISTANCE = .1f;

    [SerializeField] private CinemachineCamera cinemachineCamera;
    [SerializeField] private float panSpeed = 15f;
    [SerializeField] private float minZoomDistance = 5f;
    [SerializeField] private float zoomSpeed = 5f;
    [SerializeField] private float rotationSpeed = 100f;

    private CinemachineFollow cinemachineFollow;
    private Vector3 startingFollowOffset;
    private Vector3 zoomFollowOffset;
    private float zoomProgress = 0;

    private void Awake() {
        if (!cinemachineCamera.TryGetComponent(out cinemachineFollow)) {
            Debug.LogError(
                "Cinemachine Camera did not have CinemachineFollow. Zoom functionality will not work!"
            );
        }

        startingFollowOffset = cinemachineFollow.FollowOffset;
        zoomFollowOffset = new(
            startingFollowOffset.x,
            minZoomDistance,
            startingFollowOffset.z
        );
    }

    private void Update() {
        HandlePanning();
        HandleZooming();
        //HandleRotation();
    }

    private void HandlePanning() {
        Vector3 inputVector = Vector3.zero;

        if (Keyboard.current.wKey.isPressed) {
            inputVector.z = 1f;
        }
        if (Keyboard.current.sKey.isPressed) {
            inputVector.z = -1f;
        }
        if (Keyboard.current.aKey.isPressed) {
            inputVector.x = -1f;
        }
        if (Keyboard.current.dKey.isPressed) {
            inputVector.x = 1f;
        }

        inputVector = inputVector.normalized;

        // Account camera rotation into movement
        //Vector3 moveDirection = transform.forward * inputVector.z + transform.right * inputVector.x;

        transform.position += panSpeed * Time.deltaTime * inputVector;
    }

    private void HandleZooming() {
        float zoomAmount = Time.deltaTime * zoomSpeed;
        float previousZoomProgress = zoomProgress;

        if (Keyboard.current.shiftKey.isPressed) {
            zoomProgress += zoomAmount;
        } else {
            zoomProgress -= zoomAmount;
        }
        zoomProgress = Mathf.Clamp01(zoomProgress);

        if (zoomProgress != previousZoomProgress) {
            cinemachineFollow.FollowOffset = Vector3.Slerp(
                startingFollowOffset,
                zoomFollowOffset,
                zoomProgress
            );
        }
    }

    private void HandleRotation() {
        Vector3 inputVector = Vector3.zero;

        if (Keyboard.current.qKey.isPressed) {
            inputVector.y = 1f;
        }
        if (Keyboard.current.eKey.isPressed) {
            inputVector.y = -1f;
        }

        transform.eulerAngles += rotationSpeed * Time.deltaTime * inputVector;
    }
}
