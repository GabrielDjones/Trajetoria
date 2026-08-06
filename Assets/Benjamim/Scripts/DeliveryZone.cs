using UnityEngine;

public class DeliveryZone : MonoBehaviour
{
    [SerializeField] private GameController controller;

    private void OnTriggerEnter(Collider other)
    {
        DeliveryPart part = other.GetComponent<DeliveryPart>();

        if (part == null)
            return;

        if (part.delivered)
            return;

        part.delivered = true;

        Rigidbody rb = other.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        controller.AddPart();
    }
}