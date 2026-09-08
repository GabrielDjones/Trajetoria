using UnityEngine;

public class PlayerControlOBJs : MonoBehaviour
{
    [Header("Pickup")]
    [SerializeField] private float pickupDistance = 4f;
    [SerializeField] private LayerMask pickupLayer;

    [Header("Crosshair")]
    [SerializeField] private CrosshairAnimation crosshairAnimation;

    [Header("Hold")]
    [SerializeField] private float holdDistance = 2f;
    [SerializeField] private Vector3 holdOffset = new Vector3(-0.45f, -0.2f, 2f);
    [SerializeField] private Vector3 holdRotation = Vector3.zero;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] private AudioClip dropSound;

    [HideInInspector] public Rigidbody heldObject;

    private Camera cam;
    private Transform holdPoint;

    // Guarda apenas o pai original
    private Transform originalParent;

    private void Awake()
    {
        cam = GetComponentInChildren<Camera>();

        holdPoint = new GameObject("Hold Point").transform;
        holdPoint.SetParent(transform);

        holdPoint.localPosition = holdOffset;
        holdPoint.localRotation = Quaternion.Euler(holdRotation);
    }

    private void Update()
    {
        HandleInput();
        HandleScroll();
    }

    private void HandleInput()
    {
        if (Input.GetMouseButtonDown(1))
        {
            if (heldObject == null)
            {
                TryPickup();
            }
            else
            {
                Drop();
            }
        }
    }

    private void TryPickup()
    {
        Ray ray = cam.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (!Physics.Raycast(
            ray,
            out RaycastHit hit,
            pickupDistance,
            pickupLayer))
        {
            return;
        }

        Rigidbody rb = hit.collider.attachedRigidbody;

        if (rb == null)
            return;

        heldObject = rb;

        // Guarda o pai original
        originalParent = heldObject.transform.parent;

        if (crosshairAnimation != null)
            crosshairAnimation.HoldingItem();

        // Desativa física
        heldObject.isKinematic = true;
        heldObject.useGravity = false;

        // Coloca na mão
        heldObject.transform.SetParent(holdPoint, false);

        heldObject.transform.localPosition = Vector3.zero;
        heldObject.transform.localRotation = Quaternion.identity;

        // Remove outline
        if (heldObject.TryGetComponent(out OutlineActive outline))
        {
            outline.enabled = false;
        }

        PlaySound(pickupSound);
    }

    public void Drop()
    {
        if (heldObject == null)
            return;

        if (crosshairAnimation != null)
            crosshairAnimation.ReleaseItem();

        // Guarda a posição atual ANTES de trocar o pai
        Vector3 worldPosition = heldObject.transform.position;
        Quaternion worldRotation = heldObject.transform.rotation;

        // Volta para o pai original
        heldObject.transform.SetParent(originalParent, true);

        // Mantém exatamente a posição onde foi solto
        heldObject.transform.position = worldPosition;
        heldObject.transform.rotation = worldRotation;

        // Reativa física
        heldObject.isKinematic = false;
        heldObject.useGravity = true;

        PlaySound(dropSound);

        heldObject = null;
        originalParent = null;
    }

    private void HandleScroll()
    {
        if (heldObject == null)
            return;

        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (Mathf.Abs(scroll) < 0.01f)
            return;

        holdDistance += scroll * 2f;

        holdDistance = Mathf.Clamp(
            holdDistance,
            1f,
            6f
        );

        holdOffset.z = holdDistance;

        holdPoint.localPosition = holdOffset;
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource == null || clip == null)
            return;

        audioSource.PlayOneShot(clip);
    }

    public void ClearHeld()
    {
        if (heldObject != null)
        {
            // Mantém a posição atual
            Vector3 worldPosition = heldObject.transform.position;
            Quaternion worldRotation = heldObject.transform.rotation;

            // Volta para o pai original
            heldObject.transform.SetParent(originalParent, true);

            // Mantém onde estava
            heldObject.transform.position = worldPosition;
            heldObject.transform.rotation = worldRotation;

            heldObject.isKinematic = false;
            heldObject.useGravity = true;
        }

        heldObject = null;
        originalParent = null;

        if (crosshairAnimation != null)
            crosshairAnimation.ReleaseItem();
    }
}