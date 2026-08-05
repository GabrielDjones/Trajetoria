using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    private int _obj;
    [SerializeField] private string _gameScene;
    [SerializeField] private int _maxObj;
    [Space]
    [Header("Events")]
    public UnityEvent OnSaveGame;
    public UnityEvent OnLoadGame;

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
