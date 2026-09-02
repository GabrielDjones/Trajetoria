using DG.Tweening;
using UnityEngine;

public class CrosshairAnimation : MonoBehaviour
{
    [SerializeField] private float holdScale = 1.5f;
    [SerializeField] private float duration = 0.3f;

    private Vector3 originalScale;

    private void Awake()
    {
        originalScale = transform.localScale;

        Debug.Log("Crosshair original scale: " + originalScale);
    }

    public void HoldingItem()
    {
        Debug.Log("SEGURANDO ITEM - ANIMANDO RETÍCULA");

        transform.DOKill();

        transform.DOScale(
            originalScale * holdScale,
            duration
        ).SetEase(Ease.OutBack);
    }

    public void ReleaseItem()
    {
        Debug.Log("SOLTOU ITEM - VOLTANDO RETÍCULA");

        transform.DOKill();

        transform.DOScale(
            originalScale,
            duration
        ).SetEase(Ease.OutBack);
    }
}