
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ControlableOBJ : MonoBehaviour, IControllable, Iinteractable
{
    [Header("Follow Settings")]
    public float followForce = 150f;
    public float followDrag = 2f;
    public float maxFollowSpeed = 8f;

    [Header("Weight Settings")]
    public float weightMultiplier = 1.3f;

    [Header("Rotation Settings")]
    public float rotationSensitivity = 3f;
    public float rotationSpeed = 12f;

    [Header("Impact Settings")]
    public bool canBreak;
    public float maxResistance = 100f;
    public float breakThreshold = 15f;
    public GameObject breakParticlePrefab;
    [SerializeField] private float impactScale = 0.3f;

    [HideInInspector]
    public bool IsHeld => isHeldLocal;

    private Rigidbody rb;
    private Outline outline;
    private Transform holdPoint;

    private bool isHeldLocal;
    private bool isRotating;

    private Quaternion targetRotation;
    private float currentResistance;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        outline = GetComponent<Outline>();

        currentResistance = maxResistance;
        targetRotation = rb.rotation;
    }

    private void Start()
    {
        if (outline != null)
            outline.enabled = false;
    }

    private void FixedUpdate()
    {
        if (!isHeldLocal || holdPoint == null)
            return;

        FollowTarget();

        if (isRotating)
        {
            rb.MoveRotation(
                Quaternion.Slerp(
                    rb.rotation,
                    targetRotation,
                    rotationSpeed * Time.fixedDeltaTime
                )
            );
        }
    }


    private void FollowTarget()
    {
        if (holdPoint == null || rb == null)
            return;

        Vector3 direction = holdPoint.position - rb.position;

        float weight = Mathf.Max(0.1f, weightMultiplier);

        float strength = followForce / weight;

        Vector3 springForce = direction * strength;

        Vector3 dampingForce = -rb.linearVelocity * followDrag;

        Vector3 finalForce = springForce + dampingForce;

        finalForce = Vector3.ClampMagnitude(finalForce, 1000f);

        rb.AddForce(finalForce, ForceMode.Acceleration);
    }


    public void PickUp(Transform newHoldPoint)
    {
        if (newHoldPoint == null)
        {
            Debug.LogError("HoldPoint não foi atribuído!");
            return;
        }

        if (isHeldLocal)
            return;

        holdPoint = newHoldPoint;
        isHeldLocal = true;

        rb.isKinematic = false;
        rb.useGravity = true;

        rb.linearDamping = followDrag;
        rb.angularDamping = 2f;

        targetRotation = rb.rotation;

        HideOutline();

        Debug.Log("Objeto começou a ser carregado: " + gameObject.name);
    }
    public void Drop()
    {
        if (!isHeldLocal)
            return;

        isHeldLocal = false;
        isRotating = false;

        holdPoint = null;

        rb.linearDamping = 0f;
    }

    public void RotateObject(Vector2 mouseInput)
    {
        if (!isHeldLocal)
            return;

        isRotating = true;

        float rotationX = -mouseInput.y * rotationSensitivity;
        float rotationY = mouseInput.x * rotationSensitivity;

        Quaternion deltaRotation = Quaternion.Euler(
            rotationX,
            rotationY,
            0f
        );

        targetRotation = deltaRotation * targetRotation;
    }

    public void StopRotation()
    {
        isRotating = false;
    }

    public void Throw(Vector3 direction, float force)
    {
        if (!isHeldLocal)
            return;

        Drop();

        rb.AddForce(
            direction.normalized * force,
            ForceMode.Impulse
        );
    }

    public void ApplyImpact(float impact)
    {
        if (!canBreak || impact < breakThreshold)
            return;

        currentResistance -= impact * impactScale;

        currentResistance = Mathf.Max(0f, currentResistance);

        Debug.Log(
            $"{gameObject.name} | Resistência: {currentResistance}"
        );

        if (currentResistance <= 0f)
            BreakObject();
    }

    private void BreakObject()
    {
        if (breakParticlePrefab != null)
        {
            Instantiate(
                breakParticlePrefab,
                transform.position,
                Quaternion.identity
            );
        }

        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        float impact =
            collision.relativeVelocity.magnitude * rb.mass;

        ApplyImpact(impact);
    }

    public void Interact()
    {
       
    }

    public void ShowOutline()
    {
        if (outline != null && !isHeldLocal)
            outline.enabled = true;
    }

    public void HideOutline()
    {
        if (outline != null)
            outline.enabled = false;
    }

    private void OnDisable()
    {
        if (outline != null)
            outline.enabled = false;
    }
}
