using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ScrollArrowControl : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private float step = 227f;
    [SerializeField] private float duration = 0.22f;

    private Coroutine routine;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (scrollRect == null || scrollRect.content == null)
        {
            return;
        }
        var viewport = scrollRect.viewport != null ? scrollRect.viewport : (RectTransform)scrollRect.transform;
        var range = Mathf.Max(0f, scrollRect.content.rect.height - viewport.rect.height);
        if (range <= 0f)
        {
            return;
        }
        var currentDist = (1f - scrollRect.verticalNormalizedPosition) * range;
        var targetDist = currentDist + step;
        if (targetDist > range + 0.5f)
        {
            targetDist = 0f;
        }
        targetDist = Mathf.Clamp(targetDist, 0f, range);
        if (routine != null)
        {
            StopCoroutine(routine);
        }
        routine = StartCoroutine(ScrollTo(1f - targetDist / range));
    }

    private IEnumerator ScrollTo(float targetNormalized)
    {
        var start = scrollRect.verticalNormalizedPosition;
        var t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / Mathf.Max(0.01f, duration);
            scrollRect.verticalNormalizedPosition = Mathf.Lerp(start, targetNormalized, Ease.OutCubic(t));
            yield return null;
        }
        scrollRect.verticalNormalizedPosition = targetNormalized;
        routine = null;
    }
}
