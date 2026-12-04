using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class PoopScreenEffect : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Image poopImage;
    [SerializeField] private RectTransform poopContainer;

    [Header("Configuracao")]
    [SerializeField] private float duration = 5f;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private int maxPoops = 8;

    [Header("Tamanho")]
    [SerializeField] private float minScale = 0.7f;
    [SerializeField] private float maxScale = 1.4f;

    [Header("Posicao")]
    [SerializeField] private float horizontalRange = 0.8f;
    [SerializeField] private float verticalRange = 0.8f;

    private List<Image> activePoops = new List<Image>();

    public float Duration => duration;

    private void Awake()
    {
        if (poopImage != null)
        {
            poopImage.enabled = false;
            poopImage.raycastTarget = false;
        }
    }

    public void Show()
    {
        if (poopImage == null || poopContainer == null)
            return;

        if (maxPoops <= 0)
            return;

        activePoops.RemoveAll(p => p == null);

        if (activePoops.Count >= maxPoops)
        {
            Image oldest = activePoops[0];
            activePoops.RemoveAt(0);

            if (oldest != null)
                Destroy(oldest.gameObject);
        }

        Image newPoop = Instantiate(
            poopImage,
            poopContainer
        );

        newPoop.gameObject.SetActive(true);
        newPoop.enabled = true;
        newPoop.raycastTarget = false;

        RectTransform rect = newPoop.rectTransform;

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        float width = poopContainer.rect.width;
        float height = poopContainer.rect.height;

        rect.anchoredPosition = new Vector2(
            Random.Range(-width * horizontalRange / 2f,
                          width * horizontalRange / 2f),
            Random.Range(-height * verticalRange / 2f,
                          height * verticalRange / 2f)
        );

        float scale = Random.Range(minScale, maxScale);

        float flipX = Random.value > 0.5f ? 1f : -1f;
        float flipY = Random.value > 0.5f ? 1f : -1f;

        rect.localScale = new Vector3(
            scale * flipX,
            scale * flipY,
            1f
        );

        rect.localRotation = Quaternion.Euler(
            0f,
            0f,
            Random.Range(0f, 360f)
        );

        Color color = newPoop.color;
        color.a = 1f;
        newPoop.color = color;

        activePoops.Add(newPoop);

        StartCoroutine(PoopLifetime(newPoop));
    }

    private IEnumerator PoopLifetime(Image image)
    {
        yield return new WaitForSeconds(duration);

        if (image == null)
            yield break;

        float elapsed = 0f;
        Color color = image.color;

        while (elapsed < fadeDuration)
        {
            if (image == null)
                yield break;

            elapsed += Time.deltaTime;

            color.a = Mathf.Lerp(
                1f,
                0f,
                elapsed / fadeDuration
            );

            image.color = color;

            yield return null;
        }

        activePoops.Remove(image);

        if (image != null)
            Destroy(image.gameObject);
    }

    public void Hide()
    {
        StopAllCoroutines();

        foreach (Image image in activePoops)
        {
            if (image != null)
                Destroy(image.gameObject);
        }

        activePoops.Clear();
    }
}