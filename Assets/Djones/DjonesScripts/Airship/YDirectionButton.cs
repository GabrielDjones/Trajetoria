using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Outline))]
public class YDirectionButton : MonoBehaviour, Iinteractable
{
    [Header("Button")]
    [SerializeField] private PressionedButton button;
    [SerializeField] private GameObject _button;

    [Header("Button Movement")]
    [SerializeField] private float pressDistance = 0.02f;

    [SerializeField] private Vector3 _pressDirection = Vector3.back;

    private AirplaneController _airplaneController;
    private Outline _outline;

    private Coroutine _directionCoroutine;

    private bool _pressed = false;

    private Vector3 _originalLocalPosition;

    private void Start()
    {
        _outline = GetComponentInChildren<Outline>();

        if (_outline != null)
        {
            _outline.enabled = false;
        }

        _airplaneController = GetComponentInParent<AirplaneController>();

        if (_button == null)
        {
            Debug.LogError(
                "O campo '_button' não foi atribuído no Inspector!",
                this
            );

            return;
        }
        _originalLocalPosition = _button.transform.localPosition;
    }

    private void Update()
    {
        if (_button == null)
            return;

        if (_pressed)
        {
            _button.transform.localPosition =
                _originalLocalPosition +
                _pressDirection.normalized * pressDistance;
        }
        else
        {
            _button.transform.localPosition =
                _originalLocalPosition;
        }
    }

    public void Interact()
    {
        if (_airplaneController == null)
            return;

        if (!_airplaneController._InRange)
            return;

        if (_directionCoroutine == null)
        {
            _directionCoroutine = StartCoroutine(KeepDirection());
        }
    }

    private IEnumerator KeepDirection()
    {
        while (Input.GetButton("Interact") && _airplaneController._InRange)
        {
            _pressed = true;
            _airplaneController.AirplaneYDirection(button);

            yield return null;
        }

        _pressed = false;

        _airplaneController.AirplaneYDirection(
            PressionedButton.none
        );

        _directionCoroutine = null;
    }

    public void ShowOutline()
    {
        if (_outline != null)
        {
            _outline.enabled = true;
        }
    }

    public void HideOutline()
    {
        if (_outline != null)
        {
            _outline.enabled = false;
        }
    }
}