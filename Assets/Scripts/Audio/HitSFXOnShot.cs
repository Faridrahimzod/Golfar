using UnityEngine;

public class HitSFXOnShot : MonoBehaviour
{
    [SerializeField] private BallController ball;
    [SerializeField, Range(0f, 1f)] private float volume = 0.9f;

    private void OnEnable()
    {
        if (ball != null) ball.OnShot += OnShot;
    }

    private void OnDisable()
    {
        if (ball != null) ball.OnShot -= OnShot;
    }

    private void OnShot()
    {
        if (SFXPlayer.Instance != null)
            SFXPlayer.Instance.PlayHit(volume);
    }
}
