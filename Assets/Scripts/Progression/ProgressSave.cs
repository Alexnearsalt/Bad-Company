using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class ProgressSave
{
    private readonly string _path;

    public ProgressSave(string fileName = "save.json")
    {
        _path = Path.Combine(Application.persistentDataPath, fileName);
    }
    
    public GameProgress Load()
    {
        if (!File.Exists(_path))
            return new GameProgress();

        try
        {
            var json = File.ReadAllText(_path);

            if (string.IsNullOrWhiteSpace(json))
                return new GameProgress();

            var data = JsonUtility.FromJson<GameProgress>(json);

            if (data == null)
                return new GameProgress();

            return data;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Ошибка загрузки сохранения: {e}");
            return new GameProgress();
        }
    }

    public void Save(GameProgress dto)
    {
        if (dto == null)
            dto = new GameProgress();

        var json = JsonUtility.ToJson(dto, true);
        File.WriteAllText(_path, json);
    }
}
