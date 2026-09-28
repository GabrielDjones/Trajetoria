using UnityEngine;

public class DestroyedPartCode : MonoBehaviour
{
    [SerializeField] private GameObject _particles;
    [SerializeField] private string _repairKitTag;
    private AirplaneBreak _airplaneBreakManager;
    void Start()
    {
        _airplaneBreakManager = GetComponentInParent<AirplaneBreak>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag(_repairKitTag))
            return;

        Destroy(other.gameObject);
        _airplaneBreakManager.ReturnBreakPoint(gameObject);
        gameObject.SetActive(false);
    }
}
