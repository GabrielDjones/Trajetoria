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

    private int currentParts = 0;

    private void Start()
    {
        Debug.Log("GAME CONTROLLER INICIOU");

        UpdateCounter();
    }

    public void AddPart()
    {
        currentParts++;

        Debug.Log("PEÇA ADICIONADA: " + currentParts);

        UpdateCounter();

        if (currentParts >= maxParts)
        {
            SceneManager.LoadScene(gameScene);
        }
    }

    private void UpdateCounter()
    {
        if (counterText == null)
        {
            Debug.LogError("COUNTER TEXT ESTÁ NULL!");
            return;
        }

        counterText.text = currentParts + "/" + maxParts;

        Debug.Log("CONTADOR ATUALIZADO: " + counterText.text);
    }
}