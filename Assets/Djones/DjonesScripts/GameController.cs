using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class GameController : MonoBehaviour
{
    [Header("Scene")]
    [SerializeField] private string gameScene;

    [Header("Parts")]
    [SerializeField] private int maxParts = 4;

    [Header("UI")]
    [SerializeField] private TMP_Text counterText;
    [SerializeField] private GameObject continueButton;
    [SerializeField] private GameObject NextStagePanel;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip completeSound;
    [SerializeField] private AudioClip panelOpenSound;
    [SerializeField] private AudioClip buttonSound;

    private int currentParts = 0;
    private Vector3 buttonOriginalScale;

    private void Start()
    {
        if (continueButton != null)
            buttonOriginalScale = continueButton.transform.localScale;

        UpdateCounter();

        if (continueButton != null)
            continueButton.SetActive(false);

        if (NextStagePanel != null)
            NextStagePanel.SetActive(false);
    }

    public void AddPart()
    {
        if (currentParts >= maxParts)
            return;

        currentParts++;

        UpdateCounter();

        if (currentParts >= maxParts)
        {
            PlaySound(completeSound);
            StartCoroutine(ShowNextStage());
        }
    }

    private IEnumerator ShowNextStage()
    {
        yield return new WaitForSeconds(0.5f);

        if (NextStagePanel != null)
        {
            NextStagePanel.SetActive(true);

            RectTransform panelRect = NextStagePanel.GetComponent<RectTransform>();

            if (panelRect != null)
            {
                Vector2 originalPosition = panelRect.anchoredPosition;

                panelRect.anchoredPosition =
                    originalPosition + new Vector2(0, -500);

                panelRect.DOKill();

                panelRect
                    .DOAnchorPos(originalPosition, 0.6f)
                    .SetEase(Ease.OutBack);
            }

            PlaySound(panelOpenSound);
        }

        yield return new WaitForSeconds(0.4f);

        if (continueButton != null)
        {
            continueButton.SetActive(true);

            Transform buttonTransform = continueButton.transform;

            buttonTransform.DOKill();
            buttonTransform.localScale = Vector3.zero;

            buttonTransform
                .DOScale(buttonOriginalScale, 0.4f)
                .SetEase(Ease.OutBack);
        }

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void ContinueGame()
    {
        PlaySound(buttonSound);
        SceneManager.LoadScene(gameScene);
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource == null || clip == null)
            return;

        audioSource.PlayOneShot(clip);
    }

    private void UpdateCounter()
    {
        if (counterText == null)
            return;

        counterText.text = currentParts + "/" + maxParts;

        Debug.Log("CONTADOR ATUALIZADO: " + counterText.text);
    }

}
