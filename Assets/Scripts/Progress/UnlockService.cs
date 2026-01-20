using UnityEngine;

public static class UnlockService
{
    private const string UnlockedMaxKey = "golfar.unlockedMaxIndex";

    // ѕо умолчанию открыт 1-й уровень (индекс 0)
    public static int UnlockedMaxIndex => PlayerPrefs.GetInt(UnlockedMaxKey, 0);

    public static bool IsUnlocked(int levelIndex) => levelIndex <= UnlockedMaxIndex;

    public static void Unlock(int levelIndex)
    {
        if (levelIndex > UnlockedMaxIndex)
        {
            PlayerPrefs.SetInt(UnlockedMaxKey, levelIndex);
            PlayerPrefs.Save();
        }
    }

    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey(UnlockedMaxKey);
        PlayerPrefs.Save();
    }
}
