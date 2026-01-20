using UnityEngine;

[CreateAssetMenu(menuName = "Golfar/Level Definition", fileName = "LevelDefinition")]
public class LevelDefinition : ScriptableObject
{
    [Header("Identity")]
    public string id;              
    public string sceneName;
    public string displayName;

    [Header("Meta")]
    [Min(1)] public int par = 3;
    public Sprite preview;
    public GameObject levelPrefab;
}
