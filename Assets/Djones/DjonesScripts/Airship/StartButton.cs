using UnityEngine;
using UnityEngine.UI;

public class StartButton : MonoBehaviour, Iinteractable
{
    private AirplaneController _airplaneController;
    private Outline _outline;
    void Start()
    {
        _outline = GetComponentInChildren<Outline>();
        _outline.enabled = false;

        _airplaneController = GetComponentInParent<AirplaneController>();
    }
    public void HideOutline()
    {
        if (_outline != null)
        {
            _outline.enabled = false;
        }
    }

    public void Interact()
    {
        if (!_airplaneController._InRange)
            return;
        _airplaneController.ActiveAirplane();
    }

    public void ShowOutline()
    {
        if (_outline != null)
        {
            _outline.enabled = true;
        }
    }


}
