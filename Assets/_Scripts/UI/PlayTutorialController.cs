using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayTutorialController : MonoBehaviour
{
    [SerializeField] private GameObject tutorialModal;
    [SerializeField] private Button tutorialButton;
    [SerializeField] private Button overlayButton;
    [SerializeField] private TMP_Text footerText;
    [SerializeField] private PlayGameController gameController;
    [SerializeField] private bool showOnStart = true;
    [SerializeField] private float arrowBob = 8f;
    [SerializeField] private float arrowSpeed = 5f;

    private ModalAnimator modalAnimator;
    private Transform[] stepRoots;
    private Transform[] arrows;
    private Vector2[] arrowBase;
    private Vector2[] arrowDir;
    private int stepIndex;
    private bool open;

    private void Awake()
    {
        if (tutorialModal == null)
        {
            return;
        }
        var list = new List<Transform>();
        for (var i = 0; i < tutorialModal.transform.childCount; i++)
        {
            var child = tutorialModal.transform.GetChild(i);
            if (child.name.StartsWith("Step"))
            {
                list.Add(child);
            }
        }
        list.Sort((a, b) => StepNumber(a.name).CompareTo(StepNumber(b.name)));
        stepRoots = list.ToArray();
        arrows = new Transform[stepRoots.Length];
        arrowBase = new Vector2[stepRoots.Length];
        arrowDir = new Vector2[stepRoots.Length];
        for (var i = 0; i < stepRoots.Length; i++)
        {
            var arrow = stepRoots[i].Find("Arrow");
            arrows[i] = arrow;
            if (arrow == null)
            {
                continue;
            }
            var rt = (RectTransform)arrow;
            arrowBase[i] = rt.anchoredPosition;
            var rad = rt.localEulerAngles.z * Mathf.Deg2Rad;
            arrowDir[i] = new Vector2(-Mathf.Cos(rad), -Mathf.Sin(rad));
        }
    }

    private static int StepNumber(string name)
    {
        int.TryParse(name.Substring(4), out var n);
        return n;
    }

    private void Start()
    {
        if (tutorialModal != null)
        {
            modalAnimator = tutorialModal.GetComponent<ModalAnimator>();
        }
        if (tutorialButton != null)
        {
            tutorialButton.onClick.AddListener(Open);
        }
        if (overlayButton != null)
        {
            overlayButton.onClick.AddListener(NextStep);
        }
        if (showOnStart)
        {
            Open();
        }
    }

    public void Open()
    {
        if (open || tutorialModal == null)
        {
            return;
        }
        open = true;
        stepIndex = 0;
        ShowStep(0);
        if (gameController != null)
        {
            gameController.SetPaused(true);
        }
        if (modalAnimator != null)
        {
            modalAnimator.Show();
        }
        else
        {
            tutorialModal.SetActive(true);
        }
    }

    public void Close()
    {
        if (!open)
        {
            return;
        }
        open = false;
        if (modalAnimator != null)
        {
            modalAnimator.Hide();
        }
        else
        {
            tutorialModal.SetActive(false);
        }
        if (gameController != null)
        {
            gameController.SetPaused(false);
        }
    }

    public void NextStep()
    {
        if (!open)
        {
            return;
        }
        stepIndex++;
        if (stepRoots == null || stepIndex >= stepRoots.Length)
        {
            Close();
            return;
        }
        ShowStep(stepIndex);
    }

    private void ShowStep(int index)
    {
        if (stepRoots == null)
        {
            return;
        }
        for (var i = 0; i < stepRoots.Length; i++)
        {
            if (stepRoots[i] != null)
            {
                stepRoots[i].gameObject.SetActive(i == index);
            }
        }
        if (footerText != null)
        {
            footerText.text = (index + 1) + "/" + stepRoots.Length + " - Ấn để tiếp tục";
        }
    }

    private void Update()
    {
        if (!open || arrows == null || arrows.Length == 0)
        {
            return;
        }
        var i = Mathf.Clamp(stepIndex, 0, arrows.Length - 1);
        var arrow = arrows[i];
        if (arrow == null)
        {
            return;
        }
        var rt = (RectTransform)arrow;
        rt.anchoredPosition = arrowBase[i] + arrowDir[i] * (Mathf.Sin(Time.unscaledTime * arrowSpeed) * arrowBob);
    }
}
