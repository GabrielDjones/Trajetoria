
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
    [Header("Inventory")]
    [SerializeField] private PlayerInventory inventory;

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

    private void Start()
    {
        enginePower = inventory.Stats.enginePower;
    }

    private void Update()
    {
        HandleEngine();

        if (!_active)
            return;

        HandleVerticalMovement();
        HandleHorizontalMovement();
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

    private void HandleEngine()
    {
        if (!_InRange || rudderAnimation == null)
            return;

        _outlineRudder = rudderAnimation.gameObject
            .GetComponent<OutlineActive>();

        if (_outlineRudder != null)
            _outlineRudder.enabled = false;
    }

    private void HandleVerticalMovement()
    {
        if (inventory == null)
            return;

        float altitudeSpeed = inventory.Stats.altitudeSpeed;

        switch (_buttons)
        {
            case PressionedButton.none:
                break;

            case PressionedButton.up:
                if (transform.position.y < 200f)
                {
                    transform.Translate(
                        Vector3.up * altitudeSpeed * Time.deltaTime,
                        Space.World
                    );
                }
                break;

            case PressionedButton.down:
                if (transform.position.y > 7f)
                {
                    transform.Translate(
                        Vector3.down * altitudeSpeed * Time.deltaTime,
                        Space.World
                    );
                }
                break;
        }
    }

    private void HandleHorizontalMovement()
    {
        if (inventory == null)
            return;

        float controlPower = inventory.Stats.controlPower;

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
                enginePower = inventory.Stats.enginePower;
                break;

            case GasAmount.low:
                enginePower = inventory.Stats.enginePower / 2;
                break;

            case GasAmount.zero:
                enginePower = inventory.Stats.enginePower / 4;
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
