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
    [SerializeField] private float moveForce = 25f;
    [SerializeField] private float maxVelocity = 15f;

    [Header("Rotation")]
    [SerializeField] private float rotationForce = 12f;

    [Header("Offsets")]
    [SerializeField] private Vector3 holdOffset = new Vector3(-0.45f, -0.2f, 2f);

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] private AudioClip dropSound;

    [HideInInspector] public Rigidbody heldObject;
    private Camera cam;
    private Transform holdPoint;

    private Vector3 targetRotation;

    private void Awake()
    {
        cam = GetComponentInChildren<Camera>();

        holdPoint = new GameObject("Hold Point").transform;
        holdPoint.SetParent(transform);

        holdPoint.localPosition = holdOffset;
    }

    private void Update()
    {
        HandleInput();
        HandleScroll();
        ObjectSway();
    }

    private void FixedUpdate()
    {
        if (heldObject == null)
            return;

        MoveObject();
        RotateObject();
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

        if (heldObject != null && Input.GetKey(KeyCode.R))
        {
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

            targetRotation += new Vector3(mouseY, -mouseX, 0f) * rotationForce;
        }
    }

    private void TryPickup()
    {
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (!Physics.Raycast(ray, out RaycastHit hit, pickupDistance, pickupLayer))
            return;
        print("raycast");
        Rigidbody rb = hit.collider.attachedRigidbody;

        if (rb == null)
            return;

        heldObject = rb;

        if (crosshairAnimation != null)
            crosshairAnimation.HoldingItem();

        heldObject.useGravity = false;
        heldObject.linearDamping = 8f;
        heldObject.angularDamping = 8f;
        heldObject.interpolation = RigidbodyInterpolation.Interpolate;

        targetRotation = heldObject.rotation.eulerAngles;

        if (heldObject.TryGetComponent(out OutlineActive outline))
        {
            outline.enabled = false;
        }

        PlaySound(pickupSound);
    }

    private void MoveObject()
    {
        Vector3 direction = holdPoint.position - heldObject.position;

        heldObject.AddForce(direction * moveForce, ForceMode.Acceleration);

        if (heldObject.linearVelocity.magnitude > maxVelocity)
        {
            heldObject.linearVelocity =
                heldObject.linearVelocity.normalized * maxVelocity;
        }
    }

    private void RotateObject()
    {
        Quaternion targetRot = Quaternion.Euler(targetRotation);

        Quaternion delta = targetRot * Quaternion.Inverse(heldObject.rotation);

        delta.ToAngleAxis(out float angle, out Vector3 axis);

        if (angle > 180f)
            angle -= 360f;

        heldObject.angularVelocity =
            axis * angle * Mathf.Deg2Rad * rotationForce;
    }

    private void HandleScroll()
    {
        if (heldObject == null)
            return;

        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (Mathf.Abs(scroll) < 0.01f)
            return;

        holdDistance += scroll * 2f;

        holdDistance = Mathf.Clamp(holdDistance, 6f, 10f);

        holdOffset.z = holdDistance;
    }

    private void ObjectSway()
    {
        if (heldObject == null)
            return;

        Vector3 sway = new Vector3(
            Mathf.Sin(Time.time * 4f) * 0.03f,
            Mathf.Cos(Time.time * 3f) * 0.02f,
            0f
        );

        holdPoint.localPosition = holdOffset + sway;
    }

    public void Drop()
    {
        if (heldObject == null)
            return;

        if (crosshairAnimation != null)
            crosshairAnimation.ReleaseItem();

        heldObject.interpolation = RigidbodyInterpolation.None;
        heldObject.useGravity = true;
        heldObject.linearDamping = 0f;
        heldObject.angularDamping = 0.05f;

        if (heldObject.TryGetComponent(out OutlineActive outline))
        {
            outline.enabled = false;
        }

        PlaySound(dropSound);

        heldObject = null;
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource == null || clip == null)
            return;

        audioSource.PlayOneShot(clip);
    }

    public void ClearHeld()
    {
        heldObject = null;

        if (crosshairAnimation != null)
            crosshairAnimation.ReleaseItem();
    }
}