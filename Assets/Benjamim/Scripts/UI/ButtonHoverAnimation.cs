using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHoverAnimation : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float hoverScale = 1.1f;
    [SerializeField] private float duration = 0.2f;


    private Vector3 originalScale = Vector3.one;

    private void OnEnable()
    {

        originalScale = Vector3.one;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.DOKill();

        transform
            .DOScale(originalScale * hoverScale, duration)
            .SetEase(Ease.OutQuad);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.DOKill();

        transform
            .DOScale(originalScale, duration)
            .SetEase(Ease.OutQuad);
    }
}