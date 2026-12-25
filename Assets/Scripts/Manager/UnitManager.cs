using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class UnitManager : MonoBehaviour {
    // Initial allocation capacity to reduce runtime resizing and memory allocations.
    private const int INITIAL_CAPACITY = 20;

    public static UnitManager Instance { get; private set; }

    [Header("Unit Settings")]
    [SerializeField, Tooltip("The maximum number of units that can exist in the game simultaneously.")]
    private int maxUnitCount = 100;


    [Header("Selection Settings")]
    [SerializeField, Tooltip("The layers containing floor objects that can be detected by selection raycasts.")]
    private LayerMask floorLayerMask;

    private HashSet<Unit> unitHashSet;
    private readonly HashSet<Unit> selectedUnitHashSet = new(INITIAL_CAPACITY);

    private void Awake() {
        if (Instance && Instance != this) {
            Debug.LogError($"There is more than one UnitManager instance! {transform} - {Instance}");
            Destroy(gameObject);
            return;
        }
        Instance = this;

        unitHashSet = new HashSet<Unit>(maxUnitCount);

        EventBus<OnSeletedEvent>.OnEvent += OnSeletedChangedEvent;
        EventBus<OnDeselectedEvent>.OnEvent += OnDeselectedEvent;
        EventBus<OnAnyUnitSpawned>.OnEvent += OnAnyUnitSpawned;
        EventBus<OnAnyUnitDead>.OnEvent += OnAnyUnitDead;
    }

    private void Start() {
        InputManager.Instance.OnCommandAction += InputManager_OnCommandAction;
    }

    private void OnDestroy() {
        EventBus<OnSeletedEvent>.OnEvent -= OnSeletedChangedEvent;
        EventBus<OnDeselectedEvent>.OnEvent -= OnDeselectedEvent;
        EventBus<OnAnyUnitSpawned>.OnEvent -= OnAnyUnitSpawned;
        EventBus<OnAnyUnitDead>.OnEvent -= OnAnyUnitDead;
        InputManager.Instance.OnCommandAction -= InputManager_OnCommandAction;
    }

    private void OnAnyUnitDead(OnAnyUnitDead e) {
        unitHashSet.Remove(e.unit);
    }

    private void OnAnyUnitSpawned(OnAnyUnitSpawned e) {
        unitHashSet.Add(e.unit);
    }

    private void OnSeletedChangedEvent(OnSeletedEvent e) {
        UpdateSelectedUnitList(e.selectedSelectableHashSet);
    }

    private void OnDeselectedEvent(OnDeselectedEvent e) {
        UpdateSelectedUnitList(e.selectedSelectableHashSet);
    }

    private void InputManager_OnCommandAction(object sender, System.EventArgs e) {
        HandleCommandUnit();
    }

    private void UpdateSelectedUnitList(HashSet<ISelectable> selectedSelectableHashSet) {
        selectedUnitHashSet.Clear();

        foreach (ISelectable selectable in selectedSelectableHashSet) {
            if (selectable is Unit unit) {
                selectedUnitHashSet.Add(unit);
            }
        }
    }

    private void HandleCommandUnit() {
        if (UtilsClass.TryGetRaycastHit(
            Camera.main,
            InputManager.Instance.GetPointActionPosition(),
            out RaycastHit hit,
            float.MaxValue,
            floorLayerMask
        )) {
            foreach (Unit unit in selectedUnitHashSet) {
                unit.MoveTo(hit.point);
            }
        }
    }

    public HashSet<Unit> GetUnitHashSet() {
        return unitHashSet;
    }
}
