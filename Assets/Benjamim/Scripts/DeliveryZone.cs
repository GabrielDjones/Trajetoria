using UnityEngine;

public class DeliveryZone : MonoBehaviour
{
    [SerializeField] private GameController controller;

    [Header("Delivery Sounds")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] deliverySounds;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("ENTROU NO DELIVERY ZONE: " + other.name);

        DeliveryPart part = other.GetComponentInParent<DeliveryPart>();

        if (part == null)
            return;

        if (part.delivered)
            return;

        part.delivered = true;

        Rigidbody rb = part.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        PlayRandomSound();

        controller.AddPart();
    }

    private void PlayRandomSound()
    {
        if (audioSource == null || deliverySounds.Length == 0)
            return;

        int randomIndex = Random.Range(0, deliverySounds.Length);

        audioSource.PlayOneShot(deliverySounds[randomIndex]);
    }
}