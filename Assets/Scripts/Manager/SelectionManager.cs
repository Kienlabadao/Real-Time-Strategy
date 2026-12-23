using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[AutoStaticsCleanup]
public partial class SelectionManager : MonoBehaviour, IInputHandler {
    public static SelectionManager Instance { get; private set; }

    [SerializeField, Tooltip("The layers containing objects that can be selected.")]
    private LayerMask selectableLayerMask;
    [SerializeField, Tooltip("The initial capacity allocated for selected selectables.")]
    private int initialSelectedCapacity = 20;

    private HashSet<ISelectable> selectedSelectableHashSet;
    private HashSet<Unit> selectionBoxTargetUnitHashSet;

    private void Awake() {
        if (Instance && Instance != this) {
            Debug.LogError($"There is more than one SelectionManager instance! {transform} - {Instance}");
            Destroy(gameObject);
            return;
        }
        Instance = this;

        selectedSelectableHashSet = new HashSet<ISelectable>(initialSelectedCapacity);
        selectionBoxTargetUnitHashSet = new HashSet<Unit>(initialSelectedCapacity);
    }

    private void Update() {
        if (Mouse.current.leftButton.wasPressedThisFrame &&
            !EventSystem.current.IsPointerOverGameObject()
        ) {
            TryHandleSelection();
        }
    }

    private bool TryHandleSelection() {
        if (UtilsClass.TryGetComponentFromRaycast(
            Camera.main,
            Pointer.current.position.ReadValue(),
            out ISelectable selectable,
            float.MaxValue,
            selectableLayerMask
        )) {
            if (!selectedSelectableHashSet.Contains(selectable)) {
                DeselectAll();

                selectedSelectableHashSet.Add(selectable);

                selectable.Select();

                EventBus<OnSeletedEvent>.Raise(new OnSeletedEvent {
                    selectedSelectableHashSet = selectedSelectableHashSet
                });

                return true;
            } else {
                return false;
            }
        } else {
            DeselectAll();

            EventBus<OnDeselectedEvent>.Raise(new OnDeselectedEvent {
                selectedSelectableHashSet = selectedSelectableHashSet
            });

            return true;
        }
    }

    private void DeselectAll() {
        foreach (ISelectable selectable in selectedSelectableHashSet) {
            selectable.Deselect();
        }

        selectedSelectableHashSet.Clear();
    }

    public bool TryHandleInput() {
        return TryHandleSelection();
    }

    public void UpdateDragSelectUnits(Bounds bounds) {
        selectionBoxTargetUnitHashSet.Clear();

        foreach (Unit unit in UnitManager.Instance.GetUnitHashSet()) {
            Vector2 unitPosition = Camera.main.WorldToScreenPoint(unit.transform.position);

            if (bounds.Contains(unitPosition)) {
                selectionBoxTargetUnitHashSet.Add(unit);
            }
        }
    }

    public void ApplyDragSelection() {
        DeselectAll();

        foreach (Unit unit in selectionBoxTargetUnitHashSet) {
            selectedSelectableHashSet.Add(unit);
        }

        EventBus<OnSeletedEvent>.Raise(new OnSeletedEvent {
            selectedSelectableHashSet = selectedSelectableHashSet
        });
    }
}
