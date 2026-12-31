using UnityEngine;

[RequireComponent(typeof(Camera))]
public class AspectRatioEnforcer : MonoBehaviour
{
    [SerializeField] private float targetAspect = 16f / 9f;

    private Camera cam;
    private int lastWidth = -1;
    private int lastHeight = -1;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        Apply();
    }

    private void Update()
    {
        if (Screen.width == lastWidth && Screen.height == lastHeight)
        {
            return;
        }
        Apply();
    }

    private void Apply()
    {
        if (cam == null)
        {
            cam = GetComponent<Camera>();
        }
        if (cam == null)
        {
            return;
        }
        lastWidth = Screen.width;
        lastHeight = Screen.height;
        if (lastWidth <= 0 || lastHeight <= 0 || targetAspect <= 0f)
        {
            return;
        }
        var windowAspect = (float)lastWidth / lastHeight;
        Rect rect;
        if (windowAspect > targetAspect)
        {
            var w = targetAspect / windowAspect;
            rect = new Rect((1f - w) * 0.5f, 0f, w, 1f);
        }
        else
        {
            var h = windowAspect / targetAspect;
            rect = new Rect(0f, (1f - h) * 0.5f, 1f, h);
        }
        cam.rect = rect;
    }
}
