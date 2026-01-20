using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Golfar/Level Database", fileName = "LevelDatabase")]
public class LevelDatabase : ScriptableObject
{
    public List<LevelDefinition> levels = new List<LevelDefinition>();
}
