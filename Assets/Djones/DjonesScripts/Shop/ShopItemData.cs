using UnityEngine;

[CreateAssetMenu(
    fileName = "ShopItem",
    menuName = "Shop/Item"
)]
public class ShopItemData : ScriptableObject
{
    [Header("Info")]
    public string id;
    public string itemName;
    public Sprite icon;

    [TextArea]
    public string description;

    [Header("Price")]
    public int price;

    [Header("Object")]
    public GameObject prefab;
}