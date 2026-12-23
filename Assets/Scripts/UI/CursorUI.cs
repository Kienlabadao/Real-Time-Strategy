using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[AutoStaticsCleanup]
public partial class CursorUI : MonoBehaviour {
    public static CursorUI Instance { get; private set; }

    [Header("Settings")]
    [Tooltip("The parent Canvas rendering the cursor, used to adjust pointer coordinates for Canvas scaling.")]
    [SerializeField] private Canvas canvas;

    [Tooltip("The UI Image component used to render the custom software cursor.")]
    [SerializeField] private Image cursorImage;

    [Tooltip("Size multiplier applied to the cursor sprite's native pixel dimensions.")]
    [SerializeField] private float cursorScale = 2f;


    [Header("Cursor Sprites")]
    [Tooltip("The default cursor sprite applied on startup and when resetting the cursor.")]
    [SerializeField] private Sprite defaultSprite;

    private RectTransform cursorRectTransform;
    private Vector3 screenPosition;

    private void OnValidate() {
        if (cursorImage) {
            cursorImage.rectTransform.localScale = Vector3.one * cursorScale;
        }
    }

    private void OnApplicationFocus(bool hasFocus) {
        if (hasFocus) {
            Cursor.visible = false;
        }
    }

    private void Awake() {
        if (Instance && Instance != this) {
            Debug.LogError($"There is more than one CursorManager instance! {transform} - {Instance}");
            Destroy(gameObject);
            return;
        }
        Instance = this;

        cursorRectTransform = cursorImage.rectTransform;
    }

    private void Start() {
        Cursor.visible = false;
        Cursor.lockState = Application.isEditor ?
            CursorLockMode.None :
            CursorLockMode.Confined;

        // Set the default cursor sprite and pivot right at startup
        ResetCursorIcon();

        if (Mouse.current != null) {
            UpdateCursorPosition(Mouse.current.position.ReadValue());
        }
    }

    private void LateUpdate() {
        if (Mouse.current == null) {
            return;
        }

        Vector2 rawPos = Mouse.current.position.ReadValue();

        // Only toggle OS/custom cursor visibility when running in the Editor
        if (Application.isEditor && !HandleEditorCursorVisibility(rawPos)) {
            return;
        }

        UpdateCursorPosition(rawPos);
    }

    private bool HandleEditorCursorVisibility(Vector2 rawPos) {
        bool isInsideScreen = rawPos.x >= 0f &&
            rawPos.x <= Screen.width &&
            rawPos.y >= 0f &&
            rawPos.y <= Screen.height;

        if (Cursor.visible == isInsideScreen) {
            Cursor.visible = !isInsideScreen;
            cursorImage.enabled = isInsideScreen;
        }

        return isInsideScreen;
    }

    private void UpdateCursorPosition(Vector2 rawPos) {
        rawPos.x = Mathf.Clamp(rawPos.x, 0f, Screen.width);
        rawPos.y = Mathf.Clamp(rawPos.y, 0f, Screen.height);

        screenPosition = rawPos;

        // Divide by scaleFactor so UI coordinates match screen pixels at any resolution
        cursorRectTransform.anchoredPosition = screenPosition / canvas.scaleFactor;
    }

    private void SetCursorIcon(Sprite newSprite) {
        if (cursorImage == null || newSprite == null) {
            return;
        }

        cursorImage.sprite = newSprite;
        cursorImage.SetNativeSize(); // Matches RectTransform size to sprite pixels

        // Automatically sync the RectTransform pivot to the Sprite's custom pivot
        Vector2 spritePivot = new(
            newSprite.pivot.x / newSprite.rect.width,
            newSprite.pivot.y / newSprite.rect.height
        );

        cursorRectTransform.pivot = spritePivot;
        cursorRectTransform.localScale = Vector3.one * cursorScale;
    }

    private void ResetCursorIcon() {
        SetCursorIcon(defaultSprite);
    }

    public Vector2 GetScreenPosition() {
        return screenPosition;
    }
}
