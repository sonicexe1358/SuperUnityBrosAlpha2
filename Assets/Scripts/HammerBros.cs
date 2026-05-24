using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class HammerBros : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float moveDistance = 1f;
    private float fallTimer;
    private float startPosY;
    private float dropStartY;
    public float dropDistance = 1.2f;

    private Transform player;
    private Collider2D col;
    private Rigidbody2D rb;
    private Vector2 startPos;
    private bool movingRight = true;

    [Header("Jump Settings")]
    public float jumpForce = 7f;
    private bool isJumping;

    [Header("Jump Check")]
    public float verticalCheckDistance = 1.5f;

    [Header("AI Settings")]
    public float decisionDelay = 1.5f;

    [Header("Fall Settings")]
    public LayerMask platformLayer;
    public LayerMask groundLayer;
    public Transform groundCheck;
    public float groundCheckDistance = 1.1f;
    public bool allowFall = false;

    [Header("Hammer Throw")]
    public GameObject hammerPrefab;
    public Transform throwPoint;
    public Sprite[] walkWithHammerSprites;
    public float minThrowDelay = 1.5f;
    public float maxThrowDelay = 3.5f;
    public float holdTime = 1f;
    private AnimatedSprite anim;
    private Sprite[] normalSprites;
    private bool isThrowing;
    private Coroutine throwRoutine;

    [Header("Death Settings")]
    public Sprite deadSprite;
    private SpriteRenderer sr;
    private bool isDead;
    public AudioClip deathSound;

    private bool isVisible;

    private void OnBecameVisible()
    {
        isVisible = true;
    }

    private void OnBecameInvisible()
    {
        isVisible = false;
        rb.linearVelocity = Vector2.zero;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        anim = GetComponent<AnimatedSprite>();
        sr = GetComponent<SpriteRenderer>();
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    private void Start()
    {
        startPosY = transform.position.y;
        startPos = rb.position;
        StartCoroutine(AI());
        normalSprites = anim.sprites;
        throwRoutine = StartCoroutine(ThrowLoop());
    }

    private void FixedUpdate()
    {
        if (isDead) return;
        if (!isVisible) return;

        Move();
        LookAtPlayer();
        HandleJump();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            Player player = collision.gameObject.GetComponent<Player>();
            if (player == null) return;

            if (player.starpower)
            {
                Die();
                GameManager.Instance.AddScore(1000);
                return;
            }

            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    Die();
                    GameManager.Instance.AddScore(100);
                    return;
                }
            }

            player.Hit();
        }
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        PlaySound(deathSound);

        StopAllCoroutines();

        anim.enabled = false;
        sr.sprite = deadSprite;

        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 3f;

        col.enabled = false;
        enabled = false;

        rb.linearVelocity = new Vector2(0, -2f);
    }

    private IEnumerator ThrowLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minThrowDelay, maxThrowDelay));

            yield return StartCoroutine(ThrowHammerRoutine());
        }
    }

    private IEnumerator ThrowHammerRoutine()
    {
        isThrowing = true;

        anim.sprites = walkWithHammerSprites;
        anim.ResetAnimation();

        yield return new WaitForSeconds(holdTime);

        if (hammerPrefab != null && throwPoint != null && player != null)
        {
            GameObject hammer = Instantiate(hammerPrefab, throwPoint.position, Quaternion.identity);

            float dir = Mathf.Sign(player.position.x - transform.position.x);

            Hammer h = hammer.GetComponent<Hammer>();
            h.direction = dir;
            h.Launch();
        }

        anim.sprites = normalSprites;
        anim.ResetAnimation();

        isThrowing = false;
    }

    private void Move()
    {
        float direction = movingRight ? 1f : -1f;
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);

        if (movingRight && rb.position.x >= startPos.x + moveDistance)
        {
            movingRight = false;
        }
        else if (!movingRight && rb.position.x <= startPos.x - moveDistance)
        {
            movingRight = true;
        }
    }
    private IEnumerator AI()
    {
        while (true)
        {
            ChooseAction();
            yield return new WaitForSeconds(decisionDelay);
        }
    }

    private void ChooseAction()
    {
        int action = Random.Range(0, 2);

        switch (action)
        {
            case 0:
                TryJump();
                break;

            case 1:
                bool onGround = IsOnGround();

                if (onGround)
                {
                    allowFall = false;
                    return;
                }

                if (HasPlatformBelow())
                {
                    allowFall = true;
                    fallTimer = 0.1f;
                    dropStartY = transform.position.y;
                }
                break;
        }
    }

    private void TryJump()
    {
        if (Mathf.Abs(rb.linearVelocity.y) < 0.1f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    private bool HasPlatformBelow()
    {
        return Physics2D.Raycast(
            groundCheck.position,
            Vector2.down,
            groundCheckDistance,
            platformLayer
        );
    }

    private bool IsOnGround()
    {
        return Physics2D.OverlapBox(
            groundCheck.position,
            new Vector2(0.2f, 0.1f),
            0f,
            groundLayer
        );
    }

    private void HandleJump()
    {
        if (IsOnGround())
        {
            allowFall = false;

            Physics2D.IgnoreLayerCollision(
                gameObject.layer,
                LayerMask.NameToLayer("Default"),
                false
            );

            return;
        }

        bool ignore = false;

        if (rb.linearVelocity.y > 0.1f)
        {
            ignore = true;
        }

        if (allowFall)
        {
            ignore = true;

            fallTimer -= Time.fixedDeltaTime;

            if (fallTimer <= 0f)
            {
                if (transform.position.y < dropStartY - dropDistance && rb.linearVelocity.y <= 0)
                {
                    allowFall = false;
                }
            }
        }

        Physics2D.IgnoreLayerCollision(
            gameObject.layer,
            LayerMask.NameToLayer("Default"),
            ignore
        );
    }

    private void LookAtPlayer()
    {
        if (player == null) return;

        float diff = player.position.x - transform.position.x;

        if (Mathf.Abs(diff) < 0.05f) return;

        if (diff > 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(
                groundCheck.position,
                groundCheck.position + Vector3.down * groundCheckDistance
            );
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null) return;

        GameObject temp = new GameObject("TempAudio");
        temp.transform.position = transform.position;

        AudioSource src = temp.AddComponent<AudioSource>();
        src.clip = clip;
        src.spatialBlend = 0f;
        src.Play();

        Destroy(temp, clip.length);
    }
}