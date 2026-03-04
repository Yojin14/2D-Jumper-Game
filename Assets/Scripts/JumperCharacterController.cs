using UnityEngine;

/// <summary>
/// 2D Jumper character. Press Space to jump upward. Gravity pulls down. Direction is UP.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class JumperCharacterController : MonoBehaviour
{
    [Header("Jump")]
    [SerializeField] private float jumpForce = 12f;

    [Header("Steering")]
    [SerializeField] private float moveSpeed = 6f;

    [Header("Ground check")]
    [SerializeField] private LayerMask groundLayer = ~0;
    [SerializeField] private float groundCheckDistance = 0.1f;

    private Rigidbody2D _rb;
    private Collider2D _col;
    private bool _isGrounded;
    private float _highestY;

    /// <summary>Height in meters (highest Y reached). Use for score.</summary>
    public int ScoreMeters => Mathf.RoundToInt(_highestY);

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _col = GetComponent<Collider2D>();
        _rb.gravityScale = 1f;
        _rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        _highestY = transform.position.y;
    }

    private void Update()
    {
        if (transform.position.y > _highestY)
            _highestY = transform.position.y;
        CheckGrounded();
        if (Input.GetKeyDown(KeyCode.Space) && _isGrounded)
            Jump();
    }

    private void FixedUpdate()
    {
        float h = Input.GetAxisRaw("Horizontal");
        _rb.linearVelocity = new Vector2(h * moveSpeed, _rb.linearVelocity.y);
    }

    private void CheckGrounded()
    {
        Bounds b = _col.bounds;
        Vector2 origin = new Vector2(b.center.x, b.min.y);
        _isGrounded = Physics2D.Raycast(origin, Vector2.down, groundCheckDistance, groundLayer) ||
                     Physics2D.Raycast(origin + Vector2.right * (b.size.x * 0.4f), Vector2.down, groundCheckDistance, groundLayer) ||
                     Physics2D.Raycast(origin - Vector2.right * (b.size.x * 0.4f), Vector2.down, groundCheckDistance, groundLayer);
    }

    private void Jump()
    {
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, 0f);
        _rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }
}
