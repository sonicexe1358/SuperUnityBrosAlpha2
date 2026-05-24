using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EntityMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 1f;
    public Vector2 direction = Vector2.left;

    [Header("Physics Settings")]
    public bool usePhysics = true;

    [Header("Sprite Settings")]
    public bool flipSprite = true;

    [Header("Mario Gravity")]
    public float gravityMultiplier = 1f;
    public float fallMultiplier = 3f;

    [Header("Bouncing Settings")]
    public bool alwaysBounce = false;
    public float bounceVelocity = 8f;

    [Header("Raycast Settings")]
    public float raycastDistance = 0.375f;

    private Rigidbody2D rb;
    private Vector2 velocity;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        enabled = false;
    }

    private void OnBecameVisible()
    {
        enabled = true;

        if (alwaysBounce)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, bounceVelocity);
        }
    }
    private void OnBecameInvisible() => enabled = false;

    private void OnEnable() => rb.WakeUp();

    private void OnDisable()
    {
        rb.linearVelocity = Vector2.zero;
        rb.Sleep();
    }

    private void FixedUpdate()
    {
        if (usePhysics)
        {
            rb.linearVelocity = new Vector2(direction.x * speed, rb.linearVelocity.y);

            if (rb.linearVelocity.y < 0)
            {
                rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
            }

            if (alwaysBounce && rb.Raycast(Vector2.down, raycastDistance))
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, bounceVelocity);
            }

            if (rb.Raycast(direction, raycastDistance))
            {
                direction = -direction;
            }
        }
        else
        {
            velocity.x = direction.x * speed;

            float gravity = Physics2D.gravity.y * gravityMultiplier;

            if (velocity.y < 0)
                gravity *= fallMultiplier;

            velocity.y += gravity * Time.fixedDeltaTime;

            rb.MovePosition(rb.position + velocity * Time.fixedDeltaTime);

            if (alwaysBounce && rb.Raycast(Vector2.down, raycastDistance))
            {
                velocity.y = bounceVelocity;
            }

            if (rb.Raycast(direction, raycastDistance))
            {
                direction = -direction;
            }
        }

        if (flipSprite)
        {
            if (direction.x > 0f)
                transform.localEulerAngles = new Vector3(0f, 180f, 0f);
            else if (direction.x < 0f)
                transform.localEulerAngles = Vector3.zero;
        }
    }
}