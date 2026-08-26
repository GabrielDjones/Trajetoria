using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    private string savePath;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        savePath = Path.Combine(
            Application.persistentDataPath,
            "save.json"
        );

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "MenuScene")
        {
            Debug.Log("MENU: não salvando.");
            return;
        }

        SaveScene(scene.name);
    }

    private void SaveScene(string sceneName)
    {
        SaveData data = new SaveData();
        data.sceneName = sceneName;

        string json = JsonUtility.ToJson(data, true);

        File.WriteAllText(savePath, json);

        Debug.Log("SAVE CRIADO: " + sceneName);
        Debug.Log("CAMINHO: " + savePath);
    }

    public bool HasSave()
    {
        return File.Exists(savePath);
    }

    public string GetSavedScene()
    {
        if (!HasSave())
            return "";

        string json = File.ReadAllText(savePath);

        SaveData data = JsonUtility.FromJson<SaveData>(json);

        return data.sceneName;
    }

    public void DeleteSave()
    {
        if (!HasSave())
            return;

        File.Delete(savePath);

        Debug.Log("SAVE APAGADO");
    }
}

[System.Serializable]
public class SaveData
{
    public string sceneName;
}