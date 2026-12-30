using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlaySceneAnimator : MonoBehaviour
{
    private struct BobItem
    {
        public RectTransform target;
        public Vector2 basePos;
        public Quaternion baseRot;
        public float phase;
        public float amp;
        public float angle;
        public float speed;
    }

    private readonly List<BobItem> bobItems = new List<BobItem>();
    private RectTransform panelArrow;
    private Vector2 arrowBase;

    private GameObject winModal;
    private GameObject lossModal;
    private Image lightImage;
    private Color lightBaseColor;
    private RectTransform winDish;
    private RectTransform lossDish;
    private Vector3 winDishBase;
    private Vector3 lossDishBase;
    private float winShownAt = -1f;
    private float lossShownAt = -1f;

    private void Start()
    {
        var playUi = transform.Find("PlayUI");
        if (playUi != null)
        {
            var names = new[] { "Water2", "Noodles", "BeefInPot", "HerbsInPot", "ChoppedHerbs", "ChiliInPot", "PepperInPot", "SaltInPot" };
            for (var i = 0; i < names.Length; i++)
            {
                var rt = playUi.Find(names[i]) as RectTransform;
                if (rt == null)
                {
                    continue;
                }
                var item = new BobItem
                {
                    target = rt,
                    basePos = rt.anchoredPosition,
                    baseRot = rt.localRotation,
                    phase = i * 0.8f,
                    amp = 2f + (i % 3) * 1.5f,
                    angle = 1.5f + (i % 2),
                    speed = 1.4f + (i % 3) * 0.2f
                };
                bobItems.Add(item);

                var pairName = names[i] == "Water2" ? "Water" : names[i] == "BeefInPot" ? "BeefCookedInPot" : null;
                if (pairName != null)
                {
                    var pair = playUi.Find(pairName) as RectTransform;
                    if (pair != null)
                    {
                        item.target = pair;
                        item.basePos = pair.anchoredPosition;
                        item.baseRot = pair.localRotation;
                        bobItems.Add(item);
                    }
                }
            }
            panelArrow = playUi.Find("PanelArrow") as RectTransform;
            if (panelArrow != null)
            {
                arrowBase = panelArrow.anchoredPosition;
            }
        }

        var wm = transform.Find("WinModal");
        if (wm != null)
        {
            winModal = wm.gameObject;
            var light = wm.Find("Light");
            if (light != null)
            {
                lightImage = light.GetComponent<Image>();
            }
            if (lightImage != null)
            {
                lightBaseColor = lightImage.color;
            }
            winDish = wm.Find("Dish") as RectTransform;
            if (winDish != null)
            {
                winDishBase = winDish.localScale;
            }
        }

        var lm = transform.Find("LossModal");
        if (lm != null)
        {
            lossModal = lm.gameObject;
            lossDish = lm.Find("Dish") as RectTransform;
            if (lossDish != null)
            {
                lossDishBase = lossDish.localScale;
            }
        }
    }

    private void Update()
    {
        var time = Time.unscaledTime;
        for (var i = 0; i < bobItems.Count; i++)
        {
            var it = bobItems[i];
            if (it.target == null)
            {
                continue;
            }
            var p = it.basePos;
            p.y += Mathf.Sin(time * it.speed + it.phase) * it.amp;
            it.target.anchoredPosition = p;
            it.target.localRotation = it.baseRot * Quaternion.Euler(0f, 0f, Mathf.Sin(time * it.speed * 0.9f + it.phase) * it.angle);
        }

        if (panelArrow != null)
        {
            var p = arrowBase;
            p.y += Mathf.Sin(time * 3f) * 5f;
            panelArrow.anchoredPosition = p;
        }

        AnimateWin(time);
        AnimateLoss(time);
    }

    private void AnimateWin(float time)
    {
        if (winModal == null)
        {
            return;
        }
        if (winModal.activeSelf)
        {
            if (winShownAt < 0f)
            {
                winShownAt = time;
            }
            if (lightImage != null)
            {
                lightImage.transform.Rotate(0f, 0f, -22f * Time.unscaledDeltaTime);
                var c = lightBaseColor;
                c.a = Mathf.Clamp01(lightBaseColor.a + Mathf.Sin(time * 2.4f) * 0.08f);
                lightImage.color = c;
            }
            if (winDish != null)
            {
                var e = Mathf.Clamp01((time - winShownAt) / 0.35f);
                winDish.localScale = winDishBase * Mathf.LerpUnclamped(0.7f, 1f, Ease.OutBack(e));
            }
        }
        else if (winShownAt >= 0f)
        {
            winShownAt = -1f;
            if (lightImage != null)
            {
                lightImage.transform.localRotation = Quaternion.identity;
                lightImage.color = lightBaseColor;
            }
            if (winDish != null)
            {
                winDish.localScale = winDishBase;
            }
        }
    }

    private void AnimateLoss(float time)
    {
        if (lossModal == null)
        {
            return;
        }
        if (lossModal.activeSelf)
        {
            if (lossShownAt < 0f)
            {
                lossShownAt = time;
            }
            if (lossDish != null)
            {
                var e = Mathf.Clamp01((time - lossShownAt) / 0.35f);
                lossDish.localScale = lossDishBase * Mathf.LerpUnclamped(0.7f, 1f, Ease.OutBack(e));
            }
        }
        else if (lossShownAt >= 0f)
        {
            lossShownAt = -1f;
            if (lossDish != null)
            {
                lossDish.localScale = lossDishBase;
            }
        }
    }
}
