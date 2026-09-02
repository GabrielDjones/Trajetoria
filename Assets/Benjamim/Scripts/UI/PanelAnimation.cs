using DG.Tweening;
using UnityEngine;

public class PanelAnimation : MonoBehaviour
{
    [Header("Animation")]
    [SerializeField] private float distance = 500f;
    [SerializeField] private float enterDuration = 0.6f;
    [SerializeField] private float exitDuration = 0.5f;

[Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip openSound;
    [SerializeField] private AudioClip closeSound;

    private RectTransform panelRect;
    private Vector2 originalPosition;

    private void Awake()
    {
        panelRect = GetComponent<RectTransform>();
        originalPosition = panelRect.anchoredPosition;
    }

    public void ShowPanel()
    {
        gameObject.SetActive(true);

        panelRect.DOKill();

        panelRect.anchoredPosition =
            originalPosition + new Vector2(0, -distance);

        PlaySound(openSound);

        panelRect
            .DOAnchorPos(originalPosition, enterDuration)
            .SetEase(Ease.OutBack);
    }

    public void HidePanel()
    {
        panelRect.DOKill();

        PlaySound(closeSound);

        panelRect
            .DOAnchorPos(
                originalPosition + new Vector2(0, -distance),
                exitDuration
            )
            .SetEase(Ease.InBack)
            .OnComplete(() =>
            {
                gameObject.SetActive(false);
                panelRect.anchoredPosition = originalPosition;
            });
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource == null || clip == null)
            return;

        audioSource.PlayOneShot(clip);
    }

}
