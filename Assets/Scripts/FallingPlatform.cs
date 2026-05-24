using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class FallingPlatform : MonoBehaviour
{
    public float fallSpeed = 2f;

    private Rigidbody2D rb;
    private Vector3 lastPos;

    private bool playerOnTop;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        lastPos = transform.position;
    }

    void FixedUpdate()
    {
        if (playerOnTop)
        {
            Vector2 newPos = rb.position + Vector2.down * fallSpeed * Time.fixedDeltaTime;
            rb.MovePosition(newPos);
        }

        playerOnTop = false;
    }

    void LateUpdate()
    {
        lastPos = transform.position;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.transform.CompareTag("Player"))
            return;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y < -0.5f)
            {
                playerOnTop = true;

                // 🔥 ВОТ ЭТО ГЛАВНОЕ
                Vector3 delta = transform.position - lastPos;
                collision.transform.position += delta;

                return;
            }
        }
    }
}