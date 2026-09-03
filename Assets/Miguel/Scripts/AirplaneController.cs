using UnityEngine;
using UnityEngine.Events;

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
private bool _active;

[HideInInspector]
public bool _InRange;

private int _lever;

private void Update()
{
     HandleEngine();
        if (!_InRange)
        return;

    HandleVerticalMovement();
    HandleHorizontalMovement();
}

private void HandleEngine()
{
     if (!Input.GetButtonDown("Interact"))
        return;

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

private void HandleVerticalMovement()
{
    if (!_InRange)
        return;

    if (_lever == 1 && transform.position.y < 200)
    {
        transform.Translate(
            Vector3.up * _upVelocity * Time.deltaTime
        );
    }
    else if (_lever == 2 && transform.position.y > 7)
    {
        transform.Translate(
            Vector3.down * _upVelocity * Time.deltaTime
        );
    }
}

private void HandleHorizontalMovement()
{
    if (!_active)
        return;

    transform.Translate(
        Vector3.forward * velocidade * Time.deltaTime
    );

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

public void AirplaneYDirection(int lever)
{
    if (_lever == lever)
        return;

    _lever = lever;

    if (!_active)
        return;

    if (_lever == 1)
    {
        PlaySound(moveUpSound);
    }
    else if (_lever == 2)
    {
        PlaySound(moveDownSound);
    }
}

public void InAirPlaneVerifier(bool x)
{
    _InRange = x;

    if (!x && rudderAnimation != null)
        rudderAnimation.MoveRudder(0f);
}

private void PlaySound(AudioClip clip)
{
    if (clip == null)
        return;

    if (AudioManager.instance != null)
        AudioManager.instance.TocarSom(clip);
}
}
