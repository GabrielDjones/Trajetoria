using System.IO;
using UnityEngine;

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
    }

    public void SaveScene(string sceneName)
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
        if (HasSave())
        {
            File.Delete(savePath);
            Debug.Log("SAVE APAGADO");
        }
    }
}

[System.Serializable]
public class SaveData
{
    public string sceneName;
}