using UnityEngine;

public class PlayerHold : MonoBehaviour
{
    [SerializeField] private float _InteractionDistance = 25;
    private Camera _cam;
    private IInteractable _interactable;

    private void Start()
    {
        _cam = Camera.main;  
    }
    void Update()
    {
        
    }
    private void LateUpdate()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            Ray ray = new Ray(_cam.transform.position, _cam.transform.forward);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, _InteractionDistance)) 
            {
                if (!hit.collider.TryGetComponent(out _interactable))
                    return;
                _interactable.Holding();
            
            }

        }
        else if (Input.GetButtonUp("Fire1"))

    }
}
