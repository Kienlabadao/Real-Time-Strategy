using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class CommandManager : MonoBehaviour {
    // Initial allocation capacity to reduce runtime resizing and memory allocations.
    private const int INITIAL_CAPACITY = 20;

    public static CommandManager Instance { get; private set; }

    [Header("Unit Settings")]
    [SerializeField, Tooltip("The maximum number of units that can exist in the game simultaneously.")]
    private int maxUnitCount = 100;


    [Header("Selection Settings")]
    [SerializeField, Tooltip("The layers containing floor objects that can be detected by selection raycasts.")]
    private LayerMask floorLayerMask;

    private HashSet<BaseUnit> unitHashSet;
    private readonly HashSet<BaseUnit> selectedUnitHashSet = new(INITIAL_CAPACITY);

    private void Awake() {
        if (Instance && Instance != this) {
            Debug.LogError($"There is more than one UnitManager instance! {transform} - {Instance}");
            Destroy(gameObject);
            return;
        }
        Instance = this;

        unitHashSet = new HashSet<BaseUnit>(maxUnitCount);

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
            if (selectable is BaseUnit unit) {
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
            foreach (BaseUnit unit in selectedUnitHashSet) {
                foreach (BaseCommandSO baseCommandSO in
                    unit.GetAvailableCommandListSO().baseCommandSOArray
                ) {
                    if (unit.CanHandle(baseCommandSO, hit)) {
                        unit.Handle(baseCommandSO, hit);
                    }
                }
            }

            //int unitsOnLayer = 0;
            //int maxUnitsOnLayer = 1;
            //float circleRadius = 0;
            //float radialOffset = 0;

            //foreach (BaseUnit unit in selectedUnitHashSet) {
            //    float unitRadius = unit.GetAgentRadius();

            //    // Also offset based on where this unit is on the circle
            //    Vector3 targetPosition = new(
            //        hit.point.x + (circleRadius * Mathf.Cos(radialOffset * unitsOnLayer)),
            //        hit.point.y,
            //        hit.point.z + (circleRadius * Mathf.Sin(radialOffset * unitsOnLayer))
            //    );

            //    unit.MoveTo(targetPosition);
            //    unitsOnLayer++;

            //    if (unitsOnLayer >= maxUnitsOnLayer) {
            //        unitsOnLayer = 0;

            //        circleRadius += unitRadius * 3.5f;

            //        // Get the circumference of circle divided by diameter of unit
            //        maxUnitsOnLayer = Mathf.FloorToInt(
            //            2f * Mathf.PI * circleRadius /
            //            (unitRadius * 2f)
            //        );

            //        // A circle is 360 degree or 2 PI radian
            //        radialOffset = (2 * Mathf.PI) / maxUnitsOnLayer;
            //    }
            //}
        }
    }

    public HashSet<BaseUnit> GetUnitHashSet() {
        return unitHashSet;
    }
}
