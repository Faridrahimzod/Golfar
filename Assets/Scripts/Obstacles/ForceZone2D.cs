using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ForceZone2D : MonoBehaviour
{
    [Header("Force")]
    [SerializeField] private Vector2 direction = Vector2.right; // направление толчка
    [SerializeField, Min(0f)] private float force = 8f;         // сила (ускорение)
    [SerializeField, Min(0f)] private float maxSpeed = 12f;     // ограничение скорости

    [Header("Filter")]
    [SerializeField] private string ballTag = "Ball";

    [Header("Visual (optional)")]
    [SerializeField] private Transform arrow; // стрелка внутри (Visual)

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    private void OnValidate()
    {
        // Ќормализуем направление и обновл€ем стрелку в редакторе
        if (direction.sqrMagnitude < 0.0001f) direction = Vector2.right;
        direction = direction.normalized;

        UpdateArrowVisual();
    }

    private void Awake()
    {
        UpdateArrowVisual();
    }

    private bool IsBall(Collider2D other)
    {
        if (!string.IsNullOrEmpty(ballTag) && other.CompareTag(ballTag)) return true;
        return other.GetComponent<BallController>() != null;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!IsBall(other)) return;

        var rb = other.attachedRigidbody;
        if (rb == null) return;

        // “олкаем как "ускорение"
        rb.AddForce(direction * force, ForceMode2D.Force);

        // ќграничение максимальной скорости
        var v = rb.linearVelocity;
        float speed = v.magnitude;
        if (speed > maxSpeed)
            rb.linearVelocity = v.normalized * maxSpeed;
    }

    public void SetDirection(Vector2 dir)
    {
        if (dir.sqrMagnitude < 0.0001f) return;
        direction = dir.normalized;
        UpdateArrowVisual();
    }

    private void UpdateArrowVisual()
    {
        if (arrow == null) return;

        // ѕовернЄм стрелку по направлению
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        arrow.localRotation = Quaternion.Euler(0f, 0f, angle);
    }
}
