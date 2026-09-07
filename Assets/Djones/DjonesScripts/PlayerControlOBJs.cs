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

    private void Awake()
    {
        cam = GetComponentInChildren<Camera>();

        // Cria o ponto onde o objeto ficará preso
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
            print("apertou o botão");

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

        print("raycast");

        Rigidbody rb = hit.collider.attachedRigidbody;

        if (rb == null)
            return;

        heldObject = rb;

        // Crosshair
        if (crosshairAnimation != null)
            crosshairAnimation.HoldingItem();

        // Desativa física
        heldObject.isKinematic = true;
        heldObject.useGravity = false;

        // Coloca o objeto na mão
        heldObject.transform.SetParent(holdPoint);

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

        // Remove da mão
        heldObject.transform.SetParent(null);

        // Reativa física
        heldObject.isKinematic = false;
        heldObject.useGravity = true;

        PlaySound(dropSound);

        heldObject = null;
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
            heldObject.transform.SetParent(null);
            heldObject.isKinematic = false;
            heldObject.useGravity = true;
        }

        heldObject = null;

        if (crosshairAnimation != null)
            crosshairAnimation.ReleaseItem();
    }
}