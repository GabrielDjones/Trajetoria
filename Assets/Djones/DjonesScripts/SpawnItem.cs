using TMPro;
using UnityEngine;

public class SpawnItem : MonoBehaviour
{
    [SerializeField] private GameObject objectToSpawn;
    [SerializeField] private GameObject parentObject;
    [SerializeField] private TMP_Text _indexText;
    [SerializeField] private Transform spawnTransform;
    [SerializeField] private ParticleSystem _spawnParticleSystem;
    [SerializeField] private int spawnIndex = 3;
    private int _actualIndex;

    private void Start()
    {
        _actualIndex = spawnIndex;
        _indexText.text = $"{_actualIndex}/{spawnIndex}";
    }
    public void Spawn()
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
}
