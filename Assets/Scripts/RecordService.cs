using UnityEngine;

public static class RecordService
{
    private static string Key(int level) => $"Record_Level_{level}";

    // 0 = рекорда ещё нет
    public static int GetRecord(int level)
    {
        return PlayerPrefs.GetInt(Key(level), 0);
    }

    // Обновляет рекорд, если новый лучше. Возвращает true, если рекорд обновили.
    public static bool TryUpdateRecord(int level, int shots)
    {
        int record = GetRecord(level);
        if (record == 0 || shots < record)
        {
            PlayerPrefs.SetInt(Key(level), shots);
            PlayerPrefs.Save();
            return true;
        }

        return false;
    }
}
