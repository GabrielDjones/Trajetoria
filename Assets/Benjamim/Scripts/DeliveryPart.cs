using UnityEngine;

public class DeliveryPart : MonoBehaviour
{
    [Header("Delivery Settings")]
    [HideInInspector]
    public bool delivered;

    public int value = 100;

    public void Deliver()
    {
        if (delivered)
            return;

        delivered = true;

        Debug.Log(gameObject.name + " foi entregue!");
    }
}