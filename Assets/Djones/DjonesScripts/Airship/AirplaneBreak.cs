using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AirplaneBreak : MonoBehaviour
{
    [Range(0f, 100f)]
    [SerializeField] private float _breakChance = 30f;
    [SerializeField] private int _holesToBreak;
    [SerializeField] private GameObject _smokeVfx;
    [SerializeField] private List<GameObject> _breakPoints;
    [SerializeField] private GameObject _smokeVolume;

    private bool _isBreaking;
    private float _rollTime = 5;
    private float _actualTIme;
    private List<GameObject> _brokenPoints;    
    private int _numberOfHoles;

    private void Start()
    {
        _brokenPoints = _breakPoints;
        _actualTIme = _rollTime;
    }

    void Update()
    {
        if (_numberOfHoles > 0) 
        {
            _smokeVfx.SetActive(true);
            _smokeVolume.SetActive(true);
        
        }
        else
        {
            _smokeVfx.SetActive(false);
            _smokeVolume.SetActive(false);
        }
        if(_actualTIme > 0)
        {
            _actualTIme -= Time.deltaTime;
        }
        else
        {
            StartCoroutine(TryBreak());
            _actualTIme = _rollTime;
        }

    }

    private void Break()
    {
        _numberOfHoles++;
        if (_numberOfHoles < _holesToBreak)
            return;

        SceneManager.LoadScene("Game");
    }
    IEnumerator TryBreak()
    {
        float actualRange = Random.Range(0f, 100f);
        if (_breakChance > actualRange && !_isBreaking)
        {
            Break();
            _isBreaking = true;
            Debug.Log("broke");
        }
        yield return new WaitForSeconds(_rollTime);

       _isBreaking = false;
    }
}
