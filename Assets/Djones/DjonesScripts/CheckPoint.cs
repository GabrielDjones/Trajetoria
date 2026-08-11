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
    [SerializeField] private AudioClip somDirecional;
    [SerializeField] private bool ativo;
    private AudioSource audio3D;
    [SerializeField] private float volumeSom = 0.3f;
    private bool jaIniciou;
    private void OnTriggerEnter(Collider other)
    {
        if (audio3D != null)
        {
            audio3D.Stop();
        }
        Debug.Log(other.gameObject.name);
        if (!other.gameObject.TryGetComponent(out IAirplaneble airplaneFront))
        {
           // print("o objeto é" other.gameObject.name);
            return;
        }
           

      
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
    void Start()
    {
        Debug.Log(somDirecional);
        if (audio3D != null)
        {
            audio3D.Play();
        }
        if (somDirecional != null)
        {
            audio3D = gameObject.AddComponent<AudioSource>();

            audio3D.clip = somDirecional;
            audio3D.loop = true;
            audio3D.spatialBlend = 1f;
            audio3D.minDistance = 5f;
            audio3D.maxDistance = 30f;
            audio3D.volume = 0.8f;
            audio3D.playOnAwake = false;

            if (ativo)
                audio3D.Play();
        }
    }
    public void AtivarCheckpoint()
    {
        ativo = true;

        if (audio3D != null)
            audio3D.Play();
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
       // AudioManager.instance.TocarSom(somAparecer);
    }
}
}


