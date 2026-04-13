using UnityEngine;
using UnityEngine.UI;

public class WalkCode : MonoBehaviour
{
    private Rigidbody rb;

    [Header("Camera")]
    public Camera playerCamera;
    public float fov = 60f;
    public bool cameraCanMove = true;
    public float mouseSensitivity = 2f;
    public float maxLookAngle = 50f;

    private float yaw = 0f;
    private float pitch = 0f;


    [Header("SOM")]
    [SerializeField] private AudioClip[] sonsPasso;
    [SerializeField] private float tempoEntrePassos = 0.5f;
    private float timerPasso;
    [SerializeField] private AudioClip somSair;
    [SerializeField] private AudioClip somEntrarLeme;


    [Header("Crosshair")]
    public bool crosshair = true;
    public Image crosshairObject;
    public Sprite crosshairImage;

    [Header("Movement")]
    public bool playerCanMove = true;
    public float walkSpeed = 5f;
    public float maxVelocityChange = 10f;

    private bool isWalking = false;
    private bool _inPlaneRange;
    private DirigivelController airplaneCode;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerCamera.fieldOfView = fov;
    }

    void Start()
    {

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;



        if (crosshair && crosshairObject != null)
        {
            crosshairObject.enabled = true;
            crosshairObject.sprite = crosshairImage;
        }
        else if (crosshairObject != null)
        {
            crosshairObject.enabled = false;
        }
    }


    void Update()
    {

        if (cameraCanMove)
        {
            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;

            pitch = Mathf.Clamp(pitch, -maxLookAngle, maxLookAngle);

            transform.localRotation = Quaternion.Euler(0, yaw, 0);
            playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0, 0);
        }
        if(!_inPlaneRange)
            return;

        if (Input.GetButtonDown("Use"))
        {
            rb.isKinematic = true;
            airplaneCode.AirplaneController(true);
            playerCanMove = false;
            if (Input.GetButtonDown("Use"))
{
    rb.isKinematic = true;
    airplaneCode.AirplaneController(true);
    playerCanMove = false;

    if (somEntrarLeme != null)
        AudioManager.instance.TocarSom(somEntrarLeme);
}
        }
        if (Input.GetButtonDown("Leave"))
        {
            rb.isKinematic = false;
            airplaneCode.AirplaneController(false);
            playerCanMove = true;
            if (somSair != null)
    AudioManager.instance.TocarSom(somSair);
            
        }
    }


    void FixedUpdate()
    {
        if (playerCanMove)
        {

            Vector3 input = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));

            isWalking = input.sqrMagnitude > 0.01f;
            if (isWalking && rb.linearVelocity.magnitude > 0.1f)
            {
                timerPasso -= Time.fixedDeltaTime;

                if (timerPasso <= 0f)
                {
                    if (sonsPasso.Length > 0 && AudioManager.instance != null)
                    {
                        AudioManager.instance.TocarSom(
                            sonsPasso[Random.Range(0, sonsPasso.Length)]
                        );
                    }

                    timerPasso = tempoEntrePassos;
                }
            }
            else
            {
                timerPasso = 0f;
            }

            Vector3 targetVelocity = transform.TransformDirection(input.normalized) * walkSpeed;


            Vector3 currentVelocity = rb.linearVelocity;

            Vector3 velocityChange = targetVelocity - currentVelocity;

            velocityChange.x = Mathf.Clamp(velocityChange.x, -maxVelocityChange, maxVelocityChange);
            velocityChange.z = Mathf.Clamp(velocityChange.z, -maxVelocityChange, maxVelocityChange);
            velocityChange.y = 0;

            rb.AddForce(velocityChange, ForceMode.VelocityChange);

        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.gameObject);
        if (!other.gameObject.TryGetComponent(out airplaneCode))
            return;

        _inPlaneRange = true;   
    }

    private void OnTriggerExit(Collider other)
    {
        if(!other.gameObject.TryGetComponent(out airplaneCode))
            return;

        _inPlaneRange = false;
    }
}