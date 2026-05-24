using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class PlatformDetector : MonoBehaviour
{
    public LinkedPlatforms manager;

    private Rigidbody2D rb;
    private Vector3 lastPos;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        lastPos = transform.position;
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
                manager.SetPlayerOnPlatform(rb);

                Vector3 delta = transform.position - lastPos;
                collision.transform.position += delta;

                return;
            }
        }
    }
}