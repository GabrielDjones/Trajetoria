using UnityEngine;

public class Rudder : MonoBehaviour, IInteractable
{
    private bool _holding;
    [SerializeField] private Vector3 offset;
    private IStatusPlayer _statusPlayer;
    public void Holding()
    {
        _holding = true;
    }

    public void StopHolding()
    {
        _holding = false;
    }
    void Start()
    {
        _statusPlayer = GetComponentInChildren<IStatusPlayer>();
    }

    private void LateUpdate()
    {
        if (_holding) { }
     //   { transform.position = _statusPlayer.holdPosition ; }
    }
}
