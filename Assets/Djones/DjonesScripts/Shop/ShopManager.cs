using UnityEngine;
using System.Collections.Generic;
using static UnityEditor.Experimental.GraphView.GraphView;

public class ShopManager : MonoBehaviour, Iinteractable
{

    [SerializeField] private WalkCode _player;

    [Header("Categories")]
    [SerializeField] private ShopCategory[] categories;

    [Header("Shop UI")]
    [SerializeField] private ShopItemUI itemPrefab;
    [SerializeField] private Transform content;
    [SerializeField] private GameObject shopPanel;

    private Outline _outline;
    private bool _open;
    private readonly List<ShopItemUI> spawnedItems =
        new List<ShopItemUI>();

    private void Start()
    {
        shopPanel.SetActive(false);
        _outline = GetComponentInChildren<Outline>();
        _outline.enabled = false;
        if (categories.Length > 0)
            OpenCategory(0);
    }

    public void OpenCategory(int index)
    {
        if (index < 0 || index >= categories.Length)
            return;

        ClearContent();

        ShopCategory category = categories[index];

        foreach (ShopItemData item in category.items)
        {
            ShopItemUI itemUI = Instantiate(itemPrefab, content);
            itemUI.Setup(item, category, this);
            spawnedItems.Add(itemUI);
        }
    }

    public void BuyItem(ShopItemData item, ShopCategory category)
    {
        if (category.purchaseMode == CategoryPurchaseMode.Exclusive)
        {
            category.purchasedItem = item;
        }

        Debug.Log("Item comprado: " + item.itemName);

        RefreshItems();
    }

    private void RefreshItems()
    {
        foreach (ShopItemUI item in spawnedItems)
        {
            if (item != null)
                item.RefreshAvailability();
        }
    }

    private void ClearContent()
    {
        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }

        spawnedItems.Clear();
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);
        _player.enabled = true;
        Time.timeScale = 1f;
        Cursor.visible = false;
        _open = false;
    }

    public void OpenShop()
    {
        shopPanel.SetActive(true);
    }

    public void Interact()
    {
        if (_open)
            return;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        OpenCategory(0);
        Time.timeScale = 0f;
        _player.enabled = false;
        _open = true;
        shopPanel.SetActive(true);
    }

    public void ShowOutline()
    {
        if (_outline != null)
        {
            _outline.enabled = true;
        }
    }

    public void HideOutline()
    {
        if (_outline != null)
        {
            _outline.enabled = false;
        }
    }
}