using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SpawnItem : MonoBehaviour, Iinteractable
{
    [SerializeField] private GameObject objectToSpawn;
    [SerializeField] private GameObject parentObject;
    [SerializeField] private TMP_Text _indexText;
    [SerializeField] private Transform spawnTransform;
    [SerializeField] private ParticleSystem _spawnParticleSystem;
    [SerializeField] private int spawnIndex = 3;
    private int _actualIndex;

    private Outline _Outline;
    private void Start()
    {
        _Outline = GetComponentInChildren<Outline>();
        _Outline.enabled = false;
        _actualIndex = spawnIndex;
        _indexText.text = $"{_actualIndex}/{spawnIndex}";
    }
    private void Spawn()
    {
        print("spawned");
        if (objectToSpawn == null)
            return;
        if (_actualIndex == 0)
            return;
        _actualIndex--;
        _indexText.text = $"{_actualIndex}/{spawnIndex}";
        _spawnParticleSystem.Play();
        Instantiate(
            objectToSpawn,
            spawnTransform.position,
            transform.rotation,
            parentObject.transform
        );
      
    }


    public void ShowOutline()
    {
        if (_Outline != null)
        {
            _Outline.enabled = true;
        }
    }

    public void HideOutline()
    {
        if (_Outline != null)
        {
            _Outline.enabled = false;
        }
    }

    public void Interact()
    {
        Spawn();
    }

    public void StopInteract()
    {
        throw new System.NotImplementedException();
    }
}
