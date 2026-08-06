using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [SerializeField] private string gameScene;

    [SerializeField] private int maxParts = 4;

    [SerializeField] private TMP_Text counterText;

    private int currentParts;

    public void AddPart()
    {
        currentParts++;

        counterText.text = currentParts + "/" + maxParts;

        if (currentParts >= maxParts)
        {
            SceneManager.LoadScene(gameScene);
        }
    }
}