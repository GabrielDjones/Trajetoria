using DG.Tweening;
using UnityEngine;

public class ETextPulse : MonoBehaviour
{
    [Header("Animation")]
    [SerializeField] private float pulseScale = 1.3f;
    [SerializeField] private float duration = 0.15f;

[Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clickSound;

    private Vector3 originalScale;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Pulse();
            PlaySound();
        }
    }

    private void Pulse()
    {
        transform.DOKill();
        transform.localScale = originalScale;

        transform
            .DOScale(originalScale * pulseScale, duration)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                transform
                    .DOScale(originalScale, duration)
                    .SetEase(Ease.OutQuad);
            });
    }

    private void PlaySound()
    {
        if (audioSource == null || clickSound == null)
            return;

        audioSource.PlayOneShot(clickSound);
    }

}
