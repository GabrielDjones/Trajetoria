using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PoopScreenEffect : MonoBehaviour
{
    [SerializeField] private Image poopImage;
    [SerializeField] private float duration = 4f;

    private Coroutine routine;
    private Vector3 originalScale;

    public float Duration => duration;

    private void Awake()
    {
        if (poopImage != null)
        {
            originalScale = poopImage.rectTransform.localScale;
            poopImage.enabled = false;
            poopImage.raycastTarget = false;
        }
    }

    public void Show()
    {
        if (poopImage == null)
            return;

        if (routine != null)
            StopCoroutine(routine);

        RandomizeImage();

        routine = StartCoroutine(ShowSequence());
    }

    private void RandomizeImage()
    {
        float flipX = Random.value > 0.5f ? 1f : -1f;
        float flipY = Random.value > 0.5f ? 1f : -1f;

        poopImage.rectTransform.localScale = new Vector3(
            originalScale.x * flipX,
            originalScale.y * flipY,
            originalScale.z
        );

        poopImage.rectTransform.localRotation =
            Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
    }

    public void Hide()
    {
        if (routine != null)
        {
            StopCoroutine(routine);
            routine = null;
        }

        if (poopImage != null)
            poopImage.enabled = false;
    }

    private IEnumerator ShowSequence()
    {
        poopImage.enabled = true;

        yield return new WaitForSeconds(duration);

        poopImage.enabled = false;
        routine = null;
    }
}