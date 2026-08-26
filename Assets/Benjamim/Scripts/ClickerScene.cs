using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ClickerScene : MonoBehaviour
{
    [Header("Scene")]
    [SerializeField] private string nextScene;

    [Header("Clicker")]
    [SerializeField] private int maxClicks = 5;
    [SerializeField] private TMP_Text counterText;

    private int currentClicks = 0;

    private void Start()
    {
        UpdateCounter();
    }

    public void Click()
    {
        if (currentClicks >= maxClicks)
            return;

        currentClicks++;

        UpdateCounter();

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