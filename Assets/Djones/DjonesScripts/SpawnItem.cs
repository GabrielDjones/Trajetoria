using UnityEngine;

public class SpawnItem : MonoBehaviour
{
    [SerializeField] private GameObject objectToSpawn;
    [SerializeField] private GameObject parentObject;
    [SerializeField] private int spawnIndex = 3;

    public void Spawn()
    {
        print("spawned");
        if (objectToSpawn == null)
            return;

        if (spawnIndex == 0)
            return;
        spawnIndex--;
        Instantiate(
            objectToSpawn,
            transform.position,
            transform.rotation,
            parentObject.transform
        );
    }
}
