using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SpringBumper2D : MonoBehaviour
{
    [Header("Bounce")]
    [SerializeField, Min(1f)] private float bounceMultiplier = 1.8f; // во сколько раз усилить отражение
    [SerializeField, Min(0f)] private float extraImpulse = 1.5f;     // дополнительный пинок
    [SerializeField, Min(0f)] private float minExitSpeed = 1.5f;     // если мяч еле ползет — всё равно вытолкнуть

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        var rb = collision.rigidbody;
        if (rb == null) return;

        // Находим нормаль столкновения (куда "наружу" от пружины)
        Vector2 normal = collision.GetContact(0).normal;

        // Текущая скорость мяча
        Vector2 v = rb.linearVelocity;

        // Отражаем скорость об поверхность и усиливаем
        Vector2 reflected = Vector2.Reflect(v, normal) * bounceMultiplier;

        // Добавим импульс вдоль нормали
        reflected += normal * extraImpulse;

        // Если всё равно медленно — выталкиваем минимум
        if (reflected.magnitude < minExitSpeed)
            reflected = normal * minExitSpeed;

        rb.linearVelocity = reflected;
    }
}
