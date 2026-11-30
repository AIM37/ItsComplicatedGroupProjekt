
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    private float speedMultiplier = 1f;
    [Header("Knockback")]
    [SerializeField] private float knockbackForce = 12f;
    [SerializeField] private float knockbackDuration = 0.2f;

    private Vector2 knockbackDirection;
    private float knockbackTimer;

    private Rigidbody2D rb;
    private Vector2 movement;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        movement = Vector2.zero;
        if (GameManager.Instance.GetMovementAllowed())
        {
            if (Keyboard.current == null) return;

            if (Keyboard.current.wKey.isPressed)
                movement.y += 1;

            if (Keyboard.current.sKey.isPressed)
                movement.y -= 1;

            if (Keyboard.current.aKey.isPressed)
                movement.x -= 1;

            if (Keyboard.current.dKey.isPressed)
                movement.x += 1;
        }
        movement = movement.normalized;
    }
    private void FixedUpdate()
    {
        if (knockbackTimer > 0f)
        {
            float progress = knockbackTimer / knockbackDuration;
            rb.linearVelocity = knockbackDirection * (knockbackForce * progress);
            knockbackTimer -= Time.fixedDeltaTime;
            return;
        }

        rb.linearVelocity = Vector2.zero;

        rb.MovePosition(
            rb.position + movement * moveSpeed * speedMultiplier * Time.fixedDeltaTime
        );
    }

    public void SetSpeedMultiplier(float multiplier)
    {
        speedMultiplier = Mathf.Max(0f, multiplier);
    }
    public void ApplyKnockback(Vector2 sourcePosition)
    {
        if (knockbackDuration <= 0f) return;

        Vector2 dir = rb.position - sourcePosition;
        knockbackDirection = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.right;
        knockbackTimer = knockbackDuration;
    }   
}
