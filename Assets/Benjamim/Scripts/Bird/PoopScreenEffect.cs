
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PoopScreenEffect : MonoBehaviour
{
    [SerializeField] private Image poopImage;
    [SerializeField] private float duration = 4f;

    private Coroutine routine;

    public float Duration => duration;

    void Awake()
    {
        if (poopImage != null)
            poopImage.gameObject.SetActive(false);
    }

    public void Show()
    {
        if (poopImage == null || routine != null)
            return;

        routine = StartCoroutine(ShowSequence());
    }

    public void Hide()
    {
        if (routine != null)
        {
            StopCoroutine(routine);
            routine = null;
        }

        if (poopImage != null)
            poopImage.gameObject.SetActive(false);
    }

    private IEnumerator ShowSequence()
    {
        poopImage.gameObject.SetActive(true);

        yield return new WaitForSeconds(duration);

        poopImage.gameObject.SetActive(false);
        routine = null;
    }
}
