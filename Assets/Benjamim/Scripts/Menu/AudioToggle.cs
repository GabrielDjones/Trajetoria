using UnityEngine;

public class AudioToggle : MonoBehaviour
{
    private bool audioLigado = true;

    public void ToggleAudio()
    {
        audioLigado = !audioLigado;

        if (audioLigado)
            AudioListener.volume = 1f;
        else
            AudioListener.volume = 0f;
    }
}