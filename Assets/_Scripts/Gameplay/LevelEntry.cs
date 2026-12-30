using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class LevelEntry : MonoBehaviour
{
    [SerializeField] private string sceneName;
    [Header("FX")]
    [SerializeField] private float pressScale = 0.9f;
    [SerializeField] private float hoverScale = 1.04f;
    [SerializeField] private float punchScale = 1.12f;
    [SerializeField] private float lerpSpeed = 20f;
    [SerializeField] private float punchDecay = 2.5f;
    [SerializeField] private float loadDelay = 0.15f;
    [SerializeField] private string clickSound = "click";

    private Vector3 baseScale;
    private bool hovered;
    private bool pressed;
    private bool loading;
    private float punch;

    private void Awake()
    {
        baseScale = transform.localScale;
    }

    private void OnEnable()
    {
        punch = 0f;
        pressed = false;
        hovered = false;
        loading = false;
        transform.localScale = baseScale;
    }

    private void Update()
    {
        var mouse = Mouse.current;
        if (mouse != null && !loading)
        {
            hovered = IsPointerOver();

            if (hovered && mouse.leftButton.wasPressedThisFrame)
            {
                pressed = true;
            }

            if (mouse.leftButton.wasReleasedThisFrame)
            {
                if (pressed && hovered)
                {
                    Trigger();
                }
                pressed = false;
            }
        }
        else
        {
            hovered = false;
        }

        Animate();
    }

    private bool IsPointerOver()
    {
        var mouse = Mouse.current;
        if (mouse == null)
        {
            return false;
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return false;
        }

        var cam = Camera.main;
        if (cam == null)
        {
            return false;
        }

        var hit = Physics2D.OverlapPoint(cam.ScreenToWorldPoint(mouse.position.ReadValue()));
        return hit != null && hit.gameObject == gameObject;
    }

    private void Trigger()
    {
        pressed = false;
        hovered = false;
        punch = 1f;
        loading = true;
        UISound.Play(clickSound);
        StartCoroutine(LoadRoutine());
    }

    private IEnumerator LoadRoutine()
    {
        var elapsed = 0f;
        while (elapsed < loadDelay)
        {
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        SceneManager.LoadSceneAsync(sceneName);
    }

    private void Animate()
    {
        punch = Mathf.MoveTowards(punch, 0f, Time.unscaledDeltaTime * punchDecay);

        var goal = baseScale;
        if (pressed)
        {
            goal *= pressScale;
        }
        else if (hovered)
        {
            goal *= hoverScale;
        }
        goal *= 1f + punch * (punchScale - 1f);

        transform.localScale = Vector3.Lerp(transform.localScale, goal, Mathf.Clamp01(Time.unscaledDeltaTime * lerpSpeed));
    }
}
