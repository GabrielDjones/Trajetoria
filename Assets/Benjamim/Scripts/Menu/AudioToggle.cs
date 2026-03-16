using UnityEngine;

public class AudioToggle : MonoBehaviour
{
    private bool audioLigado = true;
    public AudioSource clickSound;

    public void ToggleAudio()
    {
        if (clickSound != null)
            clickSound.PlayOneShot(clickSound.clip);

        audioLigado = !audioLigado;

        if (audioLigado)
            AudioListener.volume = 1f;
        else
            AudioListener.volume = 0f;
    }
}