using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AirplaneBreak : MonoBehaviour
{
    [Range(0f, 100f)]
    [SerializeField] private float _breakChance = 30f;
    [SerializeField] private int _holesToBreak;
    [SerializeField] private List<GameObject> _breakPoints;
    [SerializeField] private GameObject _smokeVolume;
    [SerializeField] private GameObject _smokeVfx;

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
        bool breaked;
        if (_numberOfHoles > 0)
        {
            breaked = true;
        }
        else
        {
            breaked= false;
        }
      //  _smokeVfx.SetActive(breaked);
        _smokeVolume.SetActive(breaked);
        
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
        SpawnBreakObject();
        if (_numberOfHoles < _holesToBreak)
            return;

        SceneManager.LoadScene("Game");
    }
    private void SpawnBreakObject()
    {
       int range = Random.Range(0,_breakPoints.Count);
        _breakPoints[range].SetActive(true);
        _brokenPoints.RemoveAt(range);
    }
    IEnumerator TryBreak()
    {
        float actualRange = Random.Range(0f, 100f);
        if (_breakChance > actualRange && !_isBreaking)
        {
            Break();
            _isBreaking = true;
        }
        yield return new WaitForSeconds(_rollTime);

       _isBreaking = false;
    }
}
