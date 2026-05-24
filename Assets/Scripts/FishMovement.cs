using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class FishMovement : MonoBehaviour
{
    public float speed = 2f;
    public Vector2 direction = Vector2.left;

    public bool flipSprite = true;

    private Rigidbody2D rb;

    private void OnBecameInvisible()
    {
        enabled = false;
    }

    private void OnBecameVisible()
    {
        enabled = true;
    }

    private void Start()
    {
        if (GetComponent<SpriteRenderer>().isVisible)
        {
            enabled = true;
        }
        else
        {
            enabled = false;
        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = direction * speed;

        if (flipSprite)
        {
            if (direction.x > 0f)
                transform.localEulerAngles = new Vector3(0f, 180f, 0f);
            else if (direction.x < 0f)
                transform.localEulerAngles = Vector3.zero;
        }
    }
}