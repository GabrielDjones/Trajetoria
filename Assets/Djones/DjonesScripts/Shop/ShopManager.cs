
using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class ShopManager : MonoBehaviour, Iinteractable
{
    [SerializeField] private WalkCode _player;

    [Header("Categories")]
    [SerializeField] private ShopCategory[] categories;

    [Header("Shop UI")]
    [SerializeField] private ShopItemUI itemPrefab;
    [SerializeField] private Transform content;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private TMP_Text moneyText;

    private PlayerInventory inventory;

    private Outline _outline;
    private bool _open;

    private readonly List<ShopItemUI> spawnedItems =
        new List<ShopItemUI>();

    private void Start()
    {
        inventory = PlayerInventory.Instance;

        if (shopPanel != null)
            shopPanel.SetActive(false);

        _outline = GetComponentInChildren<Outline>();

        if (_outline != null)
            _outline.enabled = false;

        if (categories != null && categories.Length > 0)
            OpenCategory(0);

        RefreshMoney();
    }

    public void OpenCategory(int index)
    {
        if (categories == null ||
            index < 0 ||
            index >= categories.Length)
            return;

        ClearContent();

        ShopCategory category = categories[index];

        if (category == null || category.items == null)
            return;

        foreach (ShopItemData item in category.items)
        {
            if (item == null)
                continue;

            ShopItemUI itemUI = Instantiate(itemPrefab, content);

            itemUI.Setup(item, category, this);

            spawnedItems.Add(itemUI);
        }

        RefreshItems();
    }

    public bool CanBuyItem(ShopItemData item, ShopCategory category)
    {
        if (inventory == null)
            inventory = PlayerInventory.Instance;

        if (inventory == null)
            return false;

        return inventory.CanPurchase(item, category);
    }

    public void BuyItem(ShopItemData item, ShopCategory category)
    {
        if (inventory == null)
            inventory = PlayerInventory.Instance;

        if (inventory == null)
        {
            Debug.LogError("PlayerInventory não encontrado!");
            return;
        }

        bool success = inventory.TryPurchase(item, category);

        if (!success)
        {
            Debug.Log("Não foi possível comprar: " + item.itemName);
            return;
        }

        RefreshItems();
        RefreshMoney();
    }

    private void RefreshItems()
    {
        foreach (ShopItemUI item in spawnedItems)
        {
            if (item != null)
                item.RefreshAvailability();
        }
    }

    private void RefreshMoney()
    {
        if (inventory == null)
            inventory = PlayerInventory.Instance;

        if (moneyText != null && inventory != null)
            moneyText.text = "Dinheiro: " + inventory.Money;
    }

    private void ClearContent()
    {
        foreach (Transform child in content)
            Destroy(child.gameObject);

        spawnedItems.Clear();
    }

    public void CloseShop()
    {
        if (shopPanel != null)
            shopPanel.SetActive(false);

        if (_player != null)
            _player.enabled = true;

        Time.timeScale = 1f;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        _open = false;
    }

    public void OpenShop()
    {
        if (shopPanel != null)
            shopPanel.SetActive(true);
    }

    public void Interact()
    {
        if (_open)
            return;

        inventory = PlayerInventory.Instance;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        OpenCategory(0);

        Time.timeScale = 0f;

        if (_player != null)
            _player.enabled = false;

        _open = true;

        OpenShop();
        RefreshMoney();
    }

    public void ShowOutline()
    {
        if (_outline != null)
            _outline.enabled = true;
    }

    public void HideOutline()
    {
        if (_outline != null)
            _outline.enabled = false;
    }
}
