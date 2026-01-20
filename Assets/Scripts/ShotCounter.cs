using System;
using UnityEngine;

public class ShotCounter : MonoBehaviour
{
    public int Shots { get; private set; }

    public event Action<int> ShotsChanged; // чтобы HUD обновлялся сразу

    public void ResetShots()
    {
        Shots = 0;
        ShotsChanged?.Invoke(Shots);
    }

    public void AddShot()
    {
        Shots++;
        ShotsChanged?.Invoke(Shots);
    }
}
