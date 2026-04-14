using UnityEngine;

public class Interactor : MonoBehaviour
{
    public float distanciaInteracao = 2f;

    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, distanciaInteracao))
        {
            if(!hit.collider.TryGetComponent(out IInteractable _obj))
                return;
            if (Input.GetMouseButtonDown(0))
            {
                _obj.Active();
            }

        }
    }
}
