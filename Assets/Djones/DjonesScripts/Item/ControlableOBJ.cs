using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ControlableOBJ : MonoBehaviour, IControllable
{
    [Header("Follow Settings")]
    public float followForce = 150f;
    public float followDrag = 2f;

    [Header("Peso do Objeto")]
    public float weightMultiplier = 1.3f;

    [Header("Impact Settings")]
    public bool canBreak;
    public float maxResistance = 100f;
    public float breakThreshold = 15f;
    public GameObject breakParticlePrefab;
    [SerializeField] float impactScale = 0.3f;

    [HideInInspector] public bool IsHeld => isHeldLocal;

    private float currentResistance;
    private Rigidbody rb;
    private Transform holdPoint;
    private bool isHeldLocal = false;
    private bool isBroken = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        currentResistance = maxResistance;
    }

    void FixedUpdate()
    {
        if (isHeldLocal && holdPoint != null)
        {
            Vector3 toTarget = holdPoint.position - rb.position;
            float distance = toTarget.magnitude;
            Vector3 dir = distance > 0f ? toTarget / distance : Vector3.zero;

            Vector3 currentVel = rb.linearVelocity;
            float mass = Mathf.Max(0.0001f, rb.mass);

            float responsiveness = 1f / (1f + weightMultiplier);
            float followSpeed = (followForce * responsiveness) / (1f + mass * 0.1f);
            float distanceScale = Mathf.Min(distance, 1f);

            Vector3 targetVel = dir * followSpeed * distanceScale;
            float lerpFactor = Mathf.Clamp01(6f * responsiveness * Time.fixedDeltaTime);

            Vector3 newVel = Vector3.Lerp(currentVel, targetVel, lerpFactor);

            rb.linearVelocity = newVel;
            rb.linearDamping = followDrag;

            rb.angularVelocity = Vector3.Lerp(
                rb.angularVelocity,
                Vector3.zero,
                Mathf.Clamp01(2f * Time.fixedDeltaTime)
            );
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        float impact = collision.relativeVelocity.magnitude * impactScale;

        if (!canBreak) return;

        if (impact >= breakThreshold)
        {
            currentResistance -= impact;

            if (currentResistance <= 0f)
                BreakObject();
        }
    }

    void BreakObject()
    {
        if (isBroken) return;
        isBroken = true;

        if (breakParticlePrefab != null)
        {
            GameObject particle = Instantiate(
                breakParticlePrefab,
                transform.position,
                Quaternion.identity
            );

            Destroy(particle, 1f);
        }

        Destroy(gameObject);
    }

    public void PickUp(Transform newHoldPoint)
    {
        holdPoint = newHoldPoint;

        isHeldLocal = true;

        rb.useGravity = true;
        rb.isKinematic = false;
        rb.linearDamping = followDrag;

    }

    public void Drop()
    {
        isHeldLocal = false;
        holdPoint = null;


        rb.linearDamping = 0f;
    }
}