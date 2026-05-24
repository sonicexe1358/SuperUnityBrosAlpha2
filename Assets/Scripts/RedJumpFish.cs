using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class RedJumpFish : MonoBehaviour
{
    public float jumpForce = 8f;

    public float minHorizontalForce = 2f;
    public float maxHorizontalForce = 5f;

    private Rigidbody2D rb;
    private bool hasJumped = false;
    private bool isDead = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        hasJumped = false; // важно при повторном использовании
        Jump();
    }

    private void Jump()
    {
        if (hasJumped) return;

        hasJumped = true;

        rb.linearVelocity = Vector2.zero;

        float vertical = jumpForce;

        float horizontal = Random.Range(minHorizontalForce, maxHorizontalForce);
        horizontal *= Random.value < 0.5f ? -1f : 1f;

        Vector2 force = new Vector2(horizontal, vertical);
        rb.AddForce(force, ForceMode2D.Impulse);

        if (horizontal > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else
            transform.localScale = new Vector3(-1, 1, 1);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isDead) return;

        if (collision.CompareTag("Player"))
        {
            Player player = collision.GetComponent<Player>();
            if (player == null) return;

            Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();

            bool isFalling = playerRb.linearVelocity.y < 0f;
            bool isAbove = player.transform.position.y > transform.position.y + 0.2f;

            if (player.starpower)
            {
                Die();
            }
            else if (isFalling && isAbove)
            {
                Die();

                playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, 8f);
            }
            else
            {
                player.Hit();
            }
        }
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 1f;

        GetComponent<Collider2D>().enabled = false;

        Destroy(gameObject, 1f);
    }
}