using UnityEngine;
using UnityEngine.UI;

public class ShopController : MonoBehaviour
{
    private static readonly string[] ItemIds = { "noodles", "herbs", "beef" };

    [SerializeField] private Button[] itemButtons;
    [SerializeField] private Button coinAddButton;
    [SerializeField] private Button cashAddButton;
    [SerializeField] private int itemPrice = 150;
    [SerializeField] private int coinPack = 500;
    [SerializeField] private int cashPack = 50;

    private void Start()
    {
        if (itemButtons != null)
        {
            for (var i = 0; i < itemButtons.Length && i < ItemIds.Length; i++)
            {
                var index = i;
                if (itemButtons[i] != null)
                {
                    itemButtons[i].onClick.AddListener(() => BuyItem(index));
                }
            }
        }
        if (coinAddButton != null)
        {
            coinAddButton.onClick.AddListener(BuyCoins);
        }
        if (cashAddButton != null)
        {
            cashAddButton.onClick.AddListener(BuyCash);
        }
    }

    public void BuyItem(int index)
    {
        if (index < 0 || index >= ItemIds.Length)
        {
            return;
        }
        if (!PlayerData.SpendCoins(itemPrice))
        {
            UISound.Play("error");
            return;
        }
        PlayerData.AddItem(ItemIds[index], 1);
        UISound.Play("drop");
    }

    public void BuyCoins()
    {
        PlayerData.AddCoins(coinPack);
        UISound.Play("confirmation");
    }

    public void BuyCash()
    {
        PlayerData.AddCash(cashPack);
        UISound.Play("confirmation");
    }
}
