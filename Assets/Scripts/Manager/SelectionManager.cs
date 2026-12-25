using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class SelectionManager : MonoBehaviour {
    public static SelectionManager Instance { get; private set; }

    [SerializeField, Tooltip("The layers containing objects that can be selected.")]
    private LayerMask selectableLayerMask;
    [SerializeField, Tooltip("The initial capacity allocated for selected selectables.")]
    private int initialSelectedCapacity = 20;

    private HashSet<ISelectable> selectedSelectableHashSet;
    private HashSet<BaseUnit> selectionBoxTargetUnitHashSet;

    private void Awake() {
        if (Instance && Instance != this) {
            Debug.LogError($"There is more than one SelectionManager instance! {transform} - {Instance}");
            Destroy(gameObject);
            return;
        }
        Instance = this;

        selectedSelectableHashSet = new HashSet<ISelectable>(initialSelectedCapacity);
        selectionBoxTargetUnitHashSet = new HashSet<BaseUnit>(initialSelectedCapacity);
    }

    private void Start() {
        InputManager.Instance.OnSelectActionStarted += InputManager_OnSelectActionStarted;
        InputManager.Instance.OnSelectActionCanceled += InputManager_OnSelectActionCanceled;
    }

    private void OnDestroy() {
        InputManager.Instance.OnSelectActionStarted -= InputManager_OnSelectActionStarted;
        InputManager.Instance.OnSelectActionCanceled -= InputManager_OnSelectActionCanceled;
    }

    private void InputManager_OnSelectActionStarted(object sender, EventArgs e) {
        EventBus<OnSelectionStarted>.Raise(new OnSelectionStarted { });
    }

    private void InputManager_OnSelectActionCanceled(object sender, System.EventArgs e) {
        if (!InputManager.Instance.IsMultiSelectHeld()) {
            DeselectAll();
        }

        HandleSingleSelection();
        ApplyDragSelection();

        EventBus<OnSelectionEnded>.Raise(new OnSelectionEnded { });

        if (selectedSelectableHashSet.Count > 0) {
            EventBus<OnSeletedEvent>.Raise(new OnSeletedEvent {
                selectedSelectableHashSet = selectedSelectableHashSet
            });
        } else {
            EventBus<OnDeselectedEvent>.Raise(new OnDeselectedEvent {
                selectedSelectableHashSet = selectedSelectableHashSet
            });
        }
    }

    private void DeselectAll() {
        foreach (ISelectable selectable in selectedSelectableHashSet) {
            selectable.Deselect();
        }

        selectedSelectableHashSet.Clear();
    }

    private void HandleSingleSelection() {
        if (UtilsClass.TryGetComponentFromRaycast(
            Camera.main,
            InputManager.Instance.GetPointActionPosition(),
            out ISelectable selectable,
            float.MaxValue,
            selectableLayerMask
        )) {
            if (!selectedSelectableHashSet.Contains(selectable)) {
                SelectSelectable(selectable);
            }
        }
    }

    private void ApplyDragSelection() {
        foreach (BaseUnit unit in selectionBoxTargetUnitHashSet) {
            SelectSelectable(unit);
        }
    }

    private void SelectSelectable(ISelectable selectable) {
        selectedSelectableHashSet.Add(selectable);

        selectable.Select();
    }

    public void UpdateDragSelectUnits(Bounds bounds) {
        selectionBoxTargetUnitHashSet.Clear();

        foreach (BaseUnit unit in CommandManager.Instance.GetUnitHashSet()) {
            Vector3 unitPosition = Camera.main.WorldToScreenPoint(unit.transform.position);

            if (unitPosition.z > 0 && bounds.Contains((Vector2)unitPosition)) {
                selectionBoxTargetUnitHashSet.Add(unit);
            }
        }
    }
}
