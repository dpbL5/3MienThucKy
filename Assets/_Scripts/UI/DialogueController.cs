using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class DialogueController : MonoBehaviour
{
    [SerializeField] private TMP_Text dialogueText;
    [TextArea(2, 4)]
    [SerializeField] private string[] lines;
    [SerializeField] private string nextSceneName = "Play";
    [Header("FX")]
    [SerializeField] private float charsPerSecond = 35f;
    [SerializeField] private float arrowBob = 8f;
    [SerializeField] private float glowPulse = 0.25f;

    private int index = -1;
    private int currentTotal;
    private bool typing;
    private bool leaving;
    private Coroutine typeRoutine;

    private RectTransform arrow;
    private Vector2 arrowBase;
    private SpriteRenderer leftGlow;
    private SpriteRenderer rightGlow;
    private Color leftGlowColor;
    private Color rightGlowColor;

    private void Start()
    {
        var arrowObject = GameObject.Find("ArrowIcon");
        if (arrowObject != null)
        {
            arrow = arrowObject.GetComponent<RectTransform>();
            if (arrow != null)
            {
                arrowBase = arrow.anchoredPosition;
            }
        }

        leftGlow = FindGlow("glow_left_0", out leftGlowColor);
        rightGlow = FindGlow("glow_right_0", out rightGlowColor);

        ShowNext();
    }

    private void Update()
    {
        AnimateIdle();

        var mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
        {
            return;
        }
        if (leaving)
        {
            return;
        }
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (typing)
        {
            FinishTyping();
            return;
        }
        ShowNext();
    }

    public void ShowNext()
    {
        index++;
        if (lines == null || index >= lines.Length)
        {
            leaving = true;
            SceneManager.LoadSceneAsync(nextSceneName);
            return;
        }
        if (dialogueText == null)
        {
            return;
        }
        if (typeRoutine != null)
        {
            StopCoroutine(typeRoutine);
        }
        typeRoutine = StartCoroutine(TypeLine(lines[index]));
    }

    public void Skip()
    {
        leaving = true;
        SceneManager.LoadSceneAsync(nextSceneName);
    }

    private IEnumerator TypeLine(string line)
    {
        typing = true;
        dialogueText.text = line;
        dialogueText.maxVisibleCharacters = 0;
        dialogueText.ForceMeshUpdate();
        currentTotal = dialogueText.textInfo.characterCount;
        var shown = 0f;
        while (shown < currentTotal)
        {
            shown += charsPerSecond * Time.unscaledDeltaTime;
            dialogueText.maxVisibleCharacters = Mathf.Min(currentTotal, Mathf.FloorToInt(shown));
            yield return null;
        }
        dialogueText.maxVisibleCharacters = currentTotal;
        typing = false;
        typeRoutine = null;
    }

    private void FinishTyping()
    {
        if (typeRoutine != null)
        {
            StopCoroutine(typeRoutine);
        }
        typeRoutine = null;
        typing = false;
        if (dialogueText != null)
        {
            dialogueText.maxVisibleCharacters = currentTotal;
        }
    }

    private void AnimateIdle()
    {
        var time = Time.unscaledTime;
        if (arrow != null)
        {
            var p = arrowBase;
            p.y += Mathf.Sin(time * 4f) * arrowBob;
            arrow.anchoredPosition = p;
        }
        if (leftGlow != null)
        {
            var c = leftGlowColor;
            c.a = leftGlowColor.a * (0.75f + glowPulse * Mathf.Sin(time * 1.7f));
            leftGlow.color = c;
        }
        if (rightGlow != null)
        {
            var c = rightGlowColor;
            c.a = rightGlowColor.a * (0.75f + glowPulse * Mathf.Sin(time * 1.7f + 1.4f));
            rightGlow.color = c;
        }
    }

    private static SpriteRenderer FindGlow(string name, out Color baseColor)
    {
        baseColor = Color.white;
        var go = GameObject.Find(name);
        if (go == null)
        {
            return null;
        }
        var sr = go.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            baseColor = sr.color;
        }
        return sr;
    }
}
