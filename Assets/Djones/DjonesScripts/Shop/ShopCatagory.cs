using UnityEngine;

[CreateAssetMenu(
    fileName = "ShopCategory",
    menuName = "Shop/Category"
)]
public class ShopCategory : ScriptableObject
{
    public string categoryName;
    public Sprite icon;

    public ShopItemData[] items;
}