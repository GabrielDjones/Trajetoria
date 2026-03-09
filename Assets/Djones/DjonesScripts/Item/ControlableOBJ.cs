using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ControlableOBJ : MonoBehaviour, IControllable
{
    [Header("Follow Settings")]
    public float followForce = 150f;
    public float followDrag = 2f;

    [Header("Peso do Objeto")]
    public float weightMultiplier = 1.3f;

    [Header("Line Renderer")]
    public Material mat;
    private Color color;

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

    private LineRenderer lineRenderer;
    private Transform lineStartPoint;
    private bool hasLine = false;

    private float lineProgress = 0f;
    public float lineAppearSpeed = 3f;
    private bool isBroken = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        currentResistance = maxResistance;
    }

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();

        if (lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
            lineRenderer.material = mat;
            lineRenderer.startWidth = 0.01f;
            lineRenderer.endWidth = 0.09f;
            lineRenderer.startColor = color;
            lineRenderer.endColor = color;
            lineRenderer.enabled = false;
        }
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

    void LateUpdate()
    {
        if (holdPoint != null && lineStartPoint != null && hasLine)
            lineProgress = Mathf.MoveTowards(lineProgress, 1f, Time.deltaTime * lineAppearSpeed);
        else
            lineProgress = Mathf.MoveTowards(lineProgress, 0f, Time.deltaTime * lineAppearSpeed);

        if (lineProgress > 0f)
        {
            lineRenderer.enabled = true;
            UpdateLineBezier(lineProgress);
        }
        else
        {
            lineRenderer.enabled = false;
        }
    }

    private void UpdateLineBezier(float progress)
    {
        const int resolution = 20;
        lineRenderer.positionCount = resolution;

        Vector3 p0 = lineStartPoint != null ? lineStartPoint.position : transform.position;
        Vector3 p1 = holdPoint != null ? holdPoint.position : transform.position;
        Vector3 p2 = transform.position;

        for (int i = 0; i < resolution; i++)
        {
            float t = i / (resolution - 1f);
            t *= progress;

            Vector3 point =
                Mathf.Pow(1 - t, 2) * p0 +
                2 * (1 - t) * t * p1 +
                Mathf.Pow(t, 2) * p2;

            lineRenderer.SetPosition(i, point);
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

    public void PickUp(Transform newHoldPoint, Transform newLineStart)
    {
        holdPoint = newHoldPoint;
        lineStartPoint = newLineStart;

        isHeldLocal = true;
        hasLine = true;

        rb.useGravity = true;
        rb.isKinematic = false;
        rb.linearDamping = followDrag;
    }

    public void Drop()
    {
        isHeldLocal = false;
        holdPoint = null;
        hasLine = false;

        rb.linearDamping = 0f;
    }
}