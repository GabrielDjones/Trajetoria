using System.Collections;
using UnityEngine;

public enum PartType
{
    Battery,
    Engine,
    Rudder,
    Propeller,
}

public class EnginePart : MonoBehaviour
{
    public PartType type;
}