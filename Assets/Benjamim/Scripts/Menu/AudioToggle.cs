using UnityEngine;

public class AudioToggle : MonoBehaviour
{
    private bool musicaLigada = true;

    [Header("Música")]
    public AudioSource musicSource;

    [Header("Som dos botões")]
    public AudioSource clickSource;
    public AudioClip[] clickSounds;

    public void ToggleAudio()
    {
        musicaLigada = !musicaLigada;

        if (musicSource != null)
            musicSource.mute = !musicaLigada;
    }

    public void PlayClick()
    {
        if (clickSounds.Length == 0)
            return;

        int i = Random.Range(0, clickSounds.Length);
        clickSource.PlayOneShot(clickSounds[i]);
    }
}