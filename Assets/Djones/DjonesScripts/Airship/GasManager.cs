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
        _maxFireAmount = PlayerInventory.Instance.Stats.fuelCapacity;
        _coalGain = _maxFireAmount / 2;
        _currentFire = _maxFireAmount;

        _controller = GetComponentInParent<AirplaneController>();

        if (WarmingPanel != null)
            WarmingPanel.gameObject.SetActive(false);

        if (fireAudioSource != null)
        {
            fireAudioSource.clip = fireLoopSound;
            fireAudioSource.loop = true;
        }
    }

    private void Update()
    {
        _currentFire = Mathf.Clamp(_currentFire, 0, _maxFireAmount);

        _slider.value = _currentFire;
        _slider.maxValue = _maxFireAmount;

        if (!_enabled)
            return;

        _currentFire -= Time.deltaTime;

        HandleFireSound();
        HandleWarningSound();

        FireAmountVerifier();
    }

    private void FireAmountVerifier()
    {

        if (_currentFire < _maxFireAmount / 4)
        {
            _controller.VelocityManager(GasAmount.zero);
        }
        else if (_currentFire < _maxFireAmount/2)
        {
            _controller.VelocityManager(GasAmount.low);
        }
        else
        {
            _controller.VelocityManager(GasAmount.full);
        }

        if (WarmingPanel != null)
        {
            WarmingPanel.gameObject.SetActive(_currentFire < 40);
        }
    }

    public void Active()
    {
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

    if (_currentFire < 10)
    {
        targetVolume = 0.2f;
    }
    else if (_currentFire < 40)
    {
        targetVolume = 0.4f;
    }
    else
    {
        targetVolume = 0.6f;
    }

    fireAudioSource.volume = Mathf.Lerp(
        fireAudioSource.volume,
        targetVolume,
        Time.deltaTime * 15f
    );
}

    private void HandleWarningSound()
    {
        bool lowFire = _currentFire < 40;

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

        soundAudioSource.PlayOneShot(
            lowFireWarningSound
        );
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag(_coalTag))
            return;

        _currentFire += _coalGain;

        if (soundAudioSource != null &&
            coalSound != null)
        {
            soundAudioSource.PlayOneShot(coalSound);
        }

        Destroy(other.gameObject);
    }
}