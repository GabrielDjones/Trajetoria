using UnityEngine;

public class Lever : MonoBehaviour, IInteractable
{
    private int _leverPosition;
    private DirigivelController _dirigivelScript;
    public void Active()
    {
        if(_leverPosition > 0)
        {
            _leverPosition--;
        }
        else
        {
            _leverPosition++;
        }
        _dirigivelScript.AirplaneYDirection(_leverPosition);
    }

    void Start()
    {
        _dirigivelScript = FindAnyObjectByType(typeof(DirigivelController)) as DirigivelController;
    }
}
