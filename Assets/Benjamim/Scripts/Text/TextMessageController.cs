using System.Collections;
using TMPro;
using UnityEngine;

public class TextMessageController : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private float visibleTime = 10f;
    [SerializeField] private float fadeTime = 1f;

private Coroutine hideCoroutine;
    private Color originalColor;

    private void Start()
    {
        originalColor = text.color;

        hideCoroutine = StartCoroutine(HideText());
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            ResetTextTimer();
        }
    }

    public void ResetTextTimer()
    {
        if (hideCoroutine != null)
            StopCoroutine(hideCoroutine);

        text.color = new Color(
            originalColor.r,
            originalColor.g,
            originalColor.b,
            1f
        );

        hideCoroutine = StartCoroutine(HideText());
    }

    private IEnumerator HideText()
    {
        yield return new WaitForSeconds(visibleTime);

        float time = 0f;

        while (time < fadeTime)
        {
            time += Time.deltaTime;

            float alpha = Mathf.Lerp(1f, 0f, time / fadeTime);

            text.color = new Color(
                originalColor.r,
                originalColor.g,
                originalColor.b,
                alpha
            );

            yield return null;
        }

        text.color = new Color(
            originalColor.r,
            originalColor.g,
            originalColor.b,
            0f
        );
    }

}
