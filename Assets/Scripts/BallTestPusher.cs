using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class BallTestPusher : MonoBehaviour
{
    [SerializeField] private float impulse = 6f; // —ила толчка

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.dKey.wasPressedThisFrame) rb.AddForce(Vector2.right * impulse, ForceMode2D.Impulse);
        if (kb.aKey.wasPressedThisFrame) rb.AddForce(Vector2.left * impulse, ForceMode2D.Impulse);
        if (kb.wKey.wasPressedThisFrame) rb.AddForce(Vector2.up * impulse, ForceMode2D.Impulse);
        if (kb.sKey.wasPressedThisFrame) rb.AddForce(Vector2.down * impulse, ForceMode2D.Impulse);

        // Ѕыстрый сброс скорости
        if (kb.spaceKey.wasPressedThisFrame) rb.linearVelocity = Vector2.zero;
    }
    [SerializeField] private float maxSpeed = 12f; // ограничение скорости

    private void FixedUpdate()
    {
        // ќграничиваем скорость, чтобы м€ч не телепортировалс€ через коллайдеры
        if (rb.linearVelocity.magnitude > maxSpeed)
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
    }

}
