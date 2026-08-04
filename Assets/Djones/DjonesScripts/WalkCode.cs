using UnityEngine;
using UnityEngine.UI;

public class WalkCode : MonoBehaviour
{
    private Rigidbody _rb;

    [Header("Camera")]
    public Camera _playerCamera;
    public float _fov = 60f;
    public bool _cameraCanMove = true;
    public float _mouseSensitivity = 2f;
    public float _maxLookAngle = 50f;

    private float _yaw = 0f;
    private float _pitch = 0f;


    [Header("Sound")]
    [SerializeField] private AudioClip[] _sonsPasso;
    [SerializeField] private float _tempoEntrePassos = 0.5f;
    private float _timerPasso;
    [SerializeField] private AudioClip _somSair;
    [SerializeField] private AudioClip _somEntrarLeme;


    [Header("Crosshair")]
    public bool _crosshair = true;
    public Image _crosshairObject;
    public Sprite _crosshairImage;

    [Header("Movement")]
    public bool _playerCanMove = true;
    public float _walkSpeed = 5f;
    public float _maxVelocityChange = 10f;

    private bool _isWalking = false;
    private bool _inPlaneRange;
    private IAirplaneble _airplaneCode;
    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _playerCamera.fieldOfView = _fov;
    }

    void Start()
    {

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;



        if (_crosshair && _crosshairObject != null)
        {
            _crosshairObject.enabled = true;
            _crosshairObject.sprite = _crosshairImage;
        }
        else if (_crosshairObject != null)
        {
            _crosshairObject.enabled = false;
        }
    }


    void Update()
    {

        if (_cameraCanMove)
        {
            _yaw += Input.GetAxis("Mouse X") * _mouseSensitivity;
            _pitch -= Input.GetAxis("Mouse Y") * _mouseSensitivity;

            _pitch = Mathf.Clamp(_pitch, -_maxLookAngle, _maxLookAngle);

            transform.localRotation = Quaternion.Euler(0, _yaw, 0);
            _playerCamera.transform.localRotation = Quaternion.Euler(_pitch, 0, 0);
        }
        if(!_inPlaneRange)
            return;

        if (Input.GetButtonDown("Use"))
        {
            _airplaneCode.InAirPlaneVerifier(true);
            _rb.isKinematic = true;
            _playerCanMove = false;
            if (Input.GetButtonDown("Use"))
            {
                _rb.isKinematic = true;
                _airplaneCode.InAirPlaneVerifier(true);
                _playerCanMove = false;

                if (_somEntrarLeme != null)
                    AudioManager.instance.TocarSom(_somEntrarLeme);

            }
        }
        if (Input.GetButtonDown("Leave"))
        {
            _airplaneCode.InAirPlaneVerifier(false);
            _rb.isKinematic = false;
            _playerCanMove = true;
            if (_somSair != null)
                AudioManager.instance.TocarSom(_somSair);
            
        }
    }


    void FixedUpdate()
    {
        if (_playerCanMove)
        {

            Vector3 input = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));

            _isWalking = input.sqrMagnitude > 0.01f;
            if (_isWalking && _rb.linearVelocity.magnitude > 0.1f)
            {
                _timerPasso -= Time.fixedDeltaTime;

                if (_timerPasso <= 0f)
                {
                    if (_sonsPasso.Length > 0 && AudioManager.instance != null)
                    {
                        AudioManager.instance.TocarSom(
                            _sonsPasso[Random.Range(0, _sonsPasso.Length)]
                        );
                    }

                    _timerPasso = _tempoEntrePassos;
                }
            }
            else
            {
                _timerPasso = 0f;
            }

            Vector3 targetVelocity = transform.TransformDirection(input.normalized) * _walkSpeed;


            Vector3 currentVelocity = _rb.linearVelocity;

            Vector3 velocityChange = targetVelocity - currentVelocity;

            velocityChange.x = Mathf.Clamp(velocityChange.x, -_maxVelocityChange, _maxVelocityChange);
            velocityChange.z = Mathf.Clamp(velocityChange.z, -_maxVelocityChange, _maxVelocityChange);
            velocityChange.y = 0;

            _rb.AddForce(velocityChange, ForceMode.VelocityChange);

        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.gameObject);
        if (!other.gameObject.TryGetComponent(out _airplaneCode))
            return;

        _inPlaneRange = true;   
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log(other.gameObject);
        if (!other.gameObject.TryGetComponent(out _airplaneCode))
            return;

        _inPlaneRange = false;
    }
}