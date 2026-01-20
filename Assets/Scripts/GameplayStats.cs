using UnityEngine;

public class GameplayStats : MonoBehaviour
{
    [SerializeField] private BallController ball;
    [SerializeField] private ShotCounter shotCounter;

    private void Awake()
    {
        // При входе в уровень сбрасываем удары
        if (shotCounter != null) shotCounter.ResetShots();
    }

    private void OnEnable()
    {
        if (ball != null) ball.OnShot += OnBallShot;
    }

    private void OnDisable()
    {
        if (ball != null) ball.OnShot -= OnBallShot;
    }

    private void OnBallShot()
    {
        // Каждый удар — +1
        if (shotCounter != null) shotCounter.AddShot();
    }
}
