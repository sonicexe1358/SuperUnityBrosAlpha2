using UnityEngine;

public class MovingPlatform2 : MonoBehaviour
{
    public float speed = 2f;
    public bool moveRight = true;

    private Rigidbody2D rb;
    private Camera cam;

    private Vector3 lastPos;
    public Vector3 PlatformVelocity { get; private set; }

    private bool isActivated = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        cam = Camera.main;

        lastPos = transform.position;
    }

    void FixedUpdate()
    {
        if (!isActivated)
        {
            PlatformVelocity = Vector3.zero;
            return;
        }

        Vector2 direction = moveRight ? Vector2.right : Vector2.left;
        Vector2 newPos = rb.position + direction * speed * Time.fixedDeltaTime;

        PlatformVelocity = (newPos - (Vector2)lastPos) / Time.fixedDeltaTime;

        rb.MovePosition(newPos);

        CheckCameraBounds();
    }

    void LateUpdate()
    {
        lastPos = transform.position;
    }

    void CheckCameraBounds()
    {
        float camHeight = cam.orthographicSize;
        float camWidth = camHeight * cam.aspect;

        float camX = cam.transform.position.x;

        float left = camX - camWidth;
        float right = camX + camWidth;

        float x = transform.position.x;

        if (x < left - 2f || x > right + 2f)
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y < -0.5f)
            {
                isActivated = true;
                break;
            }
        }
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
}