using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class TeleportPortal2D : MonoBehaviour
{
    [Header("Link")]
    [SerializeField] private TeleportPortal2D target; // второй телепорт

    [Header("Behaviour")]
    [SerializeField, Min(0f)] private float exitOffset = 0.35f;   // чтобы не по€вл€тьс€ внутри портала
    [SerializeField, Min(0f)] private float cooldown = 0.25f;     // защита от бесконечного телепорта

    [Header("Filter")]
    [SerializeField] private string ballTag = "Ball";

    private static readonly Dictionary<Rigidbody2D, float> NextAllowedTime = new();

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    private bool IsBall(Collider2D other)
    {
        if (!string.IsNullOrEmpty(ballTag) && other.CompareTag(ballTag)) return true;
        return other.GetComponent<BallController>() != null;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsBall(other)) return;
        if (target == null) return;

        var rb = other.attachedRigidbody;
        if (rb == null) return;

        float now = Time.time;
        if (NextAllowedTime.TryGetValue(rb, out float t) && now < t) return;

        Teleport(rb);
    }

    private void Teleport(Rigidbody2D rb)
    {
        // —охран€ем скорость
        Vector2 v = rb.linearVelocity;

        // ≈сли скорость почти нулева€ Ч просто переносим без "вылета"
        Vector2 dir = v.sqrMagnitude > 0.0001f ? v.normalized : Vector2.right;

        // “очка выхода чуть "вперед" по направлению движени€
        Vector2 exitPos = (Vector2)target.transform.position + dir * exitOffset;

        // ѕеренос
        rb.position = exitPos;

        // —охран€ем скорость, чтобы продолжал двигатьс€ так же
        rb.linearVelocity = v;

        //  улдаун на оба портала
        float next = Time.time + cooldown;
        NextAllowedTime[rb] = next;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (target == null) return;
        Gizmos.DrawLine(transform.position, target.transform.position);
    }
#endif
}
