using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public float moveDistance = 3f;
    public float speed = 1f;
    public bool moveVertical = false;

    private Vector3 startPos;
    private Vector3 endPos;
    private Rigidbody2D rb;

    private Vector3 lastPos;

    public Vector3 PlatformVelocity { get; private set; }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        startPos = transform.position;

        if (moveVertical)
            endPos = startPos + Vector3.up * moveDistance;
        else
            endPos = startPos + Vector3.right * moveDistance;

        lastPos = transform.position;
    }

    void FixedUpdate()
    {
        float t = Mathf.PingPong(Time.time * speed, 1f);
        t = Mathf.SmoothStep(0f, 1f, t);

        Vector3 newPos = Vector3.Lerp(startPos, endPos, t);
        rb.MovePosition(newPos);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.transform.CompareTag("Player"))
            return;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y < -0.5f)
            {
                Vector3 delta = transform.position - lastPos;
                collision.transform.position += delta;
                break;
            }
        }
    }

    void LateUpdate()
    {
        lastPos = transform.position;
    }
}