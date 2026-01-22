using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BallSkin
{
    public string id;
    public string title;
    public Sprite sprite;

    [Range(0.5f, 20f)]
    public float visualScale = 1f;
}


[CreateAssetMenu(menuName = "Golfar/Skin Database", fileName = "SkinDatabase")]
public class SkinDatabase : ScriptableObject
{
    public List<BallSkin> skins = new List<BallSkin>();
}
