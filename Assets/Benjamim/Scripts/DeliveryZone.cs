using UnityEngine;

public class DeliveryZone : MonoBehaviour
{
    [SerializeField] private GameController controller;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("ENTROU NO DELIVERY ZONE: " + other.name);

        DeliveryPart part = other.GetComponentInParent<DeliveryPart>();

        if (part == null)
        {
            return;
        }
        if (part.delivered)
        {        
            return;
        }
        part.delivered = true;

        Rigidbody rb = part.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        Collider col = other.GetComponent<Collider>();


        controller.AddPart();
    }
}