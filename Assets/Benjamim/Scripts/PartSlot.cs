using System.Collections;
using UnityEngine;

public class PartSlot : MonoBehaviour
{
    [Header("Slot")]
    [SerializeField] private PartType acceptedType;
    [SerializeField] private Transform snapPoint;

    [Header("Settings")]
    [SerializeField] private float snapSpeed = 3f;

    [Header("Visual")]
    [SerializeField] private GameObject slotVisual;

    private bool occupied;

    private void OnTriggerEnter(Collider other)
    {
        if (occupied)
            return;

        if (!other.TryGetComponent(out EnginePart part))
            return;

        if (part.type != acceptedType)
            return;

        StartCoroutine(SnapPart(part));
    }

    private IEnumerator SnapPart(EnginePart part)
    {
        occupied = true;

        Rigidbody rb = part.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.useGravity = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.isKinematic = true;
        }

        Collider col = part.GetComponent<Collider>();

        if (col != null)
        {
            col.enabled = false;
        }

        Transform obj = part.transform;

        Vector3 startPos = obj.position;
        Quaternion startRot = obj.rotation;

        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * snapSpeed;

            obj.position = Vector3.Lerp(startPos, snapPoint.position, t);
            obj.rotation = Quaternion.Slerp(startRot, snapPoint.rotation, t);

            yield return null;
        }

        obj.position = snapPoint.position;
        obj.rotation = snapPoint.rotation;

        obj.SetParent(snapPoint);

        if (slotVisual != null)
        {
            slotVisual.SetActive(false);
        }
    }
}