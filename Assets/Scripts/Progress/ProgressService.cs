using UnityEngine;

public static class ProgressService
{
    // Ключи в PlayerPrefs
    private const string UnlockedMaxKey = "golfar.unlockedMaxIndex";

    // Чтобы не передавать ссылку по сценам, грузим базу из Resources
    public static LevelDatabase Database
    {
        get
        {
            var db = Resources.Load<LevelDatabase>("LevelDatabase");
            if (db == null)
            {
                Debug.LogError("LevelDatabase not found in Resources! Put it into Assets/Resources/LevelDatabase.asset");
            }
            return db;
        }
    }

    // Unlock
    public static int GetUnlockedMaxIndex()
    {
        // 0-й уровень открыт по умолчанию
        return PlayerPrefs.GetInt(UnlockedMaxKey, 0);
    }

    public static bool IsUnlocked(int levelIndex)
    {
        return levelIndex <= GetUnlockedMaxIndex();
    }

    public static void UnlockLevel(int levelIndex)
    {
        int current = GetUnlockedMaxIndex();
        if (levelIndex > current)
        {
            PlayerPrefs.SetInt(UnlockedMaxKey, levelIndex);
            PlayerPrefs.Save();
        }
    }

    // Records
    private static string RecordKey(string sceneName) => $"golfar.record.{sceneName}";

    public static bool HasRecord(string sceneName)
    {
        return PlayerPrefs.HasKey(RecordKey(sceneName));
    }

    public static int GetBestShots(string sceneName)
    {
        // Вызывать лучше только если HasRecord == true
        return PlayerPrefs.GetInt(RecordKey(sceneName), 0);
    }

    public static bool TrySetRecordIfBetter(string sceneName, int shots)
    {
        // Возвращает true если это новый рекорд
        if (!HasRecord(sceneName))
        {
            PlayerPrefs.SetInt(RecordKey(sceneName), shots);
            PlayerPrefs.Save();
            return true;
        }

        int best = GetBestShots(sceneName);
        if (shots < best)
        {
            PlayerPrefs.SetInt(RecordKey(sceneName), shots);
            PlayerPrefs.Save();
            return true;
        }

        return false;
    }

    // Helpers
    public static int FindLevelIndexByScene(string sceneName)
    {
        var db = Database;
        if (db == null) return -1;

        for (int i = 0; i < db.levels.Count; i++)
        {
            if (db.levels[i] != null && db.levels[i].sceneName == sceneName)
                return i;
        }

        return -1;
    }

    public static LevelDefinition GetNextLevel(string currentSceneName)
    {
        var db = Database;
        if (db == null) return null;

        int idx = FindLevelIndexByScene(currentSceneName);
        if (idx < 0) return null;

        int nextIdx = idx + 1;
        if (nextIdx >= db.levels.Count) return null;

        return db.levels[nextIdx];
    }

    /// <summary>
    /// Вызывать при прохождении уровня: сохранит рекорд и откроет следующий.
    /// </summary>
    public static void OnLevelCompleted(string currentSceneName, int shots)
    {
        TrySetRecordIfBetter(currentSceneName, shots);

        int idx = FindLevelIndexByScene(currentSceneName);
        if (idx < 0) return;

        // Открываем следующий
        UnlockLevel(idx + 1);
    }

    // На всякий случай для отладки
    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey(UnlockedMaxKey);

        var db = Database;
        if (db != null)
        {
            foreach (var lvl in db.levels)
            {
                if (lvl != null && !string.IsNullOrEmpty(lvl.sceneName))
                    PlayerPrefs.DeleteKey(RecordKey(lvl.sceneName));
            }
        }

        PlayerPrefs.Save();
    }
}
