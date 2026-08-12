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

        savePath = Path.Combine(Application.persistentDataPath, "save.json");
    }

    public void SaveScene(string sceneName)
    {
        SaveData data = new SaveData();
        data.sceneName = sceneName;

        string json = JsonUtility.ToJson(data, true);

        File.WriteAllText(savePath, json);

        Debug.Log("Save criado: " + sceneName);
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

        Debug.Log("Save apagado.");
    }
    public void SaveGame(string sceneName)
{
    SaveData data = new SaveData();
    data.sceneName = sceneName;

    string json = JsonUtility.ToJson(data, true);

    File.WriteAllText(savePath, json);

    Debug.Log("Save criado: " + sceneName);
}
}