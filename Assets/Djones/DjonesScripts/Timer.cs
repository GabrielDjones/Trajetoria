using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Timer : MonoBehaviour
{
    [SerializeField] private TMP_Text _timerTxt;
    [SerializeField] private float _timeLeft;
    private string _time;

    void Update()
    {
        _timeLeft -= Time.deltaTime;
        _time = Mathf.FloorToInt(_timeLeft).ToString();
        _timerTxt.text = _time;
        if (_timeLeft > 0)
            return;
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
    }
}
