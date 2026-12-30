using System.Collections;
using UnityEngine;

public class StartScreenAnimator : MonoBehaviour
{
    [SerializeField] private float introDuration = 0.35f;

    private RectTransform popup;
    private RectTransform header;
    private RectTransform title;
    private RectTransform chef;
    private RectTransform foodCard;
    private RectTransform foodImage;
    private RectTransform stars;
    private RectTransform dishName;

    private Vector2 headerBase;
    private Vector2 titleBase;
    private Vector2 chefBase;
    private Vector3 popupBase;
    private Vector3 foodCardBase;
    private Vector3 foodImageBase;
    private Vector3 starsBase;
    private Vector3 dishNameBase;
    private float startTime;

    private void Start()
    {
        popup = Find("LevelPopup");
        header = Find("LevelHeader");
        title = Find("LevelTitle");
        chef = Find("ChefCharacter");
        foodCard = Find("FoodCard");
        foodImage = Find("FoodImage");
        stars = Find("Stars");
        dishName = Find("DishName");

        if (popup != null) popupBase = popup.localScale;
        if (header != null) headerBase = header.anchoredPosition;
        if (title != null) titleBase = title.anchoredPosition;
        if (chef != null) chefBase = chef.anchoredPosition;
        if (foodCard != null) foodCardBase = foodCard.localScale;
        if (foodImage != null) foodImageBase = foodImage.localScale;
        if (stars != null) starsBase = stars.localScale;
        if (dishName != null) dishNameBase = dishName.localScale;

        startTime = Time.unscaledTime;

        var group = GetComponent<CanvasGroup>();
        if (group == null)
        {
            group = gameObject.AddComponent<CanvasGroup>();
        }
        StartCoroutine(FadeIn(group));

        if (popup != null) StartCoroutine(PopScale(popup, popupBase * 0.9f, popupBase, 0.02f, introDuration));
        if (header != null) StartCoroutine(Slide(header, headerBase + new Vector2(0f, 70f), headerBase, 0.08f, introDuration));
        if (title != null) StartCoroutine(Slide(title, titleBase + new Vector2(0f, 50f), titleBase, 0.12f, introDuration));
        if (chef != null) StartCoroutine(Slide(chef, chefBase + new Vector2(-120f, 0f), chefBase, 0.15f, introDuration));
        if (foodCard != null) StartCoroutine(PopScale(foodCard, foodCardBase * 0.88f, foodCardBase, 0.18f, introDuration));
        if (foodImage != null) StartCoroutine(PopScale(foodImage, foodImageBase * 0.65f, foodImageBase, 0.22f, introDuration));
        if (stars != null) StartCoroutine(PopScale(stars, starsBase * 0.6f, starsBase, 0.28f, introDuration));
        if (dishName != null) StartCoroutine(PopScale(dishName, dishNameBase * 0.8f, dishNameBase, 0.32f, introDuration));
    }

    private void Update()
    {
        var elapsed = Time.unscaledTime - startTime;
        if (elapsed < 0.7f)
        {
            return;
        }
        if (chef != null)
        {
            var p = chefBase;
            p.y += Mathf.Sin(elapsed * 1.6f) * 5f;
            chef.anchoredPosition = p;
        }
        if (stars != null)
        {
            stars.localScale = starsBase * (1f + Mathf.Sin(elapsed * 2.2f) * 0.05f);
        }
    }

    private RectTransform Find(string name)
    {
        return transform.Find(name) as RectTransform;
    }

    private IEnumerator FadeIn(CanvasGroup group)
    {
        group.alpha = 0f;
        var t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / 0.3f;
            group.alpha = Ease.OutCubic(t);
            yield return null;
        }
        group.alpha = 1f;
    }

    private IEnumerator PopScale(RectTransform rt, Vector3 from, Vector3 to, float delay, float duration)
    {
        rt.localScale = from;
        if (delay > 0f)
        {
            yield return Wait(delay);
        }
        var t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / Mathf.Max(0.01f, duration);
            rt.localScale = Vector3.LerpUnclamped(from, to, Ease.OutBack(t));
            yield return null;
        }
        rt.localScale = to;
    }

    private IEnumerator Slide(RectTransform rt, Vector2 from, Vector2 to, float delay, float duration)
    {
        rt.anchoredPosition = from;
        if (delay > 0f)
        {
            yield return Wait(delay);
        }
        var t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / Mathf.Max(0.01f, duration);
            rt.anchoredPosition = Vector2.LerpUnclamped(from, to, Ease.OutCubic(t));
            yield return null;
        }
        rt.anchoredPosition = to;
    }

    private static IEnumerator Wait(float delay)
    {
        var t = 0f;
        while (t < delay)
        {
            t += Time.unscaledDeltaTime;
            yield return null;
        }
    }
}
