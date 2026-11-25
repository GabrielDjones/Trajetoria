using UnityEngine;
using System.Collections.Generic;

public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory Instance;

    [Header("Money")]
    [SerializeField] private int startingMoney = 1000;
    [SerializeField] private int currentMoney;

    [Header("Inventory")]
    [SerializeField]
    private List<ShopItemData> purchasedItems =
        new List<ShopItemData>();

    [Header("Default Airship Stats")]
    [SerializeField] private AirshipStats defaultStats;

    public int Money => currentMoney;

    public AirshipStats Stats { get; private set; }

    public IReadOnlyList<ShopItemData> PurchasedItems => purchasedItems;

    private void Awake()
    {
        currentMoney = startingMoney;

        Stats = new AirshipStats
        {
            enginePower = defaultStats.enginePower,
            controlPower = defaultStats.controlPower,
            fuelCapacity = defaultStats.fuelCapacity,
            altitudeSpeed = defaultStats.altitudeSpeed
        };
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

    }

    public bool CanPurchase(ShopItemData item, ShopCategory category)
    {
        if (item == null || category == null)
            return false;

        if (purchasedItems.Contains(item))
            return false;

        if (currentMoney < item.price)
            return false;

        if (category.purchaseMode == CategoryPurchaseMode.Exclusive)
        {
            foreach (ShopItemData purchased in purchasedItems)
            {
                if (category.items != null &&
                    System.Array.IndexOf(category.items, purchased) >= 0)
                {
                    return false;
                }
            }
        }

        return true;
    }

    public bool TryPurchase(ShopItemData item, ShopCategory category)
    {
        if (!CanPurchase(item, category))
            return false;

        currentMoney -= item.price;
        purchasedItems.Add(item);

        ApplyUpgrade(item);

        Debug.Log("Comprado: " + item.itemName);
        Debug.Log("Dinheiro restante: " + currentMoney);

        return true;
    }

    private void ApplyUpgrade(ShopItemData item)
    {
        switch (item.upgradeType)
        {
            case UpgradeType.Engine:
                Stats.enginePower = item.statValue;
                break;

            case UpgradeType.Rudder:
                Stats.controlPower = item.statValue;
                break;

            case UpgradeType.Boiler:
                Stats.fuelCapacity = item.statValue;
                break;

            case UpgradeType.AltitudeControl:
                Stats.altitudeSpeed = item.statValue;
                break;
        }
    }

    public bool HasItem(ShopItemData item)
    {
        return purchasedItems.Contains(item);
    }
}