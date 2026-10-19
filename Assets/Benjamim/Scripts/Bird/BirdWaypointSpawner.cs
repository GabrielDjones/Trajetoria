
using UnityEngine;
using System.Collections.Generic;

public class BirdWaypointSpawner : MonoBehaviour
{
    [Header("Configuracoes")]
    [SerializeField] private MaekoStudio.Flock.MaekoFlock flock;
    [SerializeField] private bool spawnOnStart = true;
    [SerializeField] private string waypointTag = "BirdWaypoint";
    [SerializeField] private Transform fallbackAnchor;

    void Start()
    {
        if (spawnOnStart)
            SpawnFlock();
    }

    public void SpawnFlock()
    {
        if (flock == null)
        {
            Debug.LogWarning("MaekoFlock nao foi atribuido.");
            return;
        }

        List<Transform> waypoints = new List<Transform>();

        GameObject[] objects = GameObject.FindGameObjectsWithTag(waypointTag);

        foreach (GameObject obj in objects)
            waypoints.Add(obj.transform);

        waypoints.Sort((a, b) => string.Compare(
            a.name,
            b.name,
            System.StringComparison.Ordinal
        ));

        if (waypoints.Count < 2)
        {
            Debug.LogWarning(
                "Crie pelo menos dois waypoints com a Tag " + waypointTag
            );
            return;
        }

        flock.patrolPoints.Clear();
        flock.patrolPoints.AddRange(waypoints);

        if (fallbackAnchor != null)
            flock.anchor = fallbackAnchor;

        if (flock.BirdCount == 0)
            flock.SpawnFlock();

        Debug.Log("Rota configurada com " + waypoints.Count + " waypoints.");
    }
}
