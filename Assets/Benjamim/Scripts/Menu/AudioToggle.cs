using UnityEngine;

public class AudioToggle : MonoBehaviour
{
    private bool audioLigado = true;

    public AudioSource clickSource;
    public AudioClip[] clickSounds;

    public void ToggleAudio()
    {
        audioLigado = !audioLigado;

        if (audioLigado)
            AudioListener.volume = 1f;
        else
            AudioListener.volume = 0f;
    }

    public void PlayClick()
    {
        if (clickSounds.Length == 0) return;

        int i = Random.Range(0, clickSounds.Length);
        clickSource.PlayOneShot(clickSounds[i]);
    }
}