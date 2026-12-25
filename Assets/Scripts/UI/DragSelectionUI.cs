using UnityEngine;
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
    private bool isDragSelectActive = false;

    private void Awake() {
        rectTransform = GetComponent<RectTransform>();

        selectionBoxRectTransform = selectionBoxImage.rectTransform;

        EventBus<OnSelectionStarted>.OnEvent += OnSelectionStarted;
        EventBus<OnSelectionEnded>.OnEvent += OnSelectionEnded;
    }

    private void Start() {
        Hide();
    }

    private void Update() {
        if (isDragSelectActive) {
            HandleDragSelect();
        }
    }

    private void OnDestroy() {
        EventBus<OnSelectionStarted>.OnEvent -= OnSelectionStarted;
        EventBus<OnSelectionEnded>.OnEvent -= OnSelectionEnded;
    }

    private void OnSelectionStarted(OnSelectionStarted e) {
        startingMousePosition = InputManager.Instance.GetPointActionPosition();
        isDragSelectActive = true;

        selectionBoxRectTransform.sizeDelta = Vector2.zero;

        Show();
    }

    private void OnSelectionEnded(OnSelectionEnded e) {
        isDragSelectActive = false;

        Hide();
    }

    private void HandleDragSelect() {
        Bounds bounds = ResizeSelectionBox();

        SelectionManager.Instance.UpdateDragSelectUnits(bounds);
    }

    private Bounds ResizeSelectionBox() {
        Vector2 mousePosition = InputManager.Instance.GetPointActionPosition();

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

        // Calculate actual bounds (not based on canvas scale factor)
        return new Bounds(
            (startingMousePosition + mousePosition) / 2f,
            new Vector3(
                Mathf.Abs(mousePosition.x - startingMousePosition.x),
                Mathf.Abs(mousePosition.y - startingMousePosition.y)
        ));
    }

    private void Show() {
        selectionBoxImage.gameObject.SetActive(true);
    }

    private void Hide() {
        selectionBoxImage.gameObject.SetActive(false);
    }
}
