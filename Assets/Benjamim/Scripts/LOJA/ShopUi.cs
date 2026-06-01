using UnityEngine;

public class ShopUI : MonoBehaviour
{
    [SerializeField] private GameObject shopPanel;

    private bool isOpen;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            ToggleShop();
        }
    }

    void ToggleShop()
    {
        isOpen = !isOpen;

        shopPanel.SetActive(isOpen);

        Cursor.visible = isOpen;
        Cursor.lockState = isOpen
            ? CursorLockMode.None
            : CursorLockMode.Locked;
    }
}