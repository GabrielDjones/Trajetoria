using UnityEngine;
using UnityEngine.SceneManagement;

public class Front : MonoBehaviour, IAirplaneble
{
    [SerializeField] private string scene;
    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("predio"))
            return;

        SceneManager.LoadScene(scene);
    }
}
