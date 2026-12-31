using System;
using UnityEngine;

public static class PlayerData
{
    private const string CoinsKey = "Player_Coins";
    private const string CashKey = "Player_Cash";
    private const string ItemPrefix = "Player_Item_";
    private const string StarsPrefix = "Player_Stars_";
    private const int DefaultCoins = 1250;
    private const int DefaultCash = 150;

    public static event Action OnChanged;

    public static int Coins
    {
        get { return PlayerPrefs.GetInt(CoinsKey, DefaultCoins); }
    }

    public static int Cash
    {
        get { return PlayerPrefs.GetInt(CashKey, DefaultCash); }
    }

    public static void AddCoins(int amount)
    {
        if (amount <= 0)
        {
            return;
        }
        PlayerPrefs.SetInt(CoinsKey, Coins + amount);
        Notify();
    }

    public static bool SpendCoins(int amount)
    {
        if (amount <= 0 || Coins < amount)
        {
            return false;
        }
        PlayerPrefs.SetInt(CoinsKey, Coins - amount);
        Notify();
        return true;
    }

    public static void AddCash(int amount)
    {
        if (amount <= 0)
        {
            return;
        }
        PlayerPrefs.SetInt(CashKey, Cash + amount);
        Notify();
    }

    public static int GetItemCount(string id)
    {
        return PlayerPrefs.GetInt(ItemPrefix + id, 0);
    }

    public static void AddItem(string id, int amount)
    {
        if (amount <= 0)
        {
            return;
        }
        PlayerPrefs.SetInt(ItemPrefix + id, GetItemCount(id) + amount);
        Notify();
    }

    public static bool UseItem(string id)
    {
        var count = GetItemCount(id);
        if (count <= 0)
        {
            return false;
        }
        PlayerPrefs.SetInt(ItemPrefix + id, count - 1);
        Notify();
        return true;
    }

    public static int GetStars(int level)
    {
        return Mathf.Clamp(PlayerPrefs.GetInt(StarsPrefix + level, 0), 0, 3);
    }

    public static void SetStars(int level, int stars)
    {
        stars = Mathf.Clamp(stars, 0, 3);
        if (stars <= GetStars(level))
        {
            return;
        }
        PlayerPrefs.SetInt(StarsPrefix + level, stars);
        Notify();
    }

    private static void Notify()
    {
        PlayerPrefs.Save();
        OnChanged?.Invoke();
    }
}
