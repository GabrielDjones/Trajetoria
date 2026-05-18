using UnityEngine;

public class Lever : MonoBehaviour
{
    private int _leverPosition;
    private DirigivelController _dirigivelScript;
    private Animator _animator;

    private void ActiveUp()
    {
         _leverPosition = 1;

        _dirigivelScript.AirplaneYDirection(_leverPosition);

        _animator.SetInteger("State", _leverPosition);
    }
    private void ActiveDown()
    {
        _leverPosition = 2;
        _dirigivelScript.AirplaneYDirection(_leverPosition);
    }
    void Start()
    {
        _dirigivelScript = FindAnyObjectByType(typeof(DirigivelController)) as DirigivelController;
        _animator = GetComponent<Animator>();
    }
    private void Update()
    {
        if (!_dirigivelScript._InRange)
            return;
        if (Input.GetMouseButton(0))
        {
            ActiveUp();
        }
        else if (Input.GetMouseButton(1)) 
        { 
           ActiveDown();
        }
        else
        {
            _leverPosition = 0;
            _dirigivelScript.AirplaneYDirection(_leverPosition);
        }
    }
}