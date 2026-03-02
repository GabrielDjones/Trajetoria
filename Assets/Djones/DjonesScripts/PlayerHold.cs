using UnityEngine;

public class PlayerHold : MonoBehaviour, IStatusPlayer
{
    [SerializeField] private float _interactionDistance = 25;
    private Camera _cam;
    private IInteractable _interactable;
    [SerializeField] private Transform _holdTransform;


    public Transform holdPosition => _holdTransform;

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

            if (Physics.Raycast(ray, out hit, _interactionDistance)) 
            {
                if (!hit.collider.TryGetComponent(out _interactable))
                    return;

                _interactable.Holding();
            }

        }
        else if (Input.GetButtonUp("Fire1") && _interactable != null)
        {
            _interactable.StopHolding();
           _interactable = null;
        }

    }
}
