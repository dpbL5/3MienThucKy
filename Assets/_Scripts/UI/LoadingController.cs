using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingController : MonoBehaviour
{
    [SerializeField] private float loadingSpeed = 0.33f;
    [SerializeField] private Image loadingLiquid;
    [SerializeField] private TextMeshProUGUI loadingText;
    [SerializeField] private string homeSceneName = "Home";

    void Start()
    {
        if (loadingLiquid != null) loadingLiquid.fillAmount = 0f;
        if (loadingText != null) loadingText.SetText("0.0%");
        StartCoroutine(FakeLoading());
    }

    IEnumerator FakeLoading()
    {
        float progress = 0f;
        while (progress < 1f)
        {
            progress = Mathf.Clamp01(progress + loadingSpeed * Time.deltaTime);
            if (loadingLiquid != null) loadingLiquid.fillAmount = progress;
            if (loadingText != null) loadingText.SetText($"{progress * 100f:0.0}%");
            yield return null;
        }
        if (loadingText != null) loadingText.SetText("100%");
        SceneManager.LoadScene(homeSceneName);
    }
}
