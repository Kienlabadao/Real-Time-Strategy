using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class DragSelectionUI : MonoBehaviour {
    [Tooltip("The parent Canvas rendering the UI, used to adjust coordinates for Canvas scaling.")]
    [SerializeField] private Canvas canvas;

    [Tooltip("The UI Image component used to render the selection box.")]
    [SerializeField] private Image selectionBoxImage;

    private RectTransform rectTransform;
    private RectTransform selectionBoxRectTransform;
    private Vector2 startingMousePosition;

    private void Awake() {
        rectTransform = GetComponent<RectTransform>();

        selectionBoxRectTransform = selectionBoxImage.rectTransform;
    }

    private void Start() {
        Hide();
    }

    private void Update() {
        HandleDragSelect();
    }

    private void HandleDragSelect() {
        if (Mouse.current.leftButton.wasPressedThisFrame) {
            startingMousePosition = CursorUI.Instance.GetScreenPosition();

            selectionBoxRectTransform.sizeDelta = Vector2.zero;

            Show();
        } else if (Mouse.current.leftButton.isPressed &&
            !Mouse.current.leftButton.wasPressedThisFrame
        ) {
            Bounds bounds = ResizeSelectionBox();

            SelectionManager.Instance.UpdateDragSelectUnits(bounds);
        } else if (Mouse.current.leftButton.wasReleasedThisFrame) {
            SelectionManager.Instance.ApplyDragSelection();

            Hide();
        }
    }

    private Bounds ResizeSelectionBox() {
        Vector2 mousePosition = CursorUI.Instance.GetScreenPosition();

        // Convert raw screen pixels into parent-local space (accounts for Canvas scaling; null camera = Overlay mode)
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rectTransform,
            startingMousePosition,
            null,
            out Vector2 startLocal
        );

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rectTransform,
            mousePosition,
            null,
            out Vector2 currentLocal
        );

        float width = currentLocal.x - startLocal.x;
        float height = currentLocal.y - startLocal.y;

        // Pivot is centered (0.5, 0.5), so place the box's center halfway between start and current positions
        selectionBoxRectTransform.anchoredPosition =
            startLocal + new Vector2(width / 2f, height / 2f);
        selectionBoxRectTransform.sizeDelta =
            new Vector2(Mathf.Abs(width), Mathf.Abs(height));

        return new Bounds(
            selectionBoxRectTransform.anchoredPosition,
            selectionBoxRectTransform.sizeDelta
        );
    }

    private void Show() {
        selectionBoxImage.gameObject.SetActive(true);
    }

    private void Hide() {
        selectionBoxImage.gameObject.SetActive(false);
    }
}
