using UnityEngine;

public class FpsLimiter : MonoBehaviour
{
    public int targetFPS = 60; // Defina o limite desejado aqui

    void Awake()
    {
        // Desativa o VSync para que o targetFrameRate funcione corretamente
        QualitySettings.vSyncCount = 0;

        // Define o limite de FPS
        Application.targetFrameRate = targetFPS;
    }
}