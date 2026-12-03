using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ControlableOBJ : MonoBehaviour, IControllable, Iinteractable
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


    private Outline _Outline;
    private Rigidbody rb;
    private Transform holdPoint;
    private bool isHeldLocal = false;


    private void Start()
    {
        _Outline = GetComponent<Outline>();
        _Outline.enabled = false;
    }
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (isHeldLocal && holdPoint != null)
        {
            _Outline.enabled = false;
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

            rb.angularVelocity = Vector3.Lerp( rb.angularVelocity, Vector3.zero,  Mathf.Clamp01(2f * Time.fixedDeltaTime));
        }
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

    public void Interact()
    {
        throw new System.NotImplementedException();
    }

    public void ShowOutline()
    {
        if (isHeldLocal && holdPoint != null)
        {
            _Outline.enabled = false;
        }
        else
        {
            _Outline.enabled = true;
        }
    }

    public void HideOutline()
    {
        if (_Outline != null)
        {
            _Outline.enabled = false;
        }
    }
}