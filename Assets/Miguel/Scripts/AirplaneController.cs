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
    [Header("Movement")]
    [SerializeField] public float velocidade = 8f;
    [SerializeField] private float rotacao = 40f;
    [SerializeField] private float _upVelocity = 0.1f;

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

    // Motor ligado/desligado
    private bool _active;

    private PressionedButton _buttons;
    [HideInInspector]
    public bool _InRange;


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
        if (!_InRange)
            return;

        _outlineRudder = rudderAnimation.gameObject.GetComponent<OutlineActive>();
        if (_outlineRudder != null)
        {
            _outlineRudder.enabled = false;
        }
    }

    private void HandleVerticalMovement()
    {
        switch (_buttons)
        {
            case PressionedButton.none:
                break;

            case PressionedButton.up:
                if (transform.position.y < 200f)
                {
                    transform.Translate(
                        Vector3.up *
                        _upVelocity *
                        Time.deltaTime,
                        Space.World
                    );
                }
            break;

            case PressionedButton.down:

                if (transform.position.y > 7f)
                {
                    transform.Translate(
                        Vector3.down *
                        _upVelocity *
                        Time.deltaTime,
                        Space.World
                    );
                }
            break;
        }
    }

    private void HandleHorizontalMovement()
    {
        transform.Translate(
            Vector3.forward * velocidade * Time.deltaTime,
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

        transform.Rotate(
            Vector3.up *
            horizontal *
            rotacao *
            Time.deltaTime
        );
    }

    public void AirplaneYDirection(PressionedButton ActualButton)
    {
        if (_buttons == ActualButton)
            return;

        _buttons = ActualButton;

        if (!_active)
            return;

        if (_buttons ==  PressionedButton.up)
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

        // Quando o player sai do avião,
        // apenas centralizamos o leme.
        // NÃO desligamos o avião.
        if (!x && rudderAnimation != null)
        {
            rudderAnimation.MoveRudder(0f);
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
