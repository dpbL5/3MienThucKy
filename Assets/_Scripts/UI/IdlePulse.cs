using UnityEngine;

public class IdlePulse : MonoBehaviour
{
    [SerializeField] private float amplitude = 0.04f;
    [SerializeField] private float speed = 2f;
    [SerializeField] private float phase = 0f;

    private Vector3 baseScale;

    private void Awake()
    {
        baseScale = transform.localScale;
    }

    private void Update()
    {
        var s = 1f + Mathf.Sin(Time.unscaledTime * speed + phase) * amplitude;
        transform.localScale = baseScale * s;
    }
}
