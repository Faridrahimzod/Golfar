using System.Collections;
using UnityEngine;

public class HoleTrigger : MonoBehaviour
{
    [Header("Suction animation")]
    [SerializeField] private float pullDuration = 0.35f;   // сколько т€нем к центру (сек)
    [SerializeField] private float shrinkTo = 0.2f;        // во сколько раз уменьшить м€ч

    private bool completed;

    public System.Action OnHole;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (completed) return;
        if (!other.CompareTag("Ball")) return;

        var rb = other.attachedRigidbody;
        if (rb == null) return;


        completed = true;
        StartCoroutine(SuckIn(other.transform, rb));
    }

    private IEnumerator SuckIn(Transform ball, Rigidbody2D rb)
    {
        // Ѕлокируем физику, чтобы м€ч не прыгал от стен во врем€ анимации
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.simulated = false;

        // ≈сли на м€че есть управление Ч выключим
        var controller = ball.GetComponent<BallController>();
        if (controller != null) controller.enabled = false;

        Vector3 startPos = ball.position;
        Vector3 endPos = transform.position;

        Vector3 startScale = ball.localScale;
        Vector3 endScale = startScale * shrinkTo;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.0001f, pullDuration);

            
            float eased = t * t * (3f - 2f * t);

            ball.position = Vector3.Lerp(startPos, endPos, eased);
            ball.localScale = Vector3.Lerp(startScale, endScale, eased);

            yield return null;
        }

        ball.position = endPos;
        ball.localScale = endScale;

        OnHole?.Invoke();
    }
}
