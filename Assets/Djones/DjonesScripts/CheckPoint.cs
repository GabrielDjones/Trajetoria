using UnityEngine;
using UnityEngine.Events;

public class CheckPoint : MonoBehaviour
{
    [SerializeField] private UnityEvent _nextPoint;
  
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("hit");
        Debug.Log(other.gameObject.name);
        if (!other.gameObject.TryGetComponent(out IAirplaneble airplaneFront))
            return;

      
        if(_nextPoint != null)
        {
            _nextPoint.Invoke();
        }
    
    }
}
