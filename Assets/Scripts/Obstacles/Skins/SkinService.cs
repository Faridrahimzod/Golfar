using UnityEngine;

public static class SkinService
{
    private const string Key = "golfar.ballSkinId";
    private const string DefaultId = "default";

    public static string GetSelectedId()
        => PlayerPrefs.GetString(Key, DefaultId);

    public static void SetSelectedId(string id)
    {
        PlayerPrefs.SetString(Key, id);
        PlayerPrefs.Save();
    }
}
