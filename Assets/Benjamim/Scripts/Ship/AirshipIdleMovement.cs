using UnityEngine;

public class AirshipIdleMovement : MonoBehaviour
{
    [Header("Position")]
    [SerializeField] private float verticalAmount = 0.1f;
    [SerializeField] private float horizontalAmount = 0.05f;
    [SerializeField] private float movementSpeed = 0.5f;

[Header("Rotation")]
    [SerializeField] private float rotationAmount = 1f;
    [SerializeField] private float rotationSpeed = 0.5f;

    private Vector3 startPosition;
    private Quaternion startRotation;

    private void Start()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    private void Update()
    {
        float time = Time.time;

        float x = Mathf.Sin(time * movementSpeed) * horizontalAmount;
        float y = Mathf.Sin(time * movementSpeed * 0.8f) * verticalAmount;

        transform.position = startPosition + new Vector3(x, y, 0f);

        float rotationX =
            Mathf.Sin(time * rotationSpeed) * rotationAmount;

        float rotationZ =
            Mathf.Cos(time * rotationSpeed * 0.7f) * rotationAmount;

        transform.rotation =
            startRotation * Quaternion.Euler(rotationX, 0f, rotationZ);
    }

}
