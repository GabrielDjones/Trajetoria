
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;
    public Transform holdPoint;

    [Header("Interaction Settings")]
    public float interactionDistance = 4f;
    public LayerMask interactionLayers = ~0;

    [Header("Rotation Settings")]
    public float mouseSensitivity = 1f;

    [Header("Throw Settings")]
    public float minThrowForce = 3f;
    public float maxThrowForce = 15f;
    public float chargeTime = 2f;

    private ControlableOBJ currentObject;
    private Iinteractable currentInteractable;

    private float chargeTimer;
    private bool isCharging;

    private void Update()
    {
        // Botão direito: pegar ou soltar
        if (Input.GetMouseButtonDown(1))
        {
            if (currentObject != null)
            {
                DropObject();
            }
            else
            {
                TryPickObject();
            }
        }

        // Atualiza o outline somente quando não segura objetos
        if (currentObject == null)
        {
            DetectObject();
            return;
        }

        HandleRotation();
        HandleThrow();
    }
    private void DetectObject()
    {
        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance,
            interactionLayers))
        {
            ControlableOBJ detected =
                hit.collider.GetComponentInParent<ControlableOBJ>();

            if (detected != null)
            {
                if (!ReferenceEquals(currentInteractable, detected))
                {
                    ClearOutline();

                    currentInteractable = detected;
                    currentInteractable.ShowOutline();
                }

                return;
            }
        }

        ClearOutline();
    }
    private void TryPickObject()
    {
        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance,
            interactionLayers))
        {
            ControlableOBJ detected =
                hit.collider.GetComponentInParent<ControlableOBJ>();

            if (detected != null && !detected.IsHeld)
            {
                PickUpObject(detected);
            }
        }
    }
    private void PickUpObject(ControlableOBJ obj)
    {
        if (obj == null || holdPoint == null)
            return;

        currentObject = obj;

        ClearOutline();

        currentObject.PickUp(holdPoint);

        Debug.Log("Objeto pego: " + obj.name);
    }

    private void HandleRotation()
    {
        // BOTÃO DO MEIO PARA GIRAR
        if (Input.GetMouseButton(2))
        {
            Vector2 mouseInput = new Vector2(
                Input.GetAxis("Mouse X"),
                Input.GetAxis("Mouse Y")
            ) * mouseSensitivity;

            currentObject.RotateObject(mouseInput);
        }
        else
        {
            currentObject.StopRotation();
        }
    }

    private void HandleThrow()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isCharging = true;
            chargeTimer = 0f;
        }

        if (isCharging && Input.GetMouseButton(0))
        {
            chargeTimer += Time.deltaTime;
            chargeTimer = Mathf.Min(chargeTimer, chargeTime);
        }

        if (isCharging && Input.GetMouseButtonUp(0))
        {
            float percentage = chargeTime > 0f
                ? chargeTimer / chargeTime
                : 1f;

            float force = Mathf.Lerp(
                minThrowForce,
                maxThrowForce,
                percentage
            );

            ThrowObject(force);

            isCharging = false;
        }
    }

    private void ThrowObject(float force)
    {
        if (currentObject == null)
            return;

        Vector3 direction = playerCamera.transform.forward;

        currentObject.Throw(direction, force);

        currentObject = null;
    }

    private void DropObject()
    {
        if (currentObject == null)
            return;

        currentObject.Drop();

        currentObject = null;
        isCharging = false;

        Debug.Log("Objeto solto!");
    }

    private void ClearOutline()
    {
        if (currentInteractable != null)
        {
            currentInteractable.HideOutline();
            currentInteractable = null;
        }
    }

    private void OnDisable()
    {
        ClearOutline();

        if (currentObject != null)
        {
            currentObject.Drop();
            currentObject = null;
        }
    }
}
