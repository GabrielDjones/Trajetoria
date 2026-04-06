using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    private int _obj;
    [SerializeField] private string _gameScene;
    [SerializeField] private int _maxObj;

    void Update()
    {
        if (_obj < _maxObj)
            return;
        SceneManager.LoadScene(_gameScene);
    }

    public void AddObj()
    {
        _obj++;
    }
}
