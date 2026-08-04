using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class GasManager : MonoBehaviour
{
    private float _initialVelocity;
    [SerializeField] private Slider _slider;
    private float _currentFire;
    [SerializeField] private float _maxFireAmount = 100f;
    private string _coalTag = "coal";
    private AirplaneController _controller;
    private bool _enabled = false; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        _currentFire = _maxFireAmount;
        _enabled = true;
        _controller = FindAnyObjectByType(typeof(AirplaneController)) as AirplaneController;
        _initialVelocity = _controller.velocidade;  
    }

    // Update is called once per frame
    void Update()
    {
        _currentFire = Mathf.Clamp(_currentFire, 0, _maxFireAmount);
        _slider.value = _currentFire;
        _slider.maxValue = _maxFireAmount;
        
        if(!_enabled)
            return;
        _currentFire -= Time.deltaTime;

        if(_currentFire < 20)
        {
            _controller.velocidade = _initialVelocity / 2;
        }
        else if(_currentFire < 10)
        {
            _controller.velocidade = _initialVelocity /4;
        }
        else
        {
            _controller.velocidade = _initialVelocity;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag(_coalTag))
            return;
        _currentFire += 20;
        Destroy(other.gameObject);
    }
}
