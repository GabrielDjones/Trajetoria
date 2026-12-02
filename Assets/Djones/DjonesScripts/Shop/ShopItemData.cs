using UnityEngine;

public enum UpgradeType
{
    None,
    Engine,
    Rudder,
    Boiler,
    AltitudeControl
}

[CreateAssetMenu(fileName = "ShopItem", menuName = "Shop/Item")]
public class ShopItemData : ScriptableObject
{
    [Header("Item")]
    public string id;
    public string itemName;
    public int price;
    public Sprite icon;
    public Color iconColor = Color.white;

    [TextArea]
    public string description;

    [Header("Upgrade")]
    public UpgradeType upgradeType;

    [Header("Stats")]
    public float statValue;
}