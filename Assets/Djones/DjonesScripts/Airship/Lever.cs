using UnityEngine;

public class Lever : MonoBehaviour
{
    private int _leverPosition;
    private AirplaneController _airplaneController;
    private Animator _animator;
    
    void Start()
    {
        _airplaneController = GetComponentInParent<AirplaneController>();   
        _animator = GetComponent<Animator>();
    }
    private void Update()
    {
        if (!_airplaneController._InRange)
            return;
        if (Input.GetMouseButton(0))
        {
            _leverPosition = 1;
        //    _airplaneController.AirplaneYDirection(_leverPosition);
          //  _animator.SetInteger("State", _leverPosition);
        }
        else if (Input.GetMouseButton(1)) 
        {
            _leverPosition = 2;
          //  _airplaneController.AirplaneYDirection(_leverPosition);
        }
        else
        {
            _leverPosition = 0;
          //  _airplaneController.AirplaneYDirection(_leverPosition);
        }
    }
}