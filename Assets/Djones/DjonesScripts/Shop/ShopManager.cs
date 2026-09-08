using UnityEngine;
using UnityEngine.InputSystem;

public class ShopManager : MonoBehaviour, Iinteractable
{
    private Outline _outline;
    [SerializeField] private WalkCode _player;

    [Header("Shop")]
    [SerializeField] private GameObject shopPanel;

    [Header("Categories")]
    [SerializeField] private ShopCategory[] categories;

    [Header("Items")]
    [SerializeField] private ShopItemUI itemPrefab;
    [SerializeField] private Transform content;

    private void Start()
    {
        shopPanel.SetActive(false);
        _outline = GetComponentInChildren<Outline>();
        _outline.enabled = false;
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
            itemUI.Setup(item);
        }
    }

    private void ClearContent()
    {
        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);
        _player.enabled = true;
        Time.timeScale = 1f;
        Cursor.visible = false;
    }

    public void Interact()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        shopPanel.SetActive(true);
        OpenCategory(0);
        Time.timeScale = 0f;
        _player.enabled = false;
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