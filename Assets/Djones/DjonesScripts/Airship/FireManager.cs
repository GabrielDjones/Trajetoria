using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class FireManager : MonoBehaviour
{
    private float _initialVelocity;
    [SerializeField] private Slider _slider;
    private float _fire;
    [SerializeField] private float _fireMax;
    [SerializeField] private string _coalTag;
    private DirigivelController _controller;
    private bool _enabled = false; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        _fire = _fireMax;
        _enabled = true;
        _controller = FindAnyObjectByType(typeof(DirigivelController)) as DirigivelController;
        _initialVelocity = _controller.velocidade;  
    }

    // Update is called once per frame
    void Update()
    {
        _fire = Mathf.Clamp(_fire, 0, _fireMax);
        _slider.value = _fire;
        _slider.maxValue = _fireMax;
        
        if(!_enabled)
            return;
        _fire -= Time.deltaTime;

        if(_fire < 20)
        {
            _controller.velocidade = _initialVelocity / 2;
        }
        else if(_fire < 10)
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
        _fire += 20;
        Destroy(other.gameObject);
    }
}
