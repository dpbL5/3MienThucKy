using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayGameController : MonoBehaviour
{
    [Header("Round")]
    [SerializeField] private float roundDuration = 45f;
    [SerializeField] private float timingWindow = 0.075f;
    [SerializeField] private int allowedMistakes = 2;
    [SerializeField] private float winDelay = 0.6f;
    [SerializeField] private float scrollClickGuard = 0.18f;

    private class StepInfo
    {
        public string source;
        public float target;
        public Image icon;
        public GameObject potObject;
        public Vector3 potBaseScale;
        public bool done;
        public bool missed;
    }

    private StepInfo[] steps;
    private Transform playUi;
    private Image timeBarFill;
    private RectTransform timeBarTrack;
    private Vector2 timeBarTrackBase;
    private Vector2 timeBarFillBase;
    private Image timelineFill;
    private RectTransform timelineCursor;
    private ScrollRect ingredientScroll;
    private GameObject winModal;
    private GameObject lossModal;

    private float barLeft;
    private float barWidth;
    private float elapsed;
    private float progress;
    private int mistakes;
    private float lastPenaltyTime = -10f;
    private float lastScrollTime = -10f;
    private float lastScrollY;
    private int nextStep;
    private bool finished;
    private bool paused;

    private void Start()
    {
        playUi = transform.Find("PlayUI");
        if (playUi == null)
        {
            enabled = false;
            return;
        }

        timeBarFill = GetImage("TimeBarFill");
        timeBarTrack = playUi.Find("TimeBarTrack") as RectTransform;
        if (timeBarTrack != null)
        {
            timeBarTrackBase = timeBarTrack.anchoredPosition;
        }
        if (timeBarFill != null)
        {
            timeBarFill.type = Image.Type.Filled;
            timeBarFill.fillMethod = Image.FillMethod.Horizontal;
            timeBarFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            timeBarFill.fillAmount = 1f;
            timeBarFillBase = timeBarFill.rectTransform.anchoredPosition;
        }

        timelineFill = GetImage("TimelineFill");
        timelineCursor = playUi.Find("TimelineCursor") as RectTransform;
        if (timelineFill != null)
        {
            timelineFill.type = Image.Type.Filled;
            timelineFill.fillMethod = Image.FillMethod.Horizontal;
            timelineFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            timelineFill.fillAmount = 0f;
            var rt = timelineFill.rectTransform;
            barWidth = rt.rect.width;
            barLeft = rt.anchoredPosition.x - barWidth * rt.pivot.x;
        }

        var scrollTransform = playUi.Find("IngredientScroll");
        if (scrollTransform != null)
        {
            ingredientScroll = scrollTransform.GetComponent<ScrollRect>();
        }
        if (ingredientScroll != null && ingredientScroll.content != null)
        {
            lastScrollY = ingredientScroll.content.anchoredPosition.y;
        }

        winModal = transform.Find("WinModal") != null ? transform.Find("WinModal").gameObject : null;
        lossModal = transform.Find("LossModal") != null ? transform.Find("LossModal").gameObject : null;

        steps = new[]
        {
            MakeStep("noodles", "TlNoodles", "Noodles", 0),
            MakeStep("beef", "TlBeef", "BeefInPot", 1),
            MakeStep("salt", "TlSalt", "SaltInPot", 2),
            MakeStep("herbs", "TlHerbs", "HerbsInPot", 3),
            MakeStep("chili", "TlChili", "ChiliInPot", 4),
            MakeStep("herbs", "TlFreshHerbs", "ChoppedHerbs", 5),
            MakeStep("pepper", "TlPepper", "PepperInPot", 6),
            MakeStep("power", "TimelinePowerButton", null, 7),
        };

        BindCellButtons();
        BindButton("SaltShaker", "salt");
        BindButton("PepperShaker", "pepper");
        BindButton("StovePowerButton", "power");
        BindButton("TimelinePowerButton", "power");

        mistakes = 0;
        if (timeBarFill != null)
        {
            timeBarFill.fillAmount = 1f;
        }
        UpdateCursor(0f);
        UpdateIconVisuals(Time.unscaledTime);
        UpdatePenaltyFlash(Time.unscaledTime);
    }

    private Image GetImage(string name)
    {
        var t = playUi.Find(name);
        return t != null ? t.GetComponent<Image>() : null;
    }

    private StepInfo MakeStep(string source, string iconName, string potName, int markerIndex)
    {
        var step = new StepInfo { source = source };
        step.icon = GetImage(iconName);
        if (potName != null)
        {
            var pot = playUi.Find(potName);
            if (pot != null)
            {
                step.potObject = pot.gameObject;
                step.potBaseScale = pot.localScale;
                pot.gameObject.SetActive(false);
            }
        }

        var marker = playUi.Find("TimelineMarker" + markerIndex) as RectTransform;
        if (marker != null && barWidth > 0f)
        {
            step.target = Mathf.Clamp01((marker.anchoredPosition.x - barLeft) / barWidth);
        }
        else
        {
            step.target = markerIndex / 8f;
        }
        return step;
    }

    private void BindCellButtons()
    {
        var content = playUi.Find("IngredientScroll/Viewport/Content");
        if (content == null)
        {
            return;
        }
        foreach (Transform cell in content)
        {
            if (cell.childCount == 0)
            {
                continue;
            }
            var id = IngredientIdFromName(cell.GetChild(0).name);
            if (id == null)
            {
                continue;
            }
            var button = cell.GetComponent<Button>();
            if (button != null)
            {
                var captured = id;
                button.onClick.AddListener(() => OnIngredientClicked(captured));
            }
        }
    }

    private static string IngredientIdFromName(string name)
    {
        switch (name)
        {
            case "IngBeef": return "beef";
            case "IngNoodles": return "noodles";
            case "IngLime": return "lime";
            case "IngChili": return "chili";
            case "IngHerbs": return "herbs";
            default: return null;
        }
    }

    private void BindButton(string objectName, string id)
    {
        if (playUi == null)
        {
            return;
        }
        var target = playUi.Find(objectName);
        if (target == null)
        {
            return;
        }
        var button = target.GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(() => OnIngredientClicked(id));
        }
    }

    public void SetPaused(bool value)
    {
        paused = value;
    }

    private void Update()
    {
        var time = Time.unscaledTime;
        TrackScroll(time);

        if (!finished && !paused)
        {
            elapsed += Time.unscaledDeltaTime;
            progress = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, roundDuration));

            if (timelineFill != null)
            {
                timelineFill.fillAmount = progress;
            }
            UpdateCursor(progress);

            while (nextStep < steps.Length && progress > steps[nextStep].target + timingWindow)
            {
                steps[nextStep].missed = true;
                nextStep++;
                Penalty();
                if (finished)
                {
                    break;
                }
            }

            if (!finished && progress >= 1f)
            {
                Lose();
            }
        }

        UpdateIconVisuals(time);
        UpdatePenaltyFlash(time);
    }

    private void TrackScroll(float time)
    {
        if (ingredientScroll == null || ingredientScroll.content == null)
        {
            return;
        }
        var y = ingredientScroll.content.anchoredPosition.y;
        if (Mathf.Abs(y - lastScrollY) > 0.5f)
        {
            lastScrollTime = time;
        }
        lastScrollY = y;
    }

    private void UpdateCursor(float value)
    {
        if (timelineCursor == null)
        {
            return;
        }
        var pos = timelineCursor.anchoredPosition;
        pos.x = barLeft + barWidth * value;
        if (timelineFill != null)
        {
            pos.y = timelineFill.rectTransform.anchoredPosition.y;
        }
        timelineCursor.anchoredPosition = pos;
    }

    private void OnIngredientClicked(string id)
    {
        if (finished || paused || nextStep >= steps.Length)
        {
            return;
        }
        if (Time.unscaledTime - lastScrollTime < scrollClickGuard)
        {
            return;
        }

        var step = steps[nextStep];
        if (step.source != id)
        {
            Penalty();
            return;
        }
        if (progress < step.target - timingWindow || progress > step.target + timingWindow)
        {
            Penalty();
            return;
        }
        CompleteStep();
    }

    private void CompleteStep()
    {
        var step = steps[nextStep];
        step.done = true;
        if (step.potObject != null)
        {
            StartCoroutine(PopIn(step.potObject, step.potBaseScale));
        }
        UISound.Play("drop");
        nextStep++;

        if (nextStep >= steps.Length)
        {
            for (var i = 0; i < steps.Length; i++)
            {
                if (!steps[i].done)
                {
                    Lose();
                    return;
                }
            }
            Win();
        }
    }

    private IEnumerator PopIn(GameObject target, Vector3 baseScale)
    {
        if (target == null)
        {
            yield break;
        }
        target.SetActive(true);
        var t = target.transform;
        t.localScale = baseScale * 0.25f;
        var e = 0f;
        while (e < 1f)
        {
            e += Time.unscaledDeltaTime / 0.28f;
            t.localScale = baseScale * Mathf.LerpUnclamped(0.25f, 1f, Ease.OutBack(e));
            yield return null;
        }
        t.localScale = baseScale;
    }

    private void Penalty()
    {
        if (finished)
        {
            return;
        }
        mistakes++;
        if (timeBarFill != null)
        {
            timeBarFill.fillAmount = Mathf.Clamp01(1f - mistakes / (float)(allowedMistakes + 1));
        }
        lastPenaltyTime = Time.unscaledTime;
        UISound.Play("error");
        if (mistakes > allowedMistakes)
        {
            Lose();
        }
    }

    private void UpdatePenaltyFlash(float time)
    {
        var k = Mathf.Clamp01(1f - (time - lastPenaltyTime) / 0.35f);
        if (timeBarFill != null)
        {
            timeBarFill.color = Color.Lerp(Color.white, new Color(1f, 0.35f, 0.3f, 1f), k);
            var offset = Mathf.Sin(time * 70f) * 7f * k;
            timeBarFill.rectTransform.anchoredPosition = new Vector2(timeBarFillBase.x + offset, timeBarFillBase.y);
        }
        if (timeBarTrack != null)
        {
            var offset = Mathf.Sin(time * 70f) * 7f * k;
            timeBarTrack.anchoredPosition = new Vector2(timeBarTrackBase.x + offset, timeBarTrackBase.y);
        }
    }

    private void UpdateIconVisuals(float time)
    {
        for (var i = 0; i < steps.Length; i++)
        {
            var step = steps[i];
            if (step.icon == null)
            {
                continue;
            }
            Color color;
            if (step.done)
            {
                color = Color.white;
            }
            else if (step.missed)
            {
                color = new Color(0.45f, 0.45f, 0.45f, 0.55f);
            }
            else if (i == nextStep)
            {
                var pulse = 0.5f + 0.5f * Mathf.Sin(time * 6f);
                color = Color.Lerp(new Color(1f, 0.86f, 0.42f, 1f), Color.white, pulse);
                color.a = 1f;
            }
            else
            {
                color = new Color(1f, 1f, 1f, 0.55f);
            }
            step.icon.color = color;
        }
    }

    private void Win()
    {
        if (finished)
        {
            return;
        }
        finished = true;
        StartCoroutine(WinRoutine());
    }

    private IEnumerator WinRoutine()
    {
        var e = 0f;
        while (e < winDelay)
        {
            e += Time.unscaledDeltaTime;
            yield return null;
        }
        UISound.Play("confirmation");
        ShowModal(winModal);
    }

    private void Lose()
    {
        if (finished)
        {
            return;
        }
        finished = true;
        UISound.Play("error");
        ShowModal(lossModal);
    }

    private static void ShowModal(GameObject modal)
    {
        if (modal == null)
        {
            return;
        }
        var animator = modal.GetComponent<ModalAnimator>();
        if (animator != null)
        {
            animator.Show();
            return;
        }
        modal.SetActive(true);
    }
}
