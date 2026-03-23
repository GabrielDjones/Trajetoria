using UnityEngine;

public class FitObjectCode : MonoBehaviour
{
    private ControlableOBJ _objCode;
    private Rigidbody _objRb;
    private bool _inRange;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.TryGetComponent(out _objCode))
            return;

        _objRb = other.GetComponent<Rigidbody>();

        StaticObject();
    }

    private void StaticObject()
    {
        _objCode.gameObject.transform.rotation = transform.rotation;
        _objRb.isKinematic = true;
        _objRb.freezeRotation = true;
        _objCode.gameObject.transform.position = transform.position;
        _objCode.enabled = false;
    }
}
