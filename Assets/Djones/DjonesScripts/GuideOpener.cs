using UnityEngine;
using UnityEngine.Events;

public class GuideOpener : MonoBehaviour
{
    [SerializeField] private UnityEvent _guide;
    private bool _opened = true;
    private WalkCode _WalkCode;

    private void Start()
    {
        _WalkCode = GetComponent<WalkCode>();
    }
    void Update()
    {
        if (!Input.GetButtonDown("Guide"))
            return;
        if (!_opened)
            return;

        OpenGuide();
    }

    public void OpenGuide()
    {
        if (_opened) 
        {
            _guide.Invoke();
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 0;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Time.timeScale = 1;
        }
        Cursor.visible = _opened;
        _WalkCode.cameraCanMove = !_opened;
        _opened = !_opened;
    }
}
