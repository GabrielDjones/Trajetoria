using UnityEngine;

public enum CategoryPurchaseMode
{
    Normal,
    Exclusive
}

[CreateAssetMenu(fileName = "ShopCategory", menuName = "Shop/Category")]
public class ShopCategory : ScriptableObject
{
    public string categoryName;
    public Sprite icon;

    [Header("Purchase Settings")]
    public CategoryPurchaseMode purchaseMode;

    public ShopItemData[] items;

    // Item comprado nesta categoria exclusiva
    [HideInInspector]
    public ShopItemData purchasedItem;
}