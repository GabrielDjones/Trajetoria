
using UnityEngine;
using UnityEngine.Events;

public enum PressionedButton
{
    none,
    up,
    down,
}

public class AirplaneController : MonoBehaviour, IAirplaneble
{
    [Header("Events")]
    [SerializeField] private UnityEvent _turnOnAirPlane;

    [Header("Audio - Motor")]
    [SerializeField] private AudioClip engineStartSound;
    [SerializeField] private AudioClip engineAlreadyOnSound;

    [Header("Audio - Movement")]
    [SerializeField] private AudioClip moveUpSound;
    [SerializeField] private AudioClip moveDownSound;

    [Header("Audio - Turning")]
    [SerializeField] private AudioClip somVirar;
    [SerializeField] private float tempoEntreSomVirar = 0.9f;

    [Header("Rudder")]
    [SerializeField] private RudderAnimation rudderAnimation;

    private float timerVirar;
    private OutlineActive _outlineRudder;

    private float enginePower;

    private bool _active;
    private PressionedButton _buttons;
    [HideInInspector]
    public bool _InRange;
    private Vector3 previousPosition;
    private Quaternion previousRotation;

    private Vector3 airplaneVelocity;
    private Vector3 airplaneAngularVelocity;
    private void Start()
    {
        previousPosition = transform.position;
        previousRotation = transform.rotation;
        enginePower = PlayerInventory.Instance.Stats.enginePower;
    }

    private void Update()
    {
        HandleEngine();

        if (!_active)
            return;

        HandleVerticalMovement();
        HandleHorizontalMovement();
    }
    private void LateUpdate()
    {
        float dt = Time.deltaTime;

        if (dt <= 0f)
            return;

        airplaneVelocity =
            (transform.position - previousPosition) / dt;

        Quaternion deltaRotation =
            transform.rotation * Quaternion.Inverse(previousRotation);

        deltaRotation.ToAngleAxis(
            out float angle,
            out Vector3 axis
        );

        if (angle > 180f)
            angle -= 360f;

        airplaneAngularVelocity =
            axis.normalized * (angle * Mathf.Deg2Rad / dt);

        previousPosition = transform.position;
        previousRotation = transform.rotation;
    }
    public void ActiveAirplane()
    {
        if (!_active)
        {
            _active = true;

            PlaySound(engineStartSound);

            if (_turnOnAirPlane != null)
                _turnOnAirPlane.Invoke();
        }
        else
        {
            PlaySound(engineAlreadyOnSound);
        }
    }

    public Vector3 GetPointVelocity(Vector3 worldPosition)
    {
        Vector3 radius = worldPosition - transform.position;

        return airplaneVelocity + Vector3.Cross(airplaneAngularVelocity, radius);
    }
    private void HandleEngine()
    {
        if (!_InRange || rudderAnimation == null)
            return;

        _outlineRudder = rudderAnimation.gameObject.GetComponent<OutlineActive>();

        if (_outlineRudder != null)
            _outlineRudder.enabled = false;
    }

    private void HandleVerticalMovement()
    {
        float altitudeSpeed = PlayerInventory.Instance.Stats.altitudeSpeed;

        switch (_buttons)
        {
            case PressionedButton.none:
                break;

            case PressionedButton.up:
                if (transform.position.y < 200f)
                {
                    transform.Translate(
                        Vector3.up * altitudeSpeed * Time.deltaTime, Space.World);
                }
                break;

            case PressionedButton.down:
                if (transform.position.y > 7f)
                {
                    transform.Translate( Vector3.down * altitudeSpeed * Time.deltaTime, Space.World );
                }
                break;
        }
    }

    private void HandleHorizontalMovement()
    {
        float controlPower = PlayerInventory.Instance.Stats.controlPower;

        transform.Translate(
            Vector3.forward * enginePower * Time.deltaTime,
            Space.Self
        );

        if (!_InRange)
            return;

        float horizontal = Input.GetAxisRaw("Horizontal");

        if (rudderAnimation != null)
            rudderAnimation.MoveRudder(horizontal);

        if (horizontal == 0)
            return;

        timerVirar -= Time.deltaTime;

        if (timerVirar <= 0f)
        {
            PlaySound(somVirar);
            timerVirar = tempoEntreSomVirar;
        }

        // Rotação controlada pelo leme
        transform.Rotate(
            Vector3.up * horizontal * controlPower * Time.deltaTime
        );
    }

    public void AirplaneYDirection(PressionedButton ActualButton)
    {
        if (_buttons == ActualButton)
            return;

        _buttons = ActualButton;

        if (!_active)
            return;

        if (_buttons == PressionedButton.up)
        {
            PlaySound(moveUpSound);
        }
        else if (_buttons == PressionedButton.down)
        {
            PlaySound(moveDownSound);
        }
    }

    public void InAirPlaneVerifier(bool x)
    {
        _InRange = x;

        if (!x && rudderAnimation != null)
        {
            rudderAnimation.MoveRudder(0f);
        }
    }
    public void VelocityManager(GasAmount amount)
    {
        switch (amount)
        {
            case GasAmount.full:
                enginePower = PlayerInventory.Instance.Stats.enginePower;
                break;

            case GasAmount.low:
                enginePower = PlayerInventory.Instance.Stats.enginePower / 2;
                break;

            case GasAmount.zero:
                enginePower = PlayerInventory.Instance.Stats.enginePower / 4;
                break;
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null)
            return;

        if (AudioManager.instance != null)
        {
            AudioManager.instance.TocarSom(clip);
        }
    }
}
