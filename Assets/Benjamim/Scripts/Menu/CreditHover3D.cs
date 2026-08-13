using TMPro;
using UnityEngine;

public class CreditHover3D : MonoBehaviour
{
    [SerializeField] private string role;
    [SerializeField] private CreditsManager manager;

    private Camera cam;
    private bool isHovering;

    private void Start()
    {
        cam = Camera.main;
    }

    private void Update()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.transform == transform)
            {
                if (!isHovering)
                {
                    isHovering = true;
                    manager.ShowRole(role);
                }

                return;
            }
        }

        if (isHovering)
        {
            isHovering = false;
            manager.HideRole();
        }
    }
}