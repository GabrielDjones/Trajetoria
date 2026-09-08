using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopItemUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text itemName;
    [SerializeField] private TMP_Text description;
    [SerializeField] private TMP_Text price;
    [SerializeField] private Button buyButton;

    private ShopItemData _item;

    public void Setup(ShopItemData item)
    {
        _item = item;

        icon.sprite = item.icon;
        itemName.text = item.itemName;
        description.text = item.description;
        price.text = item.price.ToString();

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(Buy);
    }

    private void Buy()
    {
        Debug.Log($"Comprando: {_item.itemName}");
    }
}