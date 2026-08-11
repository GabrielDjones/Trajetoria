using System.Collections;
using TMPro;
using UnityEngine;

public class TextMessageController : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private float visibleTime = 10f;
    [SerializeField] private float fadeTime = 1f;

    private void Start()
    {
        StartCoroutine(HideText());
    }

    private IEnumerator HideText()
    {
        yield return new WaitForSeconds(visibleTime);

        Color startColor = text.color;
        float time = 0f;

        while (time < fadeTime)
        {
            time += Time.deltaTime;

            float alpha = Mathf.Lerp(1f, 0f, time / fadeTime);

            text.color = new Color(
                startColor.r,
                startColor.g,
                startColor.b,
                alpha
            );

            yield return null;
        }

        text.color = new Color(
            startColor.r,
            startColor.g,
            startColor.b,
            0f
        );
    }
}