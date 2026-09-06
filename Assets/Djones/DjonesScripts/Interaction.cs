using UnityEngine;

public class Interaction : MonoBehaviour
{
    [SerializeField] private float _interactionRange = 3f;

    private Camera MainCamera;
    private Iinteractable Target;

    void Start()
    {
        MainCamera = Camera.main;
    }

    void Update()
    {
        if (Physics.Raycast(
            MainCamera.transform.position,
            MainCamera.transform.forward,
            out RaycastHit hit,
            _interactionRange))
        {
            if (hit.collider.TryGetComponent(out Iinteractable interactable))
            {
                if (Target != interactable)
                {
                    Target?.HideOutline();

                    Target = interactable;
                    Target.ShowOutline();
                }

                if (Input.GetButtonDown("Interact"))
                {
                    Target.Interact();
                }

                return;
            }
        }

        Target?.HideOutline();
        Target = null;
    }
}