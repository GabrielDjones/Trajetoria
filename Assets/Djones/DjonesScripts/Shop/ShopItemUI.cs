using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopItemUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private Image iconImage;
    [SerializeField] private Button buyButton;

    [Header("Visual")]
    [SerializeField] private GameObject unavailableOverlay;

    private ShopItemData item;
    private ShopCategory category;
    private ShopManager shopManager;

    public void Setup(
        ShopItemData itemData,
        ShopCategory itemCategory,
        ShopManager manager
    )
    {
        item = itemData;
        category = itemCategory;
        shopManager = manager;

        nameText.text = item.itemName;
        priceText.text = item.price.ToString();
        iconImage.sprite = item.icon;

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(Buy);

        RefreshAvailability();
    }

    private void Buy()
    {
        if (!CanBuy())
            return;

        shopManager.BuyItem(item, category);

        RefreshAvailability();
    }

    public void RefreshAvailability()
    {
        bool canBuy = CanBuy();

        buyButton.interactable = canBuy;

        if (unavailableOverlay != null)
            unavailableOverlay.SetActive(!canBuy);
    }

    private bool CanBuy()
    {
        if (category.purchaseMode == CategoryPurchaseMode.Exclusive)
        {
            if (category.purchasedItem != null &&
                category.purchasedItem != item)
            {
                return false;
            }
        }

        return true;
    }
}