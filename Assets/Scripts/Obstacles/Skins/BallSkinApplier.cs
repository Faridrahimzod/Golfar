using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class BallSkinApplier : MonoBehaviour
{
    [SerializeField] private SkinDatabase database;

    [Header("Reference")]
    [SerializeField] private CircleCollider2D ballCollider; // коллайдер с объекта Ball (родителя)

    private SpriteRenderer _sr;
    private Vector3 _baseLocalScale;

    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();

        if (database == null)
            database = Resources.Load<SkinDatabase>("SkinDatabase");

        _baseLocalScale = transform.localScale;

        if (ballCollider == null)
            ballCollider = GetComponentInParent<CircleCollider2D>();

        Apply();
    }

    public void Apply()
    {
        if (_sr == null || database == null || database.skins == null || database.skins.Count == 0)
            return;

        string selectedId = SkinService.GetSelectedId();

        BallSkin chosen = null;
        foreach (var s in database.skins)
        {
            if (s != null && s.id == selectedId && s.sprite != null)
            {
                chosen = s;
                break;
            }
        }

        if (chosen == null) chosen = database.skins[0];
        if (chosen == null || chosen.sprite == null) return;

        _sr.sprite = chosen.sprite;

        NormalizeToCollider(chosen);
    }

    private void NormalizeToCollider(BallSkin skin)
    {
        if (ballCollider == null || _sr.sprite == null) return;

        float desiredWorldDiameter = (ballCollider.radius * 2f) * ballCollider.transform.lossyScale.x;

        float spriteDiameter = Mathf.Max(_sr.sprite.bounds.size.x, _sr.sprite.bounds.size.y);
        if (spriteDiameter <= 0.0001f) return;

        float k = desiredWorldDiameter / spriteDiameter;

        float mul = Mathf.Clamp(skin.visualScale, 0.5f, 20f);
        transform.localScale = _baseLocalScale * k * mul;
    }
}
