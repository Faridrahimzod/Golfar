using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;


[RequireComponent(typeof(Rigidbody2D))]
public class BallController : MonoBehaviour
{
    [Header("Power")]
    [SerializeField] private float powerMultiplier = 6f;     // множитель силы удара
    [SerializeField] private float maxDragDistance = 3f;     // максимум натяжения
    [SerializeField] private float minDragDistance = 0.1f;   // меньше - не удар
    [SerializeField] private float stopThreshold = 0.05f;    // мяч должен почти стоять

    [Header("Aim line")]
    [SerializeField] private LineRenderer aimLine;
    [SerializeField] private float aimLineZ = 0f;

    [Header("Input UX")]
    [SerializeField] private bool lockCursorWhileAiming = true; // фикс проблемы у стен/краёв экрана

    private Rigidbody2D rb;
    private Camera cam;

    private bool isDragging;
    private Vector2 dragVector; // текущее натяжение

    public System.Action OnShot;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = Camera.main;

        if (aimLine != null)
        {
            aimLine.enabled = false;
            aimLine.positionCount = 2;
        }
    }

    private void Update()
    {
        if (cam == null) return;

        // Пока мяч едет — прицеливание выключено
        if (!CanShoot())
        {
            StopAiming();
            return;
        }

        var mouse = Mouse.current;
        if (mouse == null) return;

        // Начали прицеливаться
        if (mouse.leftButton.wasPressedThisFrame)
        {
            if (IsPointerOverUI()) return;

            isDragging = true;
            dragVector = Vector2.zero;

            if (lockCursorWhileAiming)
            {
                // Лочим курсор, чтобы можно было тянуть бесконечно (не упираясь в край окна)
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }

            StartAiming();
        }

        // Тянем — накапливаем dragVector по движению мыши
        if (isDragging && mouse.leftButton.isPressed)
        {
            Vector2 deltaPixels = mouse.delta.ReadValue(); // движение мыши в пикселях за кадр
            Vector2 deltaWorld = PixelsToWorldDelta(deltaPixels);

            // Если мышь двигаем вправо, натяжение должно расти влево, поэтому минус
            dragVector -= deltaWorld;

            // Ограничиваем натяжение
            if (dragVector.magnitude > maxDragDistance)
                dragVector = dragVector.normalized * maxDragDistance;

            UpdateAimLine(dragVector);
        }

        // Отпустили — удар
        if (isDragging && mouse.leftButton.wasReleasedThisFrame)
        {
            isDragging = false;

            if (lockCursorWhileAiming)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }

            StopAiming();

            if (dragVector.magnitude < minDragDistance) return;

            rb.AddForce(dragVector * powerMultiplier, ForceMode2D.Impulse);
            OnShot?.Invoke();
        }
    }

    private bool CanShoot() => rb.linearVelocity.magnitude <= stopThreshold;

    // Переводим движение мыши (пиксели) в движение в мире
    private Vector2 PixelsToWorldDelta(Vector2 deltaPixels)
    {
        // Высота видимой области камеры в мире = 2*orthographicSize
        float worldPerPixelY = (cam.orthographicSize * 2f) / Screen.height;
        float worldPerPixelX = worldPerPixelY * cam.aspect;

        return new Vector2(deltaPixels.x * worldPerPixelX, deltaPixels.y * worldPerPixelY);
    }

    private void StartAiming()
    {
        if (aimLine == null) return;
        aimLine.enabled = true;
        aimLine.SetPosition(0, new Vector3(transform.position.x, transform.position.y, aimLineZ));
        aimLine.SetPosition(1, new Vector3(transform.position.x, transform.position.y, aimLineZ));
    }

    private void UpdateAimLine(Vector2 drag)
    {
        if (aimLine == null) return;

        Vector2 endPoint = (Vector2)transform.position - drag; // показываем натяжение назад
        aimLine.SetPosition(0, new Vector3(transform.position.x, transform.position.y, aimLineZ));
        aimLine.SetPosition(1, new Vector3(endPoint.x, endPoint.y, aimLineZ));
    }

    private void StopAiming()
    {
        isDragging = false;
        if (aimLine != null) aimLine.enabled = false;

        // На всякий случай вернём курсор, если что-то прервалось
        if (lockCursorWhileAiming && Cursor.lockState == CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }

}
