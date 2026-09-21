using UnityEngine;
using UnityEngine.SceneManagement;

public class Front : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("predio")) 
        {
            int currentScene = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentScene);
        }
        else if(other.gameObject.TryGetComponent(out ICheckPointble _checkPoint))
        {
            _checkPoint.Interct();
            _checkPoint = null;
        }
    }
}
