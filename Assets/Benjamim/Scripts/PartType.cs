using UnityEngine;

public enum PartType
{
    Battery,
    Engine,
    Rudder,
    Propeller
}

public class EnginePart : MonoBehaviour
{
    [Header("Part Settings")]
    public PartType type;

    [Header("Part State")]
    public bool installed;

    public void Install()
    {
        if (installed)
            return;

        installed = true;

        Debug.Log(type + " instalado!");
    }

    public void Remove()
    {
        installed = false;

        Debug.Log(type + " removido!");
    }
}