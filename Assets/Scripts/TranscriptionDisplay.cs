using UnityEngine;
using TMPro;

public class TranscriptionDisplay : MonoBehaviour
{
    public static TranscriptionDisplay instance;

    [Header("Prefab Settings")]
    public GameObject textBubblePrefab;

    [Header("Layout Settings")]
    public float boxWidth = 900f;
    public float yOffset = -200f;
    public float canvasDistance = 1.2f;
    public float fadeDuration = 2.0f;

    private GameObject activeBubble;
    private RectTransform bubbleRect;
    private Transform canvasTransform;
    private Canvas targetCanvas;

    private TextMeshProUGUI identityText;
    private TextMeshProUGUI transcriptionText;
    private RectTransform arrowIcon;

    private float arrowTimer = 0f;
    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);

        FindCanvas();
    }

    private void FindCanvas()
    {
        targetCanvas = FindFirstObjectByType<Canvas>();
        if (targetCanvas != null)
        {
            canvasTransform = targetCanvas.transform;
            ApplyCanvasDistance();
        }
    }

    private void ApplyCanvasDistance()
    {
        if (targetCanvas == null) return;

        if (targetCanvas.renderMode == RenderMode.WorldSpace)
        {
            if (Camera.main != null && targetCanvas.transform.parent != Camera.main.transform)
            {
                targetCanvas.transform.SetParent(Camera.main.transform);
            }

            targetCanvas.transform.localPosition = new Vector3(0, yOffset * 0.001f, canvasDistance);
            targetCanvas.transform.localScale = new Vector3(0.001f, 0.001f, 0.001f);
            targetCanvas.transform.localRotation = Quaternion.identity;
        }
    }

    private void OnValidate()
    {
        ApplyCanvasDistance();
        if (activeBubble != null) ApplyLayout();
    }

    private bool InitializePrefab()
    {
        if (activeBubble != null) return true;
        if (canvasTransform == null) FindCanvas();
        if (textBubblePrefab == null || canvasTransform == null) return false;

        activeBubble = Instantiate(textBubblePrefab, canvasTransform);
        bubbleRect = activeBubble.GetComponent<RectTransform>();

        bubbleRect.localScale = Vector3.one;
        bubbleRect.localPosition = Vector3.zero;
        bubbleRect.localRotation = Quaternion.identity;

        identityText = activeBubble.transform.Find("TextGroup/IdentityName")?.GetComponent<TextMeshProUGUI>();
        transcriptionText = activeBubble.transform.Find("TextGroup/Transcription")?.GetComponent<TextMeshProUGUI>();
        arrowIcon = activeBubble.transform.Find("ArrowIcon")?.GetComponent<RectTransform>();

        bubbleRect.anchorMin = new Vector2(0.5f, 0.5f);
        bubbleRect.anchorMax = new Vector2(0.5f, 0.5f);
        bubbleRect.pivot = new Vector2(0.5f, 0.5f);

        return true;
    }

    public void UpdateIdentity(string label)
    {
        if (!InitializePrefab()) return;
        activeBubble.SetActive(true);
        if (identityText != null) identityText.text = label;
        ApplyLayout();
    }

    public void UpdateTranscription(string text)
    {
        if (!InitializePrefab()) return;
        activeBubble.SetActive(true);
        if (transcriptionText != null) transcriptionText.text = text;
        ApplyLayout();
    }

    public void UpdateArrowLocation(float x, float y, float activity)
    {
        if (!InitializePrefab()) return;

        if (arrowIcon != null)
        {
            arrowIcon.gameObject.SetActive(true);

            arrowTimer = fadeDuration;

            float smoothAngle = Mathf.Atan2(y, x) * Mathf.Rad2Deg;
            float stepSize = 30f;
            float snappedAngle = Mathf.Round(smoothAngle / stepSize) * stepSize;

            arrowIcon.localRotation = Quaternion.Euler(0, 0, snappedAngle - 90f);
        }
    }

    private void Update()
    {
        if (arrowIcon != null && arrowIcon.gameObject.activeSelf)
        {
            arrowTimer -= Time.deltaTime;

            if (arrowTimer <= 0)
            {
                arrowIcon.gameObject.SetActive(false);
            }
        }

        ApplyCanvasDistance();
    }

    private void ApplyLayout()
    {
        if (bubbleRect == null) return;

        bubbleRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, boxWidth);

        Canvas.ForceUpdateCanvases();
        if (bubbleRect.gameObject.activeInHierarchy)
        {
            UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(bubbleRect);
        }

        bubbleRect.anchoredPosition = Vector2.zero;
    }

    public void HideText()
    {
        if (activeBubble != null) activeBubble.SetActive(false);
    }
}