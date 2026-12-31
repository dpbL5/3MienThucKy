using UnityEngine;

public class MapStars : MonoBehaviour
{
    [SerializeField] private int levelIndex = 1;
    [SerializeField] private SpriteRenderer[] stars;
    [SerializeField] private Sprite filledSprite;
    [SerializeField] private Sprite emptySprite;

    private void OnEnable()
    {
        PlayerData.OnChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        PlayerData.OnChanged -= Refresh;
    }

    public void Refresh()
    {
        if (stars == null)
        {
            return;
        }
        var earned = PlayerData.GetStars(levelIndex);
        for (var i = 0; i < stars.Length; i++)
        {
            if (stars[i] == null)
            {
                continue;
            }
            stars[i].sprite = i < earned ? filledSprite : emptySprite;
        }
    }
}
