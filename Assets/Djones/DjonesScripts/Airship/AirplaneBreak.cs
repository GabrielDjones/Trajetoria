using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AirplaneBreak : MonoBehaviour
{
    [Range(0f, 100f)]
    [SerializeField] private float _breakChance = 30f;
    [SerializeField] private int _holesToBreak;
    [SerializeField] private List<Transform> _breakPoints;
    private int _numberOfHoles;

    void Start()
    {
        
    }

    void Update()
    {
        float actualRange = Random.Range(0f, 100f);

        if(actualRange > _breakChance)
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
