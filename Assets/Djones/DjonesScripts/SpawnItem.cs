
using TMPro;
using UnityEngine;

public class SpawnItem : MonoBehaviour, Iinteractable
{
    [Header("Shop")]
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private ShopItemData shopItem;

    [Header("Spawn")]
    [SerializeField] private GameObject objectToSpawn;
    [SerializeField] private GameObject parentObject;
    [SerializeField] private Transform spawnTransform;
    [SerializeField] private ParticleSystem spawnParticleSystem;

    [Header("UI")]
    [SerializeField] private TMP_Text indexText;

    private int actualIndex;
    private int spawnIndex;

    private Outline outline;

    private void Start()
    {
        outline = GetComponentInChildren<Outline>();

        if (outline != null)
            outline.enabled = false;

        if (inventory == null)
            inventory = FindFirstObjectByType<PlayerInventory>();

        UpdateAmount();
    }

    private void UpdateAmount()
    {
        if (inventory == null || shopItem == null)
        {
            actualIndex = 0;
        }
        else
        {
            actualIndex = inventory.GetPurchasedAmount(shopItem);
        }

        spawnIndex = actualIndex;

        if (indexText != null)
            indexText.text = $"{actualIndex}/{spawnIndex}";
    }

    private void Spawn()
    {
        if (objectToSpawn == null || actualIndex <= 0)
            return;

        actualIndex--;

        if (indexText != null)
            indexText.text = $"{actualIndex}/{spawnIndex}";

        if (spawnParticleSystem != null)
            spawnParticleSystem.Play();

        Instantiate(
            objectToSpawn,
            spawnTransform.position,
            spawnTransform.rotation,
            parentObject != null ? parentObject.transform : null
        );
    }

    public void ShowOutline()
    {
        if (outline != null)
            outline.enabled = true;
    }

    public void HideOutline()
    {
        if (outline != null)
            outline.enabled = false;
    }

    public void Interact()
    {
        Spawn();
    }

    public void StopInteract()
    {

    }
}
