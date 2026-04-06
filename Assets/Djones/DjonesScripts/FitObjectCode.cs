using UnityEngine;

public class FitObjectCode : MonoBehaviour
{
    private ControlableOBJ _objCode;
    private Rigidbody _objRb;
    private bool _inRange;
    [SerializeField] private string _tagName;
    private GameController _controller;
    private void Start()
    {
        _controller = FindAnyObjectByType(typeof(GameController)) as GameController;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.TryGetComponent(out _objCode))
            return;
        if (!other.gameObject.CompareTag(_tagName))
            return;
        _objRb = other.GetComponent<Rigidbody>();

        _controller.AddObj();
        StaticObject();
    }
    private void Update()
    {
        if (_objRb == null)
            return;
        _objRb.transform.position = transform.position;   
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
