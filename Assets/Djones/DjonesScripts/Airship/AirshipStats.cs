using UnityEngine;

[System.Serializable]
public class AirshipStats
{
    [Header("Engine")]
    public float enginePower = -20f;

    [Header("Rudder")]
    public float controlPower = 10f;

    [Header("Boiler")]
    public float fuelCapacity = 50f;

    [Header("Altitude Control")]
    public float altitudeSpeed = 5f;
}