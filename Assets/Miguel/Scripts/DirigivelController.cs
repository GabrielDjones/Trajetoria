using UnityEngine;

public class DirigivelController : MonoBehaviour
{
    [SerializeField] private float velocidade = 8f;
    [SerializeField] private float rotacao = 40f;
    private bool _active;
    private bool _InRange;
    private float _horizontal;
    void Update()
    {
        if (!_InRange)
            return;

        if(Input.GetAxis("Horizontal") < 0)
        {
            transform.Rotate(Vector3.up * -rotacao * Time.deltaTime);
        }
        else
        {
            transform.Rotate(Vector3.up * rotacao * Time.deltaTime);
        }

        if( Input.GetButtonDown("Start"))
        {
            _active = true;
        }

        if(! _active)
          return;

            transform.Translate(Vector3.forward * velocidade * Time.deltaTime);
        
    }

    public void AirplaneController(bool x)
    {
        _InRange = x;
    }
}
/*    if (Input.GetKey(KeyCode.I))
    {
        transform.Translate(Vector3.forward * velocidade * Time.deltaTime);
    }

    if (Input.GetKey(KeyCode.U))
    {
        transform.Translate(Vector3.up * velocidadeSubida * Time.deltaTime);
    }

    if (Input.GetKey(KeyCode.J))
    {
        transform.Translate(Vector3.down * velocidadeSubida * Time.deltaTime);
    }

    if (Input.GetKey(KeyCode.H))
    {
        transform.Rotate(Vector3.up * -rotacao * Time.deltaTime);
    }

    if (Input.GetKey(KeyCode.L))
    {
        transform.Rotate(Vector3.up * rotacao * Time.deltaTime);
    }
*/