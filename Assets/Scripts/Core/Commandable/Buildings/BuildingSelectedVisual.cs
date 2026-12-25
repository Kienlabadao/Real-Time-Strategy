using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(DecalProjector))]
public class BuildingSelectedVisualSelectedVisual : MonoBehaviour {
    [SerializeField, Tooltip("The Building this component is attached to.")]
    private BaseBuilding building;

    private DecalProjector decalProjector;

    private void Awake() {
        decalProjector = GetComponent<DecalProjector>();

        building.OnSelected += Unit_OnSelected;
        building.OnDeselected += Unit_OnDeselected;
    }

    private void Start() {
        Hide();
    }

    private void OnDestroy() {
        building.OnSelected -= Unit_OnSelected;
        building.OnDeselected -= Unit_OnDeselected;
    }

    private void Unit_OnDeselected(object sender, System.EventArgs e) {
        Hide();
    }

    private void Unit_OnSelected(object sender, System.EventArgs e) {
        Show();
    }

    private void Show() {
        gameObject.SetActive(true);
    }

    private void Hide() {
        gameObject.SetActive(false);
    }
}
