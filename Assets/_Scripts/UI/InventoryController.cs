using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryController : MonoBehaviour
{
    private static readonly string[] ItemIds = { "beef", "noodles", "herbs" };

    [SerializeField] private Image[] itemIcons;
    [SerializeField] private GameObject[] itemCountGroups;
    [SerializeField] private Button[] itemButtons;

    private void OnEnable()
    {
        PlayerData.OnChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        PlayerData.OnChanged -= Refresh;
    }

    private void Start()
    {
        if (itemButtons == null)
        {
            return;
        }
        for (var i = 0; i < itemButtons.Length && i < ItemIds.Length; i++)
        {
            var index = i;
            if (itemButtons[i] != null)
            {
                itemButtons[i].onClick.AddListener(() => UseItem(index));
            }
        }
    }

    public void UseItem(int index)
    {
        if (index < 0 || index >= ItemIds.Length)
        {
            return;
        }
        if (PlayerData.UseItem(ItemIds[index]))
        {
            UISound.Play("drop");
        }
    }

    public void Refresh()
    {
        if (itemIcons == null)
        {
            return;
        }
        for (var i = 0; i < itemIcons.Length && i < ItemIds.Length; i++)
        {
            var count = PlayerData.GetItemCount(ItemIds[i]);
            var hasItem = count > 0;
            if (itemIcons[i] != null)
            {
                itemIcons[i].gameObject.SetActive(hasItem);
            }
            if (itemCountGroups != null && i < itemCountGroups.Length && itemCountGroups[i] != null)
            {
                itemCountGroups[i].SetActive(hasItem);
                if (hasItem)
                {
                    var label = "X" + count;
                    foreach (var text in itemCountGroups[i].GetComponentsInChildren<TMP_Text>(true))
                    {
                        text.text = label;
                    }
                }
            }
        }
    }
}
