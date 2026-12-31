using UnityEngine;

public class SafeZone16x9 : MonoBehaviour
{
    [SerializeField] private Vector2 referenceSize = new Vector2(1920f, 1080f);

    private RectTransform rect;
    private Vector2 lastParentSize;

    private void Awake()
    {
        rect = (RectTransform)transform;
        Apply();
    }

    private void OnEnable()
    {
        if (rect == null)
        {
            rect = (RectTransform)transform;
        }
        Apply();
    }

    private void Update()
    {
        var parent = rect != null ? rect.parent as RectTransform : null;
        if (parent == null)
        {
            return;
        }
        var parentSize = parent.rect.size;
        if (parentSize == lastParentSize)
        {
            return;
        }
        Apply();
    }

    private void Apply()
    {
        if (rect == null)
        {
            rect = (RectTransform)transform;
        }
        var parent = rect.parent as RectTransform;
        if (parent == null || referenceSize.x <= 0f || referenceSize.y <= 0f)
        {
            return;
        }
        var parentSize = parent.rect.size;
        if (parentSize.x <= 0f || parentSize.y <= 0f)
        {
            return;
        }
        lastParentSize = parentSize;
        var scale = Mathf.Min(parentSize.x / referenceSize.x, parentSize.y / referenceSize.y);
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = referenceSize;
        rect.localScale = new Vector3(scale, scale, 1f);
    }
}
