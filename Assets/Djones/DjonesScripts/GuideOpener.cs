using UnityEngine;

public class GuideOpener : MonoBehaviour
{
[SerializeField] private PanelAnimation panelAnimation;
[SerializeField] private WalkCode walkCode;

private bool opened;

private void Update()
{
    if (!Input.GetButtonDown("Guide"))
        return;

    opened = !opened;
    OpenGuide();
}

public void OpenGuide()
{
    if (opened)
    {
        panelAnimation.ShowPanel();

        Time.timeScale = 0f;
    }
    else
    {
        panelAnimation.HidePanel();

        Time.timeScale = 1f;
    }

    Cursor.visible = opened;

    if (walkCode != null)
        walkCode._cameraCanMove = !opened;
}

}
