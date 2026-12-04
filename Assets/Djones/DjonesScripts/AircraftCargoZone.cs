
using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(BoxCollider))]
public class AircraftCargoZone : MonoBehaviour
{
    [Header("Aircraft")]
    [SerializeField] private AirplaneController airplane;

    private BoxCollider zoneCollider;

    private readonly HashSet<ControlableOBJ> objectsInside =
        new HashSet<ControlableOBJ>();

    public Transform AircraftTransform =>
        airplane != null ? airplane.transform : transform.root;

    private void Awake()
    {
        zoneCollider = GetComponent<BoxCollider>();
        zoneCollider.isTrigger = true;

        if (airplane == null)
            airplane = GetComponentInParent<AirplaneController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        RegisterObject(other);
    }

    private void OnTriggerStay(Collider other)
    {
        RegisterObject(other);
    }

    private void OnTriggerExit(Collider other)
    {
        ControlableOBJ obj =
            other.GetComponentInParent<ControlableOBJ>();

        if (obj != null)
            objectsInside.Remove(obj);
    }

    private void RegisterObject(Collider other)
    {
        ControlableOBJ obj =
            other.GetComponentInParent<ControlableOBJ>();

        if (obj != null)
            objectsInside.Add(obj);
    }

    public bool ContainsObject(ControlableOBJ obj)
    {
        if (obj == null)
            return false;

        // Verificação adicional para objetos que acabaram
        // de entrar na zona.
        Bounds zoneBounds = zoneCollider.bounds;

        Collider[] objectColliders =
            obj.GetComponentsInChildren<Collider>();

        foreach (Collider col in objectColliders)
        {
            if (col != null &&
                zoneBounds.Intersects(col.bounds))
            {
                return true;
            }
        }

        return objectsInside.Contains(obj);
    }

    public bool TryStore(ControlableOBJ obj)
    {
        if (!ContainsObject(obj))
            return false;

        obj.StoreInsideAircraft(AircraftTransform);

        return true;
    }
}
