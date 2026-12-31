using UnityEngine;
using UnityEngine.UI;

public class CookingSteam : MonoBehaviour
{
    public const int PuffCount = 9;

    [SerializeField] private float loopDuration = 1.4f;
    [SerializeField] private Vector2 spineOrigin = new Vector2(902f, 600f);
    [SerializeField] private float spineScale = 0.42f;
    [SerializeField] private float peakAlpha = 1f;

    private struct PuffData
    {
        public float delay;
        public float end;
        public Vector2 rest;
        public Vector2 from;
        public Vector2 to;
        public float rotFrom;
        public float rotTo;
        public float scaleFrom;
        public float scaleTo;
        public float alphaPeak;
        public float alphaEnd;
    }

    private class Puff
    {
        public RectTransform target;
        public Image image;
        public float delay;
        public float end;
        public Vector2 from;
        public Vector2 to;
        public float rotFrom;
        public float rotTo;
        public float scaleFrom;
        public float scaleTo;
        public float alphaPeak;
        public float alphaEnd;
    }

    private static readonly PuffData[] Data =
    {
        new PuffData { delay = 0.3333333f, end = 1.3333334f, rest = new Vector2(-96.27892f, 927.7052f), from = new Vector2(7.019256f, 45.62573f), to = new Vector2(7.019256f, 385.2864f), rotFrom = 39.2518f, rotTo = -4.813476f, scaleFrom = 0.8910209f, scaleTo = 1.6236706f, alphaPeak = 0.8333333f, alphaEnd = 1.3333334f },
        new PuffData { delay = 0.4f, end = 1.4f, rest = new Vector2(27.575684f, 425.8498f), from = new Vector2(-112.30977f, 66.68408f), to = new Vector2(-226.816f, 406.3448f), rotFrom = 0f, rotTo = -44.06528f, scaleFrom = 0.544228f, scaleTo = 1.2768778f, alphaPeak = 0.9f, alphaEnd = 1.4f },
        new PuffData { delay = 0.13333334f, end = 1.1333333f, rest = new Vector2(186.2965f, 785.0895f), from = new Vector2(94.7611f, 28.077637f), to = new Vector2(193.0323f, 367.7383f), rotFrom = -92.05345f, rotTo = -136.11873f, scaleFrom = 0.8056775f, scaleTo = 1.5383272f, alphaPeak = 0.6333333f, alphaEnd = 1.1333333f },
        new PuffData { delay = 0.2666667f, end = 1.4f, rest = new Vector2(50.39056f, 602.867f), from = new Vector2(21.058167f, 42.11621f), to = new Vector2(157.9357f, 381.7769f), rotFrom = 45.68128f, rotTo = 1.616001f, scaleFrom = 0.354135f, scaleTo = 1.0867847f, alphaPeak = 0.8333333f, alphaEnd = 1.4f },
        new PuffData { delay = 0f, end = 0.9333333f, rest = new Vector2(-68.74943f, 757.5572f), from = new Vector2(-56.15485f, -56.15497f), to = new Vector2(45.62593f, 283.5057f), rotFrom = 0f, rotTo = -44.06528f, scaleFrom = 0.2602801f, scaleTo = 0.9929298f, alphaPeak = 0.4666667f, alphaEnd = 0.9333333f },
        new PuffData { delay = 0.23333333f, end = 1.3666667f, rest = new Vector2(-191.5226f, 957.0191f), from = new Vector2(-77.21304f, -28.07739f), to = new Vector2(-203.5613f, 311.58325f), rotFrom = 17.25029f, rotTo = -26.81499f, scaleFrom = 0.3151938f, scaleTo = 1.0478435f, alphaPeak = 0.8f, alphaEnd = 1.3666667f },
        new PuffData { delay = 0.1f, end = 1.1f, rest = new Vector2(-181.79495f, 568.8275f), from = new Vector2(-136.8775f, -14.038757f), to = new Vector2(-245.67795f, 325.6219f), rotFrom = -8.281197f, rotTo = -52.34647f, scaleFrom = 0.08451086f, scaleTo = 0.8171605f, alphaPeak = 0.6f, alphaEnd = 1.1f },
        new PuffData { delay = 0.1f, end = 1.1666666f, rest = new Vector2(-168.86087f, 754.995f), from = new Vector2(0f, 0f), to = new Vector2(-73.70337f, 339.6606f), rotFrom = 0f, rotTo = -44.06528f, scaleFrom = 0.20296407f, scaleTo = 0.9356137f, alphaPeak = 0.6333333f, alphaEnd = 1.1666666f },
        new PuffData { delay = 0.06666667f, end = 1.1333333f, rest = new Vector2(259.2085f, 556.84f), from = new Vector2(-38.60672f, -80.72266f), to = new Vector2(59.66455f, 258.938f), rotFrom = 0f, rotTo = -44.06528f, scaleFrom = 0.25266355f, scaleTo = 0.9853132f, alphaPeak = 0.6f, alphaEnd = 1.1333333f },
    };

