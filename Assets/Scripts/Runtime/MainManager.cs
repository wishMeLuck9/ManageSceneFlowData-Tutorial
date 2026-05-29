using System.IO;
using UnityEngine;

public class MainManager : MonoBehaviour
{
    public static MainManager Instance { get; private set; }

    public Color TeamColor { get; private set; } = new Color(0.1f, 0.45f, 0.85f);

    private string SavePath => Path.Combine(Application.persistentDataPath, "team-color.json");

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadColor();
    }

    public void SetTeamColor(Color color)
    {
        TeamColor = color;
    }

    public void SaveColor()
    {
        var data = new SaveData { teamColor = TeamColor };
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);
    }

    public void LoadColor()
    {
        if (!File.Exists(SavePath))
        {
            return;
        }

        string json = File.ReadAllText(SavePath);
        var data = JsonUtility.FromJson<SaveData>(json);
        if (data != null)
        {
            TeamColor = data.teamColor;
        }
    }

    [System.Serializable]
    private class SaveData
    {
        public Color teamColor;
    }
}
