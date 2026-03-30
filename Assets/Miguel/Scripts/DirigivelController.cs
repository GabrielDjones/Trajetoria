using UnityEngine;

public class DirigivelController : MonoBehaviour, IAirplaneble
{
    [SerializeField] private float velocidade = 8f;
    [SerializeField] private float rotacao = 40f;
    private float _upVelocity = 0.4f;
    private bool _active;
    private bool _started;
    private bool _InRange;
  
    void Update()
    {

        if (_active && transform.position.y < 8) 
        {
            transform.Translate(Vector3.up * _upVelocity * Time.deltaTime);
            _upVelocity = 0.4f;
            Debug.Log("subindo");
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
        }

        if (Input.GetAxis("Horizontal") == 0 ||  !_active)    
            return;

        if (Input.GetAxis("Horizontal") < 0)
        {
            transform.Rotate(Vector3.up * -rotacao * Time.deltaTime);
        }
        else
        {
            transform.Rotate(Vector3.up * rotacao * Time.deltaTime);
        }
 
    }

    public void AirplaneController(bool x)
    {
        _InRange = x;
    }
}
