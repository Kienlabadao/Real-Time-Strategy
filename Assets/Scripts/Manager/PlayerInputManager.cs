using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerInputManager : MonoBehaviour {
    private void Update() {
        if (Mouse.current.leftButton.wasPressedThisFrame &&
            !EventSystem.current.IsPointerOverGameObject()
        ) {
            if (SelectionManager.Instance.TryHandleInput()) {
                return;
            }
        }

        if (Mouse.current.rightButton.wasPressedThisFrame &&
            !EventSystem.current.IsPointerOverGameObject()
        ) {
            if (UnitManager.Instance.TryHandleInput()) {
                return;
            }
        }
    }
}
