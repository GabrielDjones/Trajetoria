using UnityEngine;

[RequireComponent(typeof(Outline))]

public class OutlineActive : MonoBehaviour, Iinteractable
{
    private Outline _Outline;
    private void Start()
    {
        _Outline = GetComponentInChildren<Outline>();
        _Outline.enabled = false;
    }
    public void ShowOutline()
    {
        if (_Outline != null)
        {
            _Outline.enabled = true;
        }
    }

    public void HideOutline()
    {
        if (_Outline != null)
        {
            _Outline.enabled = false;
        }
    }

    public void Interact()
    {
        throw new System.NotImplementedException();
    }

}
