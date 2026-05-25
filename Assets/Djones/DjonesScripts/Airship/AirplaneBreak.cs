using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AirplaneBreak : MonoBehaviour
{
    [Range(0f, 100f)]
    [SerializeField] private float _breakChance = 30f;
    [SerializeField] private int _holesToBreak;
    [SerializeField] private GameObject SmokeVfx;
    [SerializeField] private List<GameObject> _breakPoints;
    

    private List<GameObject> _brokenPoints;    
    private int _numberOfHoles;

    private void Start()
    {
        _brokenPoints = _breakPoints;
    }

    void Update()
    {
        TryBreak();

        if (_numberOfHoles > 0) 
        {
           SmokeVfx.SetActive(true);
        
        }
        else
        {
            SmokeVfx.SetActive(false);
        }
    }

    private void TryBreak()
    {
        float actualRange = Random.Range(0f, 100f);

        if (actualRange > _breakChance)
            return;

        Break();
    }

    private void Break()
    {
        
        if (_numberOfHoles > _holesToBreak)
            return;

        SceneManager.LoadScene("Game");
    }

}
