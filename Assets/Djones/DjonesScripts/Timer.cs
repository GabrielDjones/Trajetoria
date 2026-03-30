using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] private TMP_Text _timerTxt;
    [SerializeField] private float _timeLeft = 60f;
    private string _time;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _timeLeft -= Time.deltaTime;
        _time = Mathf.FloorToInt(_timeLeft).ToString();
        _timerTxt.text = _time;
    }
}
