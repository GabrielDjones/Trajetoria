using UnityEngine;
using UnityEngine.Events;

public class GuideOpener : MonoBehaviour
{
    [SerializeField] private UnityEvent _guide;
    [SerializeField] private UnityEvent _close;
    private bool _opened = false;
    private WalkCode _WalkCode;

    private void Start()
    {
        _WalkCode = GetComponent<WalkCode>();
    }
    void Update()
    {
        if (!Input.GetButtonDown("Guide"))
            return;

            _opened = !_opened;
        

        OpenGuide();
    }

    public void OpenGuide()
    {
        if (_opened) 
        {
            _guide.Invoke();
            Time.timeScale = 0.02f;

        }
        else
        {
            _close.Invoke();
            Time.timeScale = 1f;
        }
        Cursor.visible = _opened;
        _WalkCode._cameraCanMove = !_opened;
    }
}
