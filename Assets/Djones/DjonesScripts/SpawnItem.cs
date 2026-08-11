using UnityEngine;

public class SpawnItem : MonoBehaviour
{  
    [SerializeField] private GameObject objectToSpawn;
    [SerializeField] private int spawnIndex = 3;
    public void Spawn()
    {
        if (objectToSpawn == null) 
            return;
        if (spawnIndex == 0)
            return;

        Instantiate(
            objectToSpawn,
            transform.position,
            transform.rotation
        );
    }

}
