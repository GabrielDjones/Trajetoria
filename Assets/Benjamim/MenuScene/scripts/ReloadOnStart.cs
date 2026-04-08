using UnityEngine;
using UnityEngine.SceneManagement;

public class ReloadOnStart : MonoBehaviour
{
    static bool jaRecarregou = false;

    void Start()
    {
        if (!jaRecarregou)
        {
            jaRecarregou = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}