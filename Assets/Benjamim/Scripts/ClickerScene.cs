using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class ClickerScene : MonoBehaviour
{
    [Header("Scene")]
    [SerializeField] private string nextScene;

[Header("Clicker")]
    [SerializeField] private int maxClicks = 5;
    [SerializeField] private TMP_Text counterText;
    [SerializeField] private Transform clickObject;

    private int currentClicks = 0;
    private Vector3 originalScale;

    private void Start()
    {
        if (clickObject != null)
            originalScale = clickObject.localScale;

        UpdateCounter();
    }

    public void Click()
    {
        if (currentClicks >= maxClicks)
            return;

        currentClicks++;

        UpdateCounter();

        if (clickObject != null)
        {
            clickObject.DOKill();

            clickObject.localScale = originalScale;

            clickObject
                .DOScale(originalScale * 0.85f, 0.1f)
                .SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    clickObject
                        .DOScale(originalScale, 0.15f)
                        .SetEase(Ease.OutBack);
                });
        }

        if (currentClicks >= maxClicks)
        {
            SceneManager.LoadScene(nextScene);
        }
    }

    private void UpdateCounter()
    {
        if (counterText != null)
            counterText.text = currentClicks + "/" + maxClicks;
    }


}
