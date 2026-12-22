using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[AutoStaticsCleanup]
public partial class UnitManager : MonoBehaviour {
    //public static UnitManager Instance { get; private set; }

    [SerializeField, Tooltip("The layers containing objects that can be selected.")]
    private LayerMask selectableLayerMask;

    private ISelectable currentSelectable = null;

    private void Awake() {
        //if (Instance && Instance != this) {
        //    Debug.LogError($"There is more than one UnitManager instance! {transform} - {Instance}");
        //    Destroy(gameObject);
        //    return;
        //}
        //Instance = this;
    }

    private void Update() {
        if (Mouse.current.leftButton.wasPressedThisFrame &&
            !EventSystem.current.IsPointerOverGameObject()
        ) {
            HandleSelection();
        }
    }

    private void HandleSelection() {
        if (UtilsClass.TryGetComponentFromRaycast(
            Camera.main,
            Pointer.current.position.ReadValue(),
            out ISelectable selectable,
            selectableLayerMask
        )) {
            if (selectable != currentSelectable) {
                currentSelectable?.Deselect();

                currentSelectable = selectable;

                currentSelectable.Select();
            }
        } else {
            currentSelectable?.Deselect();
        }
    }
}
