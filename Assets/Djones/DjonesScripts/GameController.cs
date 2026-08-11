using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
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
    private bool continuePressed = false;

    private void Start()
    {
        UpdateCounter();

        if (continueButton != null)
            continueButton.SetActive(false);
    }

    public void AddPart()
    {
        if (currentParts >= maxParts)
            return;

        currentParts++;

        UpdateCounter();

        if (currentParts >= maxParts)
        {
            StartCoroutine(WaitForContinue());
        }
    }

    private IEnumerator WaitForContinue()
    {
        //colocar som de vitória
        yield return new WaitForSeconds(4);
        if (continueButton != null)
            continueButton.SetActive(true);
        NextStagePanel.SetActive(true);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.Confined;

        yield return new WaitUntil(() => continuePressed);

        SceneManager.LoadScene(gameScene);
    }

    public void ContinueGame()
    {
        continuePressed = true;
    }

    private void UpdateCounter()
    {
        if (counterText == null)
            return;

        counterText.text = currentParts + "/" + maxParts;

        Debug.Log("CONTADOR ATUALIZADO: " + counterText.text);
    }
}