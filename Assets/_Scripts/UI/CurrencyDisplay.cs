using System.Globalization;
using TMPro;
using UnityEngine;

public class CurrencyDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text coinText;
    [SerializeField] private TMP_Text cashText;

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
        if (coinText != null)
        {
            coinText.text = Format(PlayerData.Coins);
        }
        if (cashText != null)
        {
            cashText.text = Format(PlayerData.Cash);
        }
    }

    public static string Format(int value)
    {
        return value.ToString("N0", CultureInfo.InvariantCulture).Replace(",", ".");
    }
}
