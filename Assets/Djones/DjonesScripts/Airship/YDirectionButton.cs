using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Outline))]
public class YDirectionButton : MonoBehaviour, Iinteractable
{
    [SerializeField] private PressionedButton button;

    private AirplaneController _airplaneController;
    private Outline _outline;

    private Coroutine _directionCoroutine;

    void Start()
    {
        _outline = GetComponentInChildren<Outline>();
        _outline.enabled = false;

        _airplaneController = GetComponentInParent<AirplaneController>();
    }

    public void Interact()
    {
        if (!_airplaneController._InRange)
            return;

        if (_directionCoroutine == null)
        {
            _directionCoroutine = StartCoroutine(KeepDirection());
        }
    }

    private IEnumerator KeepDirection()
    {
        while (Input.GetButton("Interact"))
        {
            _airplaneController.AirplaneYDirection(button);

            yield return null;
        }

        _airplaneController.AirplaneYDirection(PressionedButton.none);

        _directionCoroutine = null;
    }

    public void HideOutline()
    {
        if (_outline != null)
        {
            _outline.enabled = false;
        }
    }

    public void ShowOutline()
    {
        if (_outline != null)
        {
            _outline.enabled = true;
        }
    }
}