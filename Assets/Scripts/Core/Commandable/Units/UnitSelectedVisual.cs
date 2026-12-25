using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(DecalProjector))]
public class UnitSelectedVisual : MonoBehaviour {
    [SerializeField, Tooltip("The Unit this component is attached to.")]
    private BaseUnit unit;

    private DecalProjector decalProjector;

    private void Awake() {
        decalProjector = GetComponent<DecalProjector>();

        unit.OnSelected += Unit_OnSelected;
        unit.OnDeselected += Unit_OnDeselected;
    }

    private void Start() {
        Hide();
    }

    private void OnDestroy() {
        unit.OnSelected -= Unit_OnSelected;
        unit.OnDeselected -= Unit_OnDeselected;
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
