using UnityEngine;
using UnityEngine.Events;

public class CheckPoint : MonoBehaviour
{
    [SerializeField] private UnityEvent _nextPoint;
  
    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.TryGetComponent(out IAirplaneble airplane))
            return;

        Debug.Log("hit");
        if(_nextPoint != null)
        {
            _nextPoint.Invoke();
        }
    
    }
}
