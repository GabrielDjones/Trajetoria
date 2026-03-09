using UnityEngine;

public class DirigivelController : MonoBehaviour
{
    public float velocidade = 8f;
    public float velocidadeSubida = 4f;
    public float rotacao = 40f;

    void Update()
    {
        if (Input.GetKey(KeyCode.I))
        {
            transform.Translate(Vector3.forward * velocidade * Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.K))
        {
            transform.Translate(Vector3.back * velocidade * Time.deltaTime);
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
    }
}