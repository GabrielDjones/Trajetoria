using System.Collections;
using UnityEngine;

public enum PartType
{
    Battery,
    Engine,
    FuelTank,
    Core
}

public class EnginePart : MonoBehaviour
{
    public PartType type;
}