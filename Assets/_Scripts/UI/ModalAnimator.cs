using System.Collections;
using UnityEngine;

public class ModalAnimator : MonoBehaviour
{
    [SerializeField] private float showDuration = 0.2f;
    [SerializeField] private float hideDuration = 0.15f;

    private CanvasGroup group;
    private Coroutine routine;
    private bool open;

    public bool IsOpen
    {
        get { return open; }
    }

    private void Awake()
    {
        EnsureGroup();
        open = gameObject.activeSelf;
    }

    private void EnsureGroup()
    {
        if (group != null)
        {
            return;
        }
        group = GetComponent<CanvasGroup>();
        if (group == null)
        {
            group = gameObject.AddComponent<CanvasGroup>();
        }
    }

    public void Show()
    {
        gameObject.SetActive(true);
        EnsureGroup();
        open = true;
        if (routine != null)
        {
            StopCoroutine(routine);
        }
        routine = StartCoroutine(FadeIn());
    }

    public void Hide()
    {
        if (!gameObject.activeSelf)
        {
            open = false;
            return;
        }
        EnsureGroup();
        open = false;
        if (routine != null)
        {
            StopCoroutine(routine);
        }
        routine = StartCoroutine(FadeOut());
    }

    private IEnumerator FadeIn()
    {
        group.alpha = 0f;
        group.interactable = true;
        group.blocksRaycasts = true;
        var t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / Mathf.Max(0.01f, showDuration);
            group.alpha = Ease.OutCubic(t);
            yield return null;
        }
        group.alpha = 1f;
        routine = null;
    }

    private IEnumerator FadeOut()
    {
        var start = group.alpha;
        var t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / Mathf.Max(0.01f, hideDuration);
            group.alpha = Mathf.Lerp(start, 0f, Ease.OutCubic(t));
            yield return null;
        }
        group.alpha = 0f;
        routine = null;
        gameObject.SetActive(false);
    }
}
