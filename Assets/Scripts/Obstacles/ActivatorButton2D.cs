using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ActivatorButton2D : MonoBehaviour
{
    public enum Mode { ToggleOnPress, HoldWhileBallOn }

    [Header("Targets")]
    [SerializeField] private DoorBarrier2D[] doors;

    [Header("Mode")]
    [SerializeField] private Mode mode = Mode.ToggleOnPress;

    [Header("Filter")]
    [SerializeField] private string ballTag = "Ball";

    [Header("Press Animation")]
    [SerializeField, Min(0f)] private float pressDepth = 0.12f;     // насколько “проседает” кнопка
    [SerializeField, Min(0.01f)] private float pressTime = 0.07f;   // время “вдавливания”
    [SerializeField, Min(0.01f)] private float releaseTime = 0.12f; // время возврата

    private int _insideCount;

    private Vector3 _baseLocalPos;
    private Coroutine _anim;

    private void Awake()
    {
        _baseLocalPos = transform.localPosition;
    }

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

        _insideCount++;

        // Анимация нажатия
        PlayPressAnimation();

        if (mode == Mode.ToggleOnPress)
            DoToggle();
        else
            DoOpen();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!IsBall(other)) return;

        _insideCount = Mathf.Max(0, _insideCount - 1);

        if (mode == Mode.HoldWhileBallOn && _insideCount == 0)
            DoClose();
    }

    private void PlayPressAnimation()
    {
        if (_anim != null) StopCoroutine(_anim);
        _anim = StartCoroutine(PressRoutine());
    }

    private IEnumerator PressRoutine()
    {
        Vector3 pressed = _baseLocalPos + Vector3.down * pressDepth;

        // Вдавливание
        float t = 0f;
        while (t < pressTime)
        {
            t += Time.deltaTime;
            float k = pressTime <= 0f ? 1f : Mathf.Clamp01(t / pressTime);
            transform.localPosition = Vector3.Lerp(_baseLocalPos, pressed, k);
            yield return null;
        }

        // Возврат
        t = 0f;
        while (t < releaseTime)
        {
            t += Time.deltaTime;
            float k = releaseTime <= 0f ? 1f : Mathf.Clamp01(t / releaseTime);
            transform.localPosition = Vector3.Lerp(pressed, _baseLocalPos, k);
            yield return null;
        }

        transform.localPosition = _baseLocalPos;
        _anim = null;
    }

    private void DoToggle()
    {
        if (doors == null) return;
        foreach (var d in doors) if (d != null) d.Toggle();
    }

    private void DoOpen()
    {
        if (doors == null) return;
        foreach (var d in doors) if (d != null) d.Open();
    }

    private void DoClose()
    {
        if (doors == null) return;
        foreach (var d in doors) if (d != null) d.Close();
    }
}
