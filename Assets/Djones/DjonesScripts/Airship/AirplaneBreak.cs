using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AirplaneBreak : MonoBehaviour
{ 
    [Range(0f, 100f)]
    [SerializeField] private float _breakChance = 30f;

    [SerializeField]  private float _rollTime = 5f;
    [SerializeField] private List<GameObject> _breakPoints;

    [Header("VFX")]
    [SerializeField] private GameObject _smokeVolume;
    [SerializeField] private GameObject _smokeVfx;

    private float _actualTime;

    private int _numberOfHoles;
    private int _holesToBreak;

    // Lista dos pontos que ainda não foram usados
    private List<GameObject> _availableBreakPoints;

    private void Start()
    {
        // Faz uma cópia da lista
        _availableBreakPoints = new List<GameObject>(_breakPoints);

        _actualTime = _rollTime;

        _holesToBreak = _breakPoints.Count;    
        // Garante que não tente criar mais furos do que existem
        _holesToBreak = Mathf.Min(_holesToBreak, _breakPoints.Count);
    }

    private void Update()
    {
        bool broken = _numberOfHoles > 0;

        _smokeVolume.SetActive(broken);

        if (_smokeVfx != null)
            _smokeVfx.SetActive(broken);

        _actualTime -= Time.deltaTime;

        if (_actualTime <= 0f)
        {
            TryBreak();
            _actualTime = _rollTime;
        }
    }

    private void TryBreak()
    {
        if (_availableBreakPoints.Count == 0)
            return;

        if (Random.Range(0f, 100f) < _breakChance)
        {
            CreateHole();
        }
    }

    private void CreateHole()
    {
        _numberOfHoles++;

        SpawnBreakObject();

        if (_numberOfHoles >= _holesToBreak)
        {
            int currentScene = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentScene);
        }
    }

    private void SpawnBreakObject()
    {
        if (_availableBreakPoints.Count == 0)
            return;

        int index = Random.Range(0, _availableBreakPoints.Count);

        GameObject hole = _availableBreakPoints[index];

        hole.SetActive(true);

        _availableBreakPoints.RemoveAt(index);
    }

    public void ReturnBreakPoint(GameObject breakPoint)
    {
        if (!_availableBreakPoints.Contains(breakPoint))
        {
            breakPoint.SetActive(false);
            _availableBreakPoints.Add(breakPoint);
            _numberOfHoles = Mathf.Max(0, _numberOfHoles - 1);
        }
    }
}