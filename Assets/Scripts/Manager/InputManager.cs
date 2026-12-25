using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

[AutoStaticsCleanup]
public partial class InputManager : MonoBehaviour {
    public static InputManager Instance { get; private set; }

    public event EventHandler OnZoomToFullActionStarted;
    public event EventHandler OnZoomToFullActionCanceled;
    public event EventHandler OnSelectActionStarted;
    public event EventHandler OnSelectActionCanceled;
    public event EventHandler OnCommandAction;

    private InputActions inputActions;
    // Select Action Started
    private bool isSelectActionStartedPending;
    private bool isSelectActionStartedPointerCheckPending;
    private int selectActionStartedPointerId;
    // Command Action
    private bool isCommandActionPending;
    private bool isCommandActionPointerCheckPending;
    private int commandActionPointerId;

    private void Awake() {
        if (Instance && Instance != this) {
            Debug.LogError($"There is more than one InputManager instance! {transform} - {Instance}");
            Destroy(gameObject);
            return;
        }
        Instance = this;

        inputActions = new InputActions();
        inputActions.Enable();
        inputActions.General.ZoomToFull.started += ZoomToFull_started;
        inputActions.General.ZoomToFull.canceled += ZoomToFull_canceled;
        inputActions.General.Select.started += Select_started;
        inputActions.General.Select.canceled += Select_canceled;
        inputActions.General.Command.performed += Command_performed;
    }

    private void LateUpdate() {
        if (isSelectActionStartedPending) {
            HandleSelectActionStarted();
        }

        if (isCommandActionPending) {
            HandleCommandAction();
        }
    }

    private void OnDestroy() {
        inputActions.General.Select.performed -= Select_canceled;
        inputActions.General.Command.performed -= Command_performed;

        inputActions.Dispose();
        inputActions.Disable();
    }

    private void ZoomToFull_started(InputAction.CallbackContext obj) {
        OnZoomToFullActionStarted?.Invoke(this, EventArgs.Empty);
    }

    private void ZoomToFull_canceled(InputAction.CallbackContext obj) {
        OnZoomToFullActionCanceled?.Invoke(this, EventArgs.Empty);
    }

    private void Select_started(InputAction.CallbackContext context) {
        isSelectActionStartedPending = true;
        isSelectActionStartedPointerCheckPending =
            TryGetPointerId(context, out selectActionStartedPointerId);
    }

    private void HandleSelectActionStarted() {
        isSelectActionStartedPending = false;

        if (!isSelectActionStartedPointerCheckPending ||
            !IsPointerOverUI(selectActionStartedPointerId
        )) {
            OnSelectActionStarted?.Invoke(this, EventArgs.Empty);
        }
    }

    private void Select_canceled(InputAction.CallbackContext context) {
        OnSelectActionCanceled?.Invoke(this, EventArgs.Empty);
    }

    private void Command_performed(InputAction.CallbackContext context) {
        isCommandActionPending = true;
        isCommandActionPointerCheckPending =
            TryGetPointerId(context, out commandActionPointerId);
    }

    private void HandleCommandAction() {
        isCommandActionPending = false;

        if (!isCommandActionPointerCheckPending ||
            !IsPointerOverUI(commandActionPointerId
        )) {
            OnCommandAction?.Invoke(this, EventArgs.Empty);
        }
    }

    public Vector2 GetPanActionInputVector() {
        return inputActions.General.Pan.ReadValue<Vector2>();
    }

    public float GetZoomActionDelta() {
        return inputActions.General.Zoom.ReadValue<Vector2>().y;
    }

    public float GetRotateActionValue() {
        return inputActions.General.Rotate.ReadValue<float>();
    }

    public Vector2 GetPointActionPosition() {
        return inputActions.General.Point.ReadValue<Vector2>();
    }

    public bool IsMultiSelectHeld() {
        return inputActions.General.MultiSelectModifier.IsPressed();
    }

    private bool TryGetPointerId(InputAction.CallbackContext context, out int pointerId) {
        pointerId = -1;

        if (context.control.device is Mouse)
            return true;

        if (context.control.device is Touchscreen &&
            context.control.parent is TouchControl touch) {
            pointerId = touch.touchId.ReadValue();
            return true;
        }

        return false;
    }

    private bool IsPointerOverUI(int pointerId) {
        return EventSystem.current != null &&
               EventSystem.current.IsPointerOverGameObject(pointerId);
    }
}
