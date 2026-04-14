using UnityEngine;

public class Lever : MonoBehaviour, IInteractable
{
    private int _leverPosition;
    private DirigivelController _dirigivelScript;
    private Animator _animator;

    public void Active()
    {
        if (_leverPosition > 0)
            _leverPosition--;
        else
            _leverPosition++;

        _dirigivelScript.AirplaneYDirection(_leverPosition);

        _animator.SetInteger("State", _leverPosition);
    }

    void Start()
    {
        _dirigivelScript = FindAnyObjectByType(typeof(DirigivelController)) as DirigivelController;
        _animator = GetComponent<Animator>();
    }
}