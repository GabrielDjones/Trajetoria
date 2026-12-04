
using UnityEngine;
using UnityEngine.UI;

public enum GasAmount
{
    full,
    low,
    zero
}

public class GasManager : MonoBehaviour
{
    [SerializeField] private Image WarmingPanel;
    [SerializeField] private Slider _slider;

    private float _currentFire;

    [SerializeField] private float _maxFireAmount = 75f;
    [SerializeField] private float _coalGain;

    private string _coalTag = "coal";

    private AirplaneController _controller;
    private bool _enabled = false;

    [Header("Audio")]
    [SerializeField] private AudioSource fireAudioSource;
    [SerializeField] private AudioClip fireLoopSound;

    [SerializeField] private AudioSource soundAudioSource;
    [SerializeField] private AudioClip coalSound;
    [SerializeField] private AudioClip lowFireWarningSound;

    [Header("Warning")]
    [SerializeField] private float warningInterval = 5f;

    private float warningTimer;
    private bool wasLowFire;

    private void Awake()
    {
        if (PlayerInventory.Instance != null)
            _maxFireAmount = PlayerInventory.Instance.Stats.fuelCapacity;

        _maxFireAmount = Mathf.Max(1f, _maxFireAmount);

        _coalGain = _maxFireAmount / 2f;
        _currentFire = _maxFireAmount;

        _controller = GetComponentInParent<AirplaneController>();

        if (WarmingPanel != null)
            WarmingPanel.gameObject.SetActive(false);

        if (_slider != null)
        {
            _slider.minValue = 0f;
            _slider.maxValue = _maxFireAmount;
            _slider.value = _currentFire;
        }

        if (fireAudioSource != null)
        {
            fireAudioSource.clip = fireLoopSound;
            fireAudioSource.loop = true;
        }

        UpdateSlider();
    }

    private void Update()
    {
        if (!_enabled)
        {
            return;
            print("desativo");
        }

        _currentFire -= Time.deltaTime;

        _currentFire = Mathf.Clamp(
            _currentFire,
            0f,
            _maxFireAmount
        );

        UpdateSlider();

        HandleFireSound();
        HandleWarningSound();
        FireAmountVerifier();

        if (_currentFire <= 0f)
        {
            _currentFire = 0f;

            if (fireAudioSource != null)
                fireAudioSource.Stop();

            UpdateSlider();
        }
    }

    private void UpdateSlider()
    {
        if (_slider == null)
            return;

        _slider.maxValue = _maxFireAmount;
        _slider.value = _currentFire;
    }

    private void FireAmountVerifier()
    {
        if (_controller != null)
        {
            if (_currentFire < _maxFireAmount / 4f)
            {
                _controller.VelocityManager(GasAmount.zero);
            }
            else if (_currentFire < _maxFireAmount / 2f)
            {
                _controller.VelocityManager(GasAmount.low);
            }
            else
            {
                _controller.VelocityManager(GasAmount.full);
            }
        }

        if (WarmingPanel != null)
            WarmingPanel.gameObject.SetActive(_currentFire < 40f);
    }

    public void Active()
    {
        print("atibosd");
        _enabled = true;

        if (fireAudioSource != null &&
            fireLoopSound != null &&
            !fireAudioSource.isPlaying)
        {
            fireAudioSource.Play();
        }
    }

    private void HandleFireSound()
    {
        if (fireAudioSource == null)
            return;

        float targetVolume;

        if (_currentFire < 10f)
            targetVolume = 0.2f;
        else if (_currentFire < 40f)
            targetVolume = 0.4f;
        else
            targetVolume = 0.6f;

        fireAudioSource.volume = Mathf.Lerp(
            fireAudioSource.volume,
            targetVolume,
            Time.deltaTime * 15f
        );
    }

    private void HandleWarningSound()
    {
        bool lowFire = _currentFire < 40f;

        if (!lowFire)
        {
            wasLowFire = false;
            warningTimer = 0f;
            return;
        }

        if (!wasLowFire)
        {
            PlayWarningSound();
            wasLowFire = true;
            warningTimer = warningInterval;
            return;
        }

        warningTimer -= Time.deltaTime;

        if (warningTimer <= 0f)
        {
            PlayWarningSound();
            warningTimer = warningInterval;
        }
    }

    private void PlayWarningSound()
    {
        if (soundAudioSource == null ||
            lowFireWarningSound == null)
            return;

        soundAudioSource.PlayOneShot(lowFireWarningSound);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag(_coalTag))
            return;

        _currentFire = Mathf.Clamp(
            _currentFire + _coalGain,
            0f,
            _maxFireAmount
        );

        UpdateSlider();

        if (soundAudioSource != null && coalSound != null)
            soundAudioSource.PlayOneShot(coalSound);

        if (fireAudioSource != null &&
            fireLoopSound != null &&
            _enabled &&
            !fireAudioSource.isPlaying)
        {
            fireAudioSource.Play();
        }

        Destroy(other.gameObject);
    }
}
