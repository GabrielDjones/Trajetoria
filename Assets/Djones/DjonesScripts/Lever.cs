using UnityEngine;
using System.Collections;

public class Lever : MonoBehaviour, IInteractable
{
    private int _leverPosition;
    private DirigivelController _dirigivelScript;

    public float angle = 30f;
    public float speed = 5f;

    private Quaternion targetRotation;

    public void Active()
    {
        if (_leverPosition > 0)
            _leverPosition--;
        else
            _leverPosition++;

        _dirigivelScript.AirplaneYDirection(_leverPosition);

        UpdateLeverRotation();
    }

    void Start()
    {
        _dirigivelScript = FindAnyObjectByType(typeof(DirigivelController)) as DirigivelController;

        UpdateLeverRotation();
    }

    void Update()
    {
        transform.localRotation = Quaternion.Lerp(
            transform.localRotation,
            targetRotation,
            Time.deltaTime * speed
        );
    }

    void UpdateLeverRotation()
    {
        float targetAngle = _leverPosition == 0 ? -angle : angle;
        targetRotation = Quaternion.Euler(0, 0, targetAngle);
    }
}