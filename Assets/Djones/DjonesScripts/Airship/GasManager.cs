using UnityEngine;
using UnityEngine.UI;


public class GasManager : MonoBehaviour
{
    [SerializeField] private Image WarmingPanel;

    private float _initialVelocity;
    [SerializeField] private Slider _slider;
    private float _currentFire;
    [SerializeField] private float _maxFireAmount = 75f;

    [SerializeField] private float _coalGain = 35;
    private string _coalTag = "coal";
    private AirplaneController _controller;
    private bool _enabled = false;

    private void Awake()
    {
        _currentFire = _maxFireAmount;

        _controller = FindAnyObjectByType<AirplaneController>();
        _initialVelocity = _controller.velocidade;

        if (WarmingPanel != null)
            WarmingPanel.gameObject.SetActive(false);
    }

    private void Update()
    {
        _currentFire = Mathf.Clamp(_currentFire, 0, _maxFireAmount);

        _slider.value = _currentFire;
        _slider.maxValue = _maxFireAmount;

        if (!_enabled)
            return;

        _currentFire -= Time.deltaTime;

        if (_currentFire < 10)
        {
            _controller.velocidade = _initialVelocity / 4;
        }
        else if (_currentFire < 40)
        {
            _controller.velocidade = _initialVelocity / 2;
        }
        else
        {
            _controller.velocidade = _initialVelocity;
        }

        if (WarmingPanel != null)
        {
            WarmingPanel.gameObject.SetActive(_currentFire < 40);
        }
    }

    public void Active()
    {
        _enabled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag(_coalTag))
            return;

        _currentFire += _coalGain;

        Destroy(other.gameObject);
    }
}