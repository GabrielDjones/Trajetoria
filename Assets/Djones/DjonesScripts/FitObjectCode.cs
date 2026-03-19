using UnityEngine;

public class FitObjectCode : MonoBehaviour
{
    private ControlableOBJ _objCode;
    private Rigidbody _objRb;
    void Start()
    {
    }

    void Update()
    { 
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.TryGetComponent(out _objCode))
            return;

        _objRb = other.GetComponent<Rigidbody>();
        _objRb.freezeRotation = true;
        _objCode.gameObject.transform.position = transform.position;
        _objCode.enabled = false;
    }
}
