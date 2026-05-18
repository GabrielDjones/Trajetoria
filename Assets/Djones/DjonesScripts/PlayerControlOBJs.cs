using UnityEngine;

public class PlayerControlOBJs : MonoBehaviour
{
    [Header("Pickup")]
    [SerializeField] private Transform holdPoint;
    [SerializeField] private Transform pontaDaVarinha;
    [SerializeField] private LayerMask pickupMask;
    [SerializeField] private float pickUpRange = 3f;

    [Header("Line")]
    [SerializeField] private Transform lineStartPoint;

    [Header("Audio")]
    [SerializeField] private AudioClip somSoltar;
    [SerializeField] private AudioClip[] sonsPegar;

    [Header("Effect")]
    [SerializeField] private GameObject effectObject;
    [SerializeField] private float scaleSpeed = 5f;
    [SerializeField] private Vector3 activeScale = new Vector3(0.08f, 0.08f, 0.016f);

    private IControllable held;
    private Camera cam;

    private void Awake()
    {
        cam = GetComponentInChildren<Camera>();

        if (effectObject != null)
        {
            effectObject.transform.localScale = Vector3.zero;
            effectObject.SetActive(false);
        }
    }

    private void Update()
    {
        HandleInput();
        ValidateHeldObject();
        UpdateEffect();
    }

    private void HandleInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (held == null)
                TryPickUp();
        }

        if (Input.GetMouseButtonUp(0))
        {
            TryDrop();
        }
    }

    private void TryPickUp()
    {
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, pickUpRange, pickupMask, QueryTriggerInteraction.Ignore))
            return;

        if (!hit.collider.TryGetComponent(out IControllable controllable))
            return;

        held = controllable;

        PlayPickupSound();

        if (held is ControlableOBJ obj)
        {
            obj.PickUp(holdPoint);
        }
    }

    private void TryDrop()
    {
        if (held == null)
            return;

        PlayDropSound();

        held.Drop();
        held = null;
    }

    private void ValidateHeldObject()
    {
        if (held is not MonoBehaviour mb || mb == null)
        {
            held = null;
        }
    }

    private void UpdateEffect()
    {
        if (effectObject == null)
            return;

        Vector3 targetScale = held != null ? activeScale : Vector3.zero;

        effectObject.transform.localScale = Vector3.Lerp(
            effectObject.transform.localScale,
            targetScale,
            Time.deltaTime * scaleSpeed
        );

        bool shouldBeActive = effectObject.transform.localScale.magnitude > 0.01f;

        if (effectObject.activeSelf != shouldBeActive)
        {
            effectObject.SetActive(shouldBeActive);
        }
    }

    private void PlayPickupSound()
    {
        if (AudioManager.instance == null)
            return;

        if (sonsPegar == null || sonsPegar.Length == 0)
            return;

        AudioClip clip = sonsPegar[Random.Range(0, sonsPegar.Length)];

        AudioManager.instance.TocarSom(clip);
    }

    private void PlayDropSound()
    {
        if (AudioManager.instance == null || somSoltar == null)
            return;

        AudioManager.instance.TocarSom(somSoltar);
    }

    public void ClearHeld()
    {
        held = null;
    }
}