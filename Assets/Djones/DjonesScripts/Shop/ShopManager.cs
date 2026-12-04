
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

    [Header("Sounds")]
    [SerializeField] private AudioClip openShopSound;
    [SerializeField] private AudioClip closeShopSound;
    [SerializeField] private AudioClip buttonSound;
    [SerializeField] private AudioClip purchaseSound;
    [SerializeField] private AudioClip errorSound;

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
            LoadCategory(0);

        RefreshMoney();
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && AudioManager.instance != null)
        {
            AudioManager.instance.TocarSom(clip);
        }
    }

    public void PlayButtonSound()
    {
        PlaySound(buttonSound);
    }

    public void OpenCategory(int index)
    {
        if (categories == null ||
            index < 0 ||
            index >= categories.Length)
            return;

        PlayButtonSound();
        LoadCategory(index);
    }

    private void LoadCategory(int index)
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
            PlaySound(errorSound);
            Debug.LogError("PlayerInventory não encontrado!");
            return;
        }

        bool success = inventory.TryPurchase(item, category);

        if (!success)
        {
            PlaySound(errorSound);
            Debug.Log("Não foi possível comprar: " + item.itemName);
            return;
        }

        PlaySound(purchaseSound);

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
        if (!_open)
            return;

        PlaySound(closeShopSound);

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

        PlaySound(openShopSound);
    }

    public void Interact()
    {
        if (_open)
            return;

        inventory = PlayerInventory.Instance;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        LoadCategory(0);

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