    private Puff[] puffs;
    private float startTime;

    private void Start()
    {
        EnsurePuffs();
        startTime = Time.unscaledTime;
        ApplyAt(0f);
    }

    private void Update()
    {
        ApplyAt(Time.unscaledTime - startTime);
    }

    private void EnsurePuffs()
    {
        if (puffs != null)
        {
            return;
        }
        puffs = new Puff[Data.Length];
        for (var i = 0; i < Data.Length; i++)
        {
            var d = Data[i];
            var rt = transform.Find("Steam" + (i + 1)) as RectTransform;
            puffs[i] = new Puff
            {
                target = rt,
                image = rt != null ? rt.GetComponent<Image>() : null,
                delay = d.delay,
                end = d.end,
                rotFrom = d.rotFrom,
                rotTo = d.rotTo,
                scaleFrom = d.scaleFrom,
                scaleTo = d.scaleTo,
                alphaPeak = d.alphaPeak,
                alphaEnd = d.alphaEnd,
                from = ToCanvas(d.rest + d.from),
                to = ToCanvas(d.rest + d.to)
            };
        }
    }

    private Vector2 ToCanvas(Vector2 spinePos)
    {
        return new Vector2(
            spineOrigin.x + spinePos.x * spineScale - 960f,
            540f - spineOrigin.y + spinePos.y * spineScale);
    }

    public void ApplyAt(float time)
    {
        EnsurePuffs();
        var cycle = Mathf.Repeat(time, loopDuration);
        for (var i = 0; i < puffs.Length; i++)
        {
            var p = puffs[i];
            if (p.target == null)
            {
                continue;
            }
            if (cycle < p.delay || cycle > p.end)
            {
                SetAlpha(p, 0f);
                continue;
            }
            var k = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(p.delay, p.end, cycle));
            p.target.anchoredPosition = Vector2.LerpUnclamped(p.from, p.to, k);
            p.target.localRotation = Quaternion.Euler(0f, 0f, Mathf.LerpUnclamped(p.rotFrom, p.rotTo, k));
            var scale = Mathf.LerpUnclamped(p.scaleFrom, p.scaleTo, k) * spineScale;
            p.target.localScale = new Vector3(scale, scale, 1f);
            float alpha;
            if (cycle < p.alphaPeak)
            {
                alpha = Ease.OutCubic(Mathf.InverseLerp(p.delay, p.alphaPeak, cycle));
            }
            else
            {
                var outK = Mathf.InverseLerp(p.alphaPeak, p.alphaEnd, cycle);
                alpha = 1f - outK * outK * outK;
            }
            SetAlpha(p, alpha * peakAlpha);
        }
    }

    private void SetAlpha(Puff p, float alpha)
    {
        if (p.image != null)
        {
            var color = p.image.color;
            color.a = alpha;
            p.image.color = color;
        }
        p.target.gameObject.SetActive(alpha > 0.001f);
    }
}
