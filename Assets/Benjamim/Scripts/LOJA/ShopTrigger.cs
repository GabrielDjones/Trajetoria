using UnityEngine;

public class ShopTrigger : MonoBehaviour
{
    [SerializeField] private GameObject shopUI;

    private bool canOpen;

    void Update()
    {
        if (canOpen && Input.GetKeyDown(KeyCode.E))
        {
            shopUI.SetActive(!shopUI.activeSelf);

            Cursor.visible = shopUI.activeSelf;
            Cursor.lockState =
                shopUI.activeSelf
                ? CursorLockMode.None
                : CursorLockMode.Locked;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            canOpen = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            canOpen = false;
    }

}