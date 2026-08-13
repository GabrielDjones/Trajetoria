using System.Collections;
using TMPro;
using UnityEngine;

public class CreditsManager : MonoBehaviour
{
    [Header("Texto")]
    [SerializeField] private TMP_Text roleText;

    [Header("Animação")]
    [SerializeField] private float fadeSpeed = 8f;
    [SerializeField] private float scaleAmount = 1.05f;

    [Header("Som")]
    [SerializeField] private AudioSource hoverSound;

    private Vector3 originalScale;
    private Coroutine animationCoroutine;

    private void Start()
    {
        originalScale = roleText.transform.localScale;

        Color color = roleText.color;
        color.a = 0f;
        roleText.color = color;
    }

    public void ShowRole(string role)
    {
        roleText.text = role;

        if (hoverSound != null)
            hoverSound.Play();

        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);

        animationCoroutine = StartCoroutine(ShowAnimation());
    }

    public void HideRole()
    {
        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);

        animationCoroutine = StartCoroutine(HideAnimation());
    }

    private IEnumerator ShowAnimation()
    {
        float time = 0f;

        Color color = roleText.color;
        color.a = 0f;
        roleText.color = color;

        roleText.transform.localScale = originalScale * 0.8f;

        while (time < 1f)
        {
            time += Time.deltaTime * fadeSpeed;

            float t = Mathf.SmoothStep(0f, 1f, time);

            color.a = t;
            roleText.color = color;

            roleText.transform.localScale = Vector3.Lerp(
                originalScale * 0.8f,
                originalScale * scaleAmount,
                t
            );

            yield return null;
        }
    }

    private IEnumerator HideAnimation()
    {
        float time = 0f;

        Color startColor = roleText.color;
        Vector3 startScale = roleText.transform.localScale;

        while (time < 1f)
        {
            time += Time.deltaTime * fadeSpeed;

            float t = Mathf.SmoothStep(0f, 1f, time);

            startColor.a = Mathf.Lerp(1f, 0f, t);
            roleText.color = startColor;

            roleText.transform.localScale = Vector3.Lerp(
                startScale,
                originalScale,
                t
            );

            yield return null;
        }

        roleText.color = new Color(
            startColor.r,
            startColor.g,
            startColor.b,
            0f
        );

        roleText.transform.localScale = originalScale;
    }
}