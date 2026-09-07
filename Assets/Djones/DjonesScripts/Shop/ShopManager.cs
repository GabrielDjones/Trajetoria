using UnityEngine;

public class ShopManager : MonoBehaviour
{
    [SerializeField] private ShopItemData[] items;
    [SerializeField] private ShopItemUI itemPrefab;
    [SerializeField] private Transform content;

    private void Start()
    {
        foreach (ShopItemData item in items)
        {
            ShopItemUI itemUI = Instantiate(itemPrefab, content);
            itemUI.Setup(item);
        }
    }
}