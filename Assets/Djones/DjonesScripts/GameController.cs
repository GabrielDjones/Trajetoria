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
            StartCoroutine(ShowNextStage());
    }

    private IEnumerator ShowNextStage()
    {
        yield return new WaitForSeconds(0.5f);

        if (NextStagePanel != null)
            NextStagePanel.SetActive(true);

        if (continueButton != null)
            continueButton.SetActive(true);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void ContinueGame()
    {
        SceneManager.LoadScene(gameScene);
    }

    private void UpdateCounter()
    {
        if (counterText == null)
            return;

        counterText.text = currentParts + "/" + maxParts;

        Debug.Log("CONTADOR ATUALIZADO: " + counterText.text);
    }
}