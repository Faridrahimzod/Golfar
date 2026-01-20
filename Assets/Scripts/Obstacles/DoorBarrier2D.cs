using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DoorBarrier2D : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private Vector2 openLocalOffset = new Vector2(0f, 2.0f);
    [SerializeField, Min(0.1f)] private float moveSpeed = 6f;

    [Header("Behaviour")]
    [SerializeField] private bool disableColliderWhenOpen = false;

    private Vector3 _closedLocalPos;
    private Vector3 _openLocalPos;
    private bool _isOpen;

    private Collider2D _col;

    private void Awake()
    {
        _col = GetComponent<Collider2D>();
        _closedLocalPos = transform.localPosition;
        _openLocalPos = _closedLocalPos + (Vector3)openLocalOffset;
    }

    private void Update()
    {
        Vector3 target = _isOpen ? _openLocalPos : _closedLocalPos;
        transform.localPosition = Vector3.MoveTowards(transform.localPosition, target, moveSpeed * Time.deltaTime);

        if (disableColliderWhenOpen && _col != null)
            _col.enabled = !_isOpen;
    }

    // Методы для кнопки:
    public void Open() => _isOpen = true;
    public void Close() => _isOpen = false;
    public void Toggle() => _isOpen = !_isOpen;

    // Удобно для инспектора/отладки
    public bool IsOpen => _isOpen;
}
