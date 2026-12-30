using System.Collections;
using UnityEngine;

public class HudIntroAnimator : MonoBehaviour
{
    [SerializeField] private float duration = 0.45f;
    [SerializeField] private float startScale = 1.03f;

    private void Start()
    {
        var group = GetComponent<CanvasGroup>();
        if (group == null)
        {
            group = gameObject.AddComponent<CanvasGroup>();
        }
        StartCoroutine(Play(group));
    }

    private IEnumerator Play(CanvasGroup group)
    {
        var baseScale = transform.localScale;
        group.alpha = 0f;
        var t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / Mathf.Max(0.01f, duration);
            var e = Ease.OutCubic(t);
            group.alpha = e;
            transform.localScale = baseScale * Mathf.Lerp(startScale, 1f, e);
            yield return null;
        }
        group.alpha = 1f;
        transform.localScale = baseScale;
    }
}
