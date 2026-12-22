using UnityEngine;

public static class UtilsClass {
    public static bool TryGetRaycastHit(
        Camera camera,
        Vector2 screenPosition,
        out RaycastHit hit,
        float distance = float.MaxValue,
        int layerMask = Physics.DefaultRaycastLayers
    ) {
        Ray ray = camera.ScreenPointToRay(screenPosition);

        return Physics.Raycast(
            ray,
            out hit,
            distance,
            layerMask
        );
    }

    public static bool TryGetComponentFromRaycast<T>(
        Camera camera,
        Vector2 screenPosition,
        out T component,
        float distance = float.MaxValue,
        int layerMask = Physics.DefaultRaycastLayers
    ) where T : class {
        component = null;

        if (TryGetRaycastHit(
            camera,
            screenPosition,
            out RaycastHit hit,
            distance,
            layerMask
        )) {
            return hit.collider.TryGetComponent(out component);
        }

        return false;
    }
}
