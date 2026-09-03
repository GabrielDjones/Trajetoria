using DG.Tweening;
using UnityEngine;

public class RudderAnimation : MonoBehaviour
{
[Header("Rotation")]
[SerializeField] private float maxRotation = 90f;
[SerializeField] private float turnDuration = 0.12f;
[SerializeField] private float returnDuration = 0.05f;

[Header("Audio")]
[SerializeField] private AudioSource audioSource;
[SerializeField] private AudioClip turnSound;
[SerializeField] private AudioClip releaseSound;

private Vector3 originalRotation;
private int currentDirection;

private void Awake()
{
    originalRotation = transform.localEulerAngles;
}

public void MoveRudder(float direction)
{
    int newDirection = 0;

    if (direction > 0.1f)
        newDirection = 1;
    else if (direction < -0.1f)
        newDirection = -1;

    if (newDirection == currentDirection)
        return;

    bool wasTurning = currentDirection != 0;
    bool isReturning = newDirection == 0;

    currentDirection = newDirection;

    transform.DOKill();

    float duration = isReturning
        ? returnDuration
        : turnDuration;

    float targetAngle =
        originalRotation.z +
        (newDirection * maxRotation);

    if (isReturning && wasTurning)
    {
        PlaySound(releaseSound);
    }
    else if (!isReturning)
    {
        PlaySound(turnSound);
    }

    transform
        .DOLocalRotate(
            new Vector3(
                originalRotation.x,
                originalRotation.y,
                targetAngle
            ),
            duration
        )
        .SetEase(
            isReturning
                ? Ease.OutQuad
                : Ease.OutQuad
        );
}

private void PlaySound(AudioClip clip)
{
    if (audioSource == null || clip == null)
        return;

    audioSource.PlayOneShot(clip);
}

}
