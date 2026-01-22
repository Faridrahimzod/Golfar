using UnityEngine;

public class HoleSFXOnHole : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] private float volume = 1f;

    private HoleTrigger _hole;

    private void OnEnable()
    {
        Invoke(nameof(TryBind), 0.05f);
    }

    private void OnDisable()
    {
        Unbind();
    }

    private void TryBind()
    {
        // Ищем HoleTrigger в активной сцене (внутри загруженного LevelPrefab)
        _hole = FindFirstObjectByType<HoleTrigger>();
        if (_hole != null)
            _hole.OnHole += OnHole;
        else
            Debug.LogWarning("HoleSFXOnHole: HoleTrigger not found (level may not be loaded yet).");
    }

    private void Unbind()
    {
        if (_hole != null)
            _hole.OnHole -= OnHole;
        _hole = null;
    }

    private void OnHole()
    {
        if (SFXPlayer.Instance != null)
            SFXPlayer.Instance.PlayHole(volume);
    }
}
