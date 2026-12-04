
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ControlableOBJ : MonoBehaviour, IControllable, Iinteractable
{
    [Header("Follow Settings")]
    public float followStrength = 100f;
    public float followDamping = 8f;
    public float maxFollowAcceleration = 80f;

    [Header("Weight")]
    public float weightMultiplier = 1.3f;

    [Header("Throw Settings")]
    public float minThrowForce = 3f;
    public float maxThrowForce = 8f;

    [Header("Impact Settings")]
    public bool canBreak;
    public float maxResistance = 100f;
    public float breakThreshold = 15f;
    public GameObject breakParticlePrefab;

    [Header("Mouse Rotation")]
    [SerializeField] private float rotationSpeed = 5f;

    private bool isRotating;
    private float mouseRotationX;
    private float mouseRotationY;

    [HideInInspector]
    public bool IsHeld => isHeldLocal;

    private Rigidbody rb;
    private Outline outline;

    private Transform holdPoint;

    private bool isHeldLocal;
    private bool isStoredInAircraft;

    private AirplaneController airplaneCarrier;
    private AircraftCargoZone currentZone;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        outline = GetComponentInChildren<Outline>(true);

        airplaneCarrier =
            GetComponentInParent<AirplaneController>();

        if (airplaneCarrier != null)
        {
            isStoredInAircraft = true;

            rb.isKinematic = true;
            rb.useGravity = false;
        }

        if (outline != null)
            outline.enabled = false;
    }
    private void Update()
    {
        if (!isHeldLocal || !isRotating)
            return;

        mouseRotationX += Input.GetAxis("Mouse X") * rotationSpeed;
        mouseRotationY -= Input.GetAxis("Mouse Y") * rotationSpeed;
    }
    private void FixedUpdate()
    {
        if (!isHeldLocal || holdPoint == null)
            return;

        FollowHoldPoint();
        if (isRotating)
        {
            Quaternion rotation = Quaternion.Euler(
                mouseRotationY,
                mouseRotationX,
                0f
            );

            rb.MoveRotation(rotation);
        }
    }

    private void FollowHoldPoint()
    {
        Vector3 difference =
            holdPoint.position - rb.position;

        Vector3 acceleration =
            difference * (followStrength / (1f + weightMultiplier))
            - rb.linearVelocity * followDamping;

        acceleration = Vector3.ClampMagnitude(
            acceleration,
            maxFollowAcceleration
        );

        rb.AddForce(acceleration, ForceMode.Acceleration);
    }

    public void RotateObject(Vector2 rotation)
    {
        if (!isHeldLocal)
            return;

        mouseRotationX += rotation.x * rotationSpeed;
        mouseRotationY -= rotation.y * rotationSpeed;
    }
    public void PickUp(Transform newHoldPoint)
    {
        if (newHoldPoint == null || isHeldLocal)
            return;

        Vector3 inheritedVelocity = Vector3.zero;

        if (isStoredInAircraft && airplaneCarrier != null)
        {
            inheritedVelocity =
                airplaneCarrier.GetPointVelocity(transform.position);
        }

        transform.SetParent(null, true);

        isStoredInAircraft = false;
        isHeldLocal = true;

        holdPoint = newHoldPoint;

        rb.isKinematic = false;
        rb.useGravity = true;

        rb.linearVelocity = inheritedVelocity;
        rb.angularVelocity = Vector3.zero;

        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;

        rb.interpolation = RigidbodyInterpolation.Interpolate;

        rb.linearDamping = 2f;
        rb.angularDamping = 2f;
    }
    public void Drop()
    {
        if (!isHeldLocal)
            return;

        isHeldLocal = false;
        holdPoint = null;

        // Verifica se está dentro da área de carga.
        AircraftCargoZone[] zones =
            FindObjectsByType<AircraftCargoZone>(
                FindObjectsSortMode.None
            );

        foreach (AircraftCargoZone zone in zones)
        {
            if (zone.TryStore(this))
                return;
        }

        isStoredInAircraft = false;

        rb.isKinematic = false;
        rb.useGravity = true;

        rb.linearDamping = 0f;
        rb.angularDamping = 0.05f;

        rb.WakeUp();
    }
    public void StartRotation()
    {
        if (!isHeldLocal)
            return;

        isRotating = true;
    }

    public void StopRotation()
    {
        isRotating = false;
    }

    public void StoreInsideAircraft(Transform aircraftTransform)
    {
        if (aircraftTransform == null)
            return;

        isHeldLocal = false;
        isStoredInAircraft = true;
        holdPoint = null;

        rb.isKinematic = true;
        rb.useGravity = false;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        transform.SetParent(aircraftTransform, true);

        rb.Sleep();

        if (outline != null)
            outline.enabled = false;
    }

    private void ActivatePhysics()
    {
        isStoredInAircraft = false;

        rb.isKinematic = false;
        rb.useGravity = true;

        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;

        rb.interpolation =
            RigidbodyInterpolation.Interpolate;

        rb.linearDamping = 0f;
        rb.angularDamping = 0.05f;
    }



    public void Throw(Vector3 direction, float charge)
    {
        if (!isHeldLocal)
            return;

        Drop();

        if (isStoredInAircraft)
        {
            transform.SetParent(null, true);
            ActivatePhysics();
            airplaneCarrier = null;
        }

        float force = Mathf.Lerp(
            minThrowForce,
            maxThrowForce,
            Mathf.Clamp01(charge)
        );

        rb.AddForce(
            direction.normalized * force,
            ForceMode.VelocityChange
        );
    }

    public void ShowOutline()
    {
        if (!isHeldLocal && outline != null)
            outline.enabled = true;
    }

    public void HideOutline()
    {
        if (outline != null)
            outline.enabled = false;
    }

    public void Interact()
    {
        Debug.Log("Objeto interagido: " + name);
    }


    public void ApplyImpact(float impact)
    {
        if (!canBreak)
            return;

        maxResistance -= impact;

        if (impact >= breakThreshold || maxResistance <= 0f)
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
    }
}
