using UnityEngine;
using UnityEngine.SceneManagement;

public class Front : MonoBehaviour
{
    [SerializeField] private GameObject _restartPanel;
    private void OnTriggerEnter(Collider other)
    {
        print(other.name);
        if (other.gameObject.CompareTag("predio")) 
        {
            _restartPanel.SetActive(true);
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if(other.gameObject.TryGetComponent(out ICheckPointble _checkPoint))
        {
            _checkPoint.Interct();
            _checkPoint = null;
        }
    }
    public void RestartGame()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
    }
    public void ReturnToMenu()
    {
        int PastScene = SceneManager.GetActiveScene().buildIndex - 1;
        SceneManager.LoadScene(PastScene);
    }
}
