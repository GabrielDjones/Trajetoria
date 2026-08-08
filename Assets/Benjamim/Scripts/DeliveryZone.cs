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
            Debug.Log("O objeto não possui DeliveryPart.");
            return;
        }

        if (part.delivered)
        {
            Debug.Log("Essa peça já foi entregue.");
            return;
        }

        part.delivered = true;

        Rigidbody rb = part.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        Collider col = other.GetComponent<Collider>();

        if (col != null)
            col.enabled = false;

        Debug.Log("PEÇA ENTREGUE: " + part.gameObject.name);

        controller.AddPart();
    }
}