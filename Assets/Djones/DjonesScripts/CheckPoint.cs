using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class CheckPoint : MonoBehaviour
{
    [SerializeField] private UnityEvent _nextPoint;
    [Header("Victory Point")]
    [SerializeField] private bool _finalPoint;
    [SerializeField] private string _winScene;    
    [SerializeField] private AudioClip somCheckpoint;
    [SerializeField] private AudioClip somAparecer;
    private bool jaIniciou;
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.gameObject.name);
        if (!other.gameObject.TryGetComponent(out IAirplaneble airplaneFront))
            return;

      
        if(_nextPoint != null)
        {
            _nextPoint.Invoke();
        }
        if (somCheckpoint != null)
{
    AudioManager.instance.TocarSom(somCheckpoint);
}

        if (!_finalPoint)
            return;


        SceneManager.LoadScene(_winScene);
    }
    void OnEnable()
{
    if (!jaIniciou)
    {
        jaIniciou = true;
        return;
    }

    if (somAparecer != null)
    {
        AudioManager.instance.TocarSom(somAparecer);
    }
}
}


