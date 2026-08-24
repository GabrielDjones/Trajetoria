using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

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

    private void Start()
    {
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
            NextStagePanel.SetActive(true);

        PlaySound(panelOpenSound);

        if (continueButton != null)
            continueButton.SetActive(true);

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