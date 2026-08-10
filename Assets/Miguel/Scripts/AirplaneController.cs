using UnityEngine;
using UnityEngine;
using UnityEngine.Events;

public class AirplaneController : MonoBehaviour, IAirplaneble
{
    [SerializeField] public float velocidade = 8f;
    [SerializeField] private float rotacao = 40f;
    [SerializeField] private UnityEvent _turnOnFireManager;
    [SerializeField] private float _upVelocity = 0.1f;
    [SerializeField] private AudioClip somLeme;
    [SerializeField] private AudioClip somVirar;
    [SerializeField] private float tempoEntreSomVirar = 0.9f;
    private bool _motorLigadoSomTocado;
    
    private float timerVirar;
    private bool _active;
    [HideInInspector] public bool _InRange;
    private int _lever;
    void Start()
    {
        if (Input.GetButtonDown("Start") && !_active)
        {
            _active = true;

           if (!_motorLigadoSomTocado && somLeme != null)
           {
               AudioManager.instance.TocarSom(somLeme);
               _motorLigadoSomTocado = true;
           }

           if (_turnOnFireManager != null)
                _turnOnFireManager.Invoke();
        }
    }
    void Update()
    {

        if (_active && transform.position.y < 130 && _lever == 1) 
        {
            transform.Translate(Vector3.up * _upVelocity * Time.deltaTime);
        }
        else if (_active && transform.position.y > 90 && _lever == 2)
        {
            transform.Translate(Vector3.up * -_upVelocity * Time.deltaTime);
        }
        if (_active)
        {
            transform.Translate(Vector3.forward * velocidade * Time.deltaTime);
        }

        if (!_InRange)
            return;

        if (Input.GetButtonDown("Start"))
        {
            _active = true;

            if (somLeme != null)
                AudioManager.instance.TocarSom(somLeme);

            if (_turnOnFireManager != null)
                _turnOnFireManager.Invoke();
        }

        float horizontal = Input.GetAxis("Horizontal");

        if (horizontal == 0 || !_active)
            return;

           timerVirar -= Time.deltaTime;

        if (timerVirar <= 0f)
        {
            if (somVirar != null)
                AudioManager.instance.TocarSom(somVirar);

             timerVirar = tempoEntreSomVirar;
        }

        if (Input.GetAxis("Horizontal") < 0)
        {
            transform.Rotate(Vector3.up * -rotacao * Time.deltaTime);
        }
        else
        {
            transform.Rotate(Vector3.up * rotacao * Time.deltaTime);
        }
 
    }
    public void AirplaneYDirection(int lever)
    {
        _lever = lever;
    }
    public void InAirPlaneVerifier(bool x)
    {
        _InRange = x;
    }
}
