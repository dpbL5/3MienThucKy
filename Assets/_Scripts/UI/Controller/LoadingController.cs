using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingController : MonoBehaviour
{
    [SerializeField] private float loadingSpeed = 0.33f;
    [SerializeField] private Image loadingBowl;
    [SerializeField] private RectTransform loadingLiquid;
    [SerializeField] private float liquidStartY = -219f;
    [SerializeField] private float liquidEndY = 93f;
    [SerializeField] private TextMeshProUGUI loadingText;
    [SerializeField] private string homeSceneName = "Home";

    void Start()
    {
        if (loadingBowl != null) loadingBowl.fillAmount = 0f;
        ApplyProgress(0f);
        if (loadingText != null) loadingText.SetText("0.0%");
        StartCoroutine(FakeLoading());
    }

    IEnumerator FakeLoading()
    {
        float progress = 0f;
        while (progress < 1f)
        {
            if (loadingText != null) loadingText.SetText($"{progress * 100f:0.0}%");
            progress += loadingSpeed * Time.deltaTime;
            progress = Mathf.Clamp01(progress);
            ApplyProgress(progress);
            yield return null;
        }
        if (loadingText != null) loadingText.SetText("100%");
        SceneManager.LoadScene(homeSceneName);
    }

    void ApplyProgress(float progress)
    {
        if (loadingLiquid != null)
        {
            Vector2 pos = loadingLiquid.anchoredPosition;
            pos.y = Mathf.Lerp(liquidStartY, liquidEndY, progress);
            loadingLiquid.anchoredPosition = pos;
        }
        else if (loadingBowl != null)
        {
            loadingBowl.fillAmount = progress;
        }
    }
}
