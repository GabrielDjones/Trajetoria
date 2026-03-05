using UnityEngine;


public class PlayerControlOBJs : MonoBehaviour
{
    [Header("Pickup Settings")]
    public Transform holdPoint;
    public Transform pontaDaVarinha;
    public LayerMask pickupMask;
    public float pickUpRange = 3f;

    [Header("Line Settings")]
    public Transform lineStartPoint;

    [Header("Effect Settings")]
    public GameObject effectObject;
    public float scaleSpeed = 5f;

    private IControllable held;
    private Transform cameraTrans;
    private Vector3 targetScale = Vector3.zero;

    void Start()
    {
        if (effectObject != null)
            effectObject.transform.localScale = Vector3.zero;


            cameraTrans = GetComponentInChildren<Camera>().transform;
    }

    void Update()
    {


        if (Input.GetMouseButton(0))
        {
            if (held == null)
                TryPickUp();
        }

        if (Input.GetMouseButtonUp(0))
        {
            TryDrop();
        }

        // Verifica se o objeto segurado foi destru�do
        if (held != null)
        {
            MonoBehaviour mb = held as MonoBehaviour;
            if (mb == null || mb.gameObject == null)
                held = null;
        }

        // Define o alvo da escala com base em estar segurando algo
        targetScale = held != null ? new Vector3(0.08f, 0.08f, 0.016f) : Vector3.zero;

        if (effectObject != null)
        {
            effectObject.transform.localScale = Vector3.Lerp(effectObject.transform.localScale, targetScale, Time.deltaTime * scaleSpeed);
            effectObject.SetActive(effectObject.transform.localScale.magnitude > 0.01f);
        }
    }

    private void TryPickUp()
    {
        if (held != null) return;

        Ray ray = new Ray(cameraTrans.position, cameraTrans.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, pickUpRange, pickupMask, QueryTriggerInteraction.Ignore))
        {
            if (((1 << hit.collider.gameObject.layer) & pickupMask) != 0)
            {
                if (hit.collider.TryGetComponent<IControllable>(out var controllable))
                {
                    controllable.RequestPickUp(holdPoint);
                }
            }
        }
    }

    private void TryDrop()
    {
        if (held == null) return;

        MonoBehaviour mb = held as MonoBehaviour;
        if (mb == null || mb.gameObject == null)
        {
            held = null;
            return;
        }

        held.Drop();
        held = null;
           
  
    }


    public void ClearHeld()
    {
        held = null;
    }
}