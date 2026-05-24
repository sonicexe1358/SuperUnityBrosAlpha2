using UnityEngine;

public class VerticalPlatform : MonoBehaviour
{
    public float speed = 2f;
    public bool moveUp = false;
    public float spawnOffset = 1f;

    private Rigidbody2D rb;
    private Camera cam;

    private Vector3 lastPosition;
    public Vector3 PlatformVelocity { get; private set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        cam = Camera.main;

        lastPosition = transform.position;
    }

    void FixedUpdate()
    {
        if (!IsVisibleFromSide()) return;

        Vector2 direction = moveUp ? Vector2.up : Vector2.down;
        Vector2 newPos = rb.position + direction * speed * Time.fixedDeltaTime;

        PlatformVelocity = (newPos - (Vector2)lastPosition) / Time.fixedDeltaTime;

        rb.MovePosition(newPos);

        lastPosition = newPos;

        CheckCameraBounds();
    }

    bool IsVisibleFromSide()
    {
        float camHeight = cam.orthographicSize;
        float camWidth = camHeight * cam.aspect;

        float camX = cam.transform.position.x;

        float left = camX - camWidth;
        float right = camX + camWidth;

        float x = transform.position.x;

        return x > left && x < right;
    }

    void CheckCameraBounds()
    {
        float camHeight = cam.orthographicSize;
        float camY = cam.transform.position.y;

        float bottom = camY - camHeight;
        float top = camY + camHeight;

        Vector3 pos = transform.position;

        if (!moveUp && pos.y < bottom)
        {
            pos.y = top + spawnOffset;
            transform.position = pos;
        }

        if (moveUp && pos.y > top)
        {
            pos.y = bottom - spawnOffset;
            transform.position = pos;
        }
    }
}