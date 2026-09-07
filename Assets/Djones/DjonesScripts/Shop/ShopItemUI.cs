using TMPro;
using UnityEngine;
using UnityEngine.UI;
[System.Serializable]
public class ShopItem
{
    public string id;
    public string itemName;
    public int price;
}


public class ShopItemUI : MonoBehaviour
{
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private Image iconImage;
    [SerializeField] private Button buyButton;

    private ShopItemData _item;

    public void Setup(ShopItemData item)
    {
        _item = item;

        nameText.text = item.itemName;
        priceText.text = item.price.ToString();
        iconImage.sprite = item.icon;
    }

    public void Buy()
    {
        if (_item == null)
            return;

        Debug.Log($"Comprando {_item.itemName}");
    }
}