
using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory Instance;

    [Header("Money")]
    [SerializeField] private int startingMoney = 850;
    [SerializeField] private int currentMoney;

    [Header("Inventory")]
    [SerializeField]
    private List<ShopItemData> purchasedItems =
        new List<ShopItemData>();

    [Header("Default Airship Stats")]
    [SerializeField] private AirshipStats defaultStats;


    [SerializeField] private TMP_Text _moneyTxt;
    public int Money => currentMoney;
    public AirshipStats Stats { get; private set; }
    public IReadOnlyList<ShopItemData> PurchasedItems => purchasedItems;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        if(_moneyTxt != null)
            _moneyTxt.text = currentMoney.ToString();

        Instance = this;
        DontDestroyOnLoad(gameObject);

        currentMoney = startingMoney;

        if (defaultStats == null)
            defaultStats = new AirshipStats();

        Stats = new AirshipStats
        {
            enginePower = defaultStats.enginePower,
            controlPower = defaultStats.controlPower,
            fuelCapacity = defaultStats.fuelCapacity,
            altitudeSpeed = defaultStats.altitudeSpeed
        };
    }

    public bool CanPurchase(ShopItemData item, ShopCategory category)
    {
        if (item == null || category == null)
            return false;

        if (currentMoney < item.price)
            return false;

        // Categorias exclusivas permitem somente uma compra.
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

        // Categorias normais permitem compras repetidas.
        return true;
    }

    public bool TryPurchase(ShopItemData item, ShopCategory category)
    {
        if (!CanPurchase(item, category))
            return false;

        currentMoney -= item.price;
        if(_moneyTxt != null)
            _moneyTxt.text = currentMoney.ToString();

        purchasedItems.Add(item);

        ApplyUpgrade(item);

        Debug.Log("Item comprado: " + item.itemName);
        Debug.Log("Dinheiro restante: " + currentMoney);

        return true;
    }

    public int GetPurchasedAmount(ShopItemData item)
    {
        if (item == null)
            return 0;

        int amount = 0;

        foreach (ShopItemData purchased in purchasedItems)
        {
            if (purchased == item)
                amount++;
        }

        return amount;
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
