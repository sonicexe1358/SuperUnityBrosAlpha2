using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Hammer : MonoBehaviour
{
    [Header("Movement Settings")]
    public float throwForceX = 3f;
    public float throwForceY = 7f;

    [Header("Physics")]
    public float gravityScale = 2f;

    [Header("Rotation")]
    public float rotationSpeed = 360f;

    private Rigidbody2D rb;
    public float direction = 1f;


    private void OnTriggerEnter2D(Collider2D other)
    {
        Player player = other.GetComponent<Player>();

        if (player != null)
        {
            if (player.invincible || player.starpower)
                return;

            player.Hit();
        }
    }

    public void Launch()
    {
        rb.linearVelocity = new Vector2(throwForceX * direction, throwForceY);
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        rb.gravityScale = gravityScale;
    }

    private void Update()
    {
        HandleRotation();
    }

    private void HandleRotation()
    {
        transform.Rotate(0f, 0f, -rotationSpeed * Time.deltaTime);
    }
}