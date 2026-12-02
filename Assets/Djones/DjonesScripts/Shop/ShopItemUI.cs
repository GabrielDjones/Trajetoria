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

        if (nameText != null)
            nameText.text = item.itemName;

        if (priceText != null)
            priceText.text = item.price.ToString();

        if (iconImage != null)
        {
            iconImage.sprite = item.icon;
            iconImage.color = item.iconColor;
        }

        if (buyButton != null)
        {
            buyButton.onClick.RemoveAllListeners();
            buyButton.onClick.AddListener(Buy);
        }

        RefreshAvailability();
    }

    private void Buy()
    {
        if (shopManager == null)
            return;

        if (!shopManager.CanBuyItem(item, category))
            return;

        shopManager.BuyItem(item, category);
    }

    public void RefreshAvailability()
    {
        if (shopManager == null)
            return;

        bool canBuy = shopManager.CanBuyItem(item, category);

        if (buyButton != null)
            buyButton.interactable = canBuy;

        if (unavailableOverlay != null)
            unavailableOverlay.SetActive(!canBuy);
    }
}