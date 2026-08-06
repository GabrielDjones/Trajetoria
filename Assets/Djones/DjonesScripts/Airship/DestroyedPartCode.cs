using UnityEngine;

public class DestroyedPartCode : MonoBehaviour
{
    [SerializeField] private string _repairKitTag;
    void Start()
    {
        
    }
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag(_repairKitTag))
            return;
        Destroy(other.gameObject);
    }
}
