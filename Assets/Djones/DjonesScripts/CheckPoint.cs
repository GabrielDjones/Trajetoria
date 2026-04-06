using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class CheckPoint : MonoBehaviour
{
    [SerializeField] private UnityEvent _nextPoint;
    [Header("Victory Point")]
    [SerializeField] private bool _finalPoint;
    [SerializeField] private string _winScene;    
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.gameObject.name);
        if (!other.gameObject.TryGetComponent(out IAirplaneble airplaneFront))
            return;

      
        if(_nextPoint != null)
        {
            _nextPoint.Invoke();
        }

        if (!_finalPoint)
            return;


        SceneManager.LoadScene(_winScene);
    }
}
