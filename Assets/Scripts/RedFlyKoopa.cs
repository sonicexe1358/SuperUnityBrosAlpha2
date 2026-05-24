using UnityEngine;
using System.Collections;

public class RedFlyKoopa : MonoBehaviour
{
    [Header("Sprites")]
    public Sprite shellSprite;
    public Sprite reviveSprite1;
    public Sprite reviveSprite2;

    [Header("Settings")]
    public float shellSpeed = 12f;
    public float walkSpeed = 2f;
    public float reviveDelay = 5f;
    public float blinkInterval = 0.3f;

    [Header("Sounds")]
    public AudioClip enterShellSound;
    public AudioClip hitShellSound;

    [Header("Edge Detection")]
    public Transform groundCheck;
    public float groundDistance = 0.2f;
    public LayerMask groundLayer;

    [Header("Flying")]
    public bool hasWings = true;
    public float flyHeight = 0.6f;
    public float flySpeed = 2f;

    [Header("Ground Check")]
    public float groundedDistance = 0.05f;

    private Vector3 startPos;

    private bool shelled;
    private bool pushed;
    private bool reviving;

    private SpriteRenderer spriteRenderer;
    private EntityMovement movement;
    private Rigidbody2D rb;
    private AnimatedSprite animSprite;

    private Vector2 lastDirection = Vector2.right;

    
    
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        movement = GetComponent<EntityMovement>();
        rb = GetComponent<Rigidbody2D>();
        animSprite = GetComponent<AnimatedSprite>();
        startPos = transform.position;
    }

    private void Update()
    {
        if (hasWings)
        {
            if (movement.enabled)
                movement.enabled = false;

            Fly();
            return;
        }

        if (!shelled && movement.enabled && IsGrounded())
        {
            CheckEdge();
        }
    }

    private bool IsGrounded()
    {
        RaycastHit2D hit = Physics2D.Raycast(groundCheck.position, Vector2.down, groundedDistance, groundLayer);
        return hit.collider != null;
    }

    private void Fly()
    {
        float y = Mathf.Sin(Time.time * flySpeed) * flyHeight;
        transform.position = new Vector3(transform.position.x, startPos.y + y, transform.position.z);
    }

    private void CheckEdge()
    {
        Vector2 direction = movement.direction;

        Vector2 origin = (Vector2)groundCheck.position + new Vector2(direction.x * 0.3f, 0f);

        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, groundDistance, groundLayer);

        if (!hit)
        {
            Flip();
        }
    }

    private void Flip()
    {
        movement.direction = new Vector2(-movement.direction.x, movement.direction.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!shelled && collision.gameObject.CompareTag("Player") && collision.gameObject.TryGetComponent(out Player player))
        {
            if (player.starpower)
            {
                Hit();
                GameManager.Instance.AddScore(200);
            }
            else if (collision.transform.DotTest(transform, Vector2.down))
            {
                if (hasWings)
                {
                    LoseWings();
                }
                else
                {
                    EnterShell();
                }
                GameManager.Instance.AddJumpCombo();
            }
            else
            {
                player.Hit();
            }
        }
        else if (shelled && pushed)
        {
            if (collision.gameObject.TryGetComponent(out Koopa koopa))
            {
                koopa.Hit();
                GameManager.Instance.AddShellCombo();
            }
            else if (collision.gameObject.TryGetComponent(out Goomba goomba))
            {
                goomba.DieFromHit(transform);
                GameManager.Instance.AddShellCombo();
            }
            else if (collision.gameObject.TryGetComponent(out RedKoopa redKoopa))
            {
                redKoopa.Hit();
                GameManager.Instance.AddShellCombo();
            }
            else if (collision.gameObject.TryGetComponent(out RedFlyKoopa redFlyKoopa))
            {
                redFlyKoopa.Hit();
                GameManager.Instance.AddShellCombo();
            }
            else if (collision.gameObject.TryGetComponent(out PiranhaPlant plant))
            {
                plant.Die();
                GameManager.Instance.AddShellCombo();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (shelled && other.CompareTag("Player") && other.TryGetComponent(out Player player))
        {
            if (pushed && other.transform.DotTest(transform, Vector2.down))
            {
                StopShell();
                GameManager.Instance.AddJumpCombo();
                GameManager.Instance.ResetShellCombo();
                return;
            }

            if (!pushed)
            {
                Vector2 direction = new Vector2(transform.position.x - other.transform.position.x, 0f);
                PushShell(direction);
                GameManager.Instance.AddScore(500);
            }
            else
            {
                if (player.starpower)
                {
                    Hit();
                }
                else
                {
                    player.Hit();
                }
            }
        }
        else if (pushed)
        {
            if (other.TryGetComponent<Koopa>(out Koopa koopa))
            {
                koopa.Hit();
                GameManager.Instance.AddShellCombo();
            }
            else if (other.TryGetComponent<Goomba>(out Goomba goomba))
            {
                goomba.DieFromHit(transform);
                GameManager.Instance.AddShellCombo();
            }
            else if (other.TryGetComponent<RedKoopa>(out RedKoopa redKoopa))
            {
                redKoopa.Hit();
                GameManager.Instance.AddShellCombo();
            }
            else if (other.TryGetComponent<RedFlyKoopa>(out RedFlyKoopa redFlyKoopa))
            {
                redFlyKoopa.Hit();
                GameManager.Instance.AddShellCombo();
            }
            else if (other.TryGetComponent<PiranhaPlant>(out PiranhaPlant plant))
            {
                plant.Die();
                GameManager.Instance.AddShellCombo();
            }
        }
        else if (!shelled && other.gameObject.layer == LayerMask.NameToLayer("Shell"))
        {
            Hit();
            GameManager.Instance.AddShellCombo();
        }
    }

    private void LoseWings()
    {
        hasWings = false;

        PlaySound(enterShellSound);

        rb.linearVelocity = Vector2.zero;

        movement.speed = walkSpeed;
        movement.enabled = true;

        rb.isKinematic = false;
    }

    private void EnterShell()
    {
        PlaySound(enterShellSound);

        shelled = true;
        spriteRenderer.sprite = shellSprite;

        lastDirection = movement.direction;

        if (animSprite != null) animSprite.enabled = false;

        movement.enabled = false;

        rb.linearVelocity = Vector2.zero;
        rb.isKinematic = true;

        gameObject.layer = LayerMask.NameToLayer("Enemies");

        if (!pushed && !reviving)
            StartCoroutine(ReviveCoroutine());
    }

    private void PushShell(Vector2 direction)
    {
        PlaySound(hitShellSound);
        pushed = true;

        rb.isKinematic = false;

        movement.direction = direction.normalized;
        movement.speed = shellSpeed;
        movement.enabled = true;

        gameObject.layer = LayerMask.NameToLayer("Shell");
    }

    private void StopShell()
    {
        PlaySound(hitShellSound);
        pushed = false;

        movement.enabled = false;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.isKinematic = true;

        gameObject.layer = LayerMask.NameToLayer("Enemies");

        if (shelled && !reviving)
            StartCoroutine(ReviveCoroutine());
    }

    private IEnumerator ReviveCoroutine()
    {
        reviving = true;

        float timer = 0f;
        while (timer < reviveDelay)
        {
            if (pushed)
            {
                reviving = false;
                yield break;
            }

            timer += Time.deltaTime;
            yield return null;
        }

        if (animSprite != null) animSprite.enabled = false;

        int blinkCount = 6;
        for (int i = 0; i < blinkCount; i++)
        {
            if (pushed)
            {
                reviving = false;
                yield break;
            }

            spriteRenderer.sprite = (i % 2 == 0) ? reviveSprite1 : reviveSprite2;
            yield return new WaitForSeconds(blinkInterval);
        }

        shelled = false;
        reviving = false;

        movement.speed = walkSpeed;
        movement.direction = lastDirection;
        movement.enabled = true;

        rb.isKinematic = false;

        if (animSprite != null) animSprite.enabled = true;

        gameObject.layer = LayerMask.NameToLayer("Enemies");
    }
    public void Hit()
    {
        PlaySound(hitShellSound);
        hasWings = false;
        movement.enabled = false;
        if (animSprite != null) animSprite.enabled = false;
        GetComponent<EnemyDeathAnimation>().enabled = true;
        Destroy(gameObject, 3f);
    }

    private void OnBecameInvisible()
    {
        if (pushed)
            Destroy(gameObject);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null) return;

        GameObject tempAudio = new GameObject("TempSound");
        tempAudio.transform.position = transform.position;

        AudioSource src = tempAudio.AddComponent<AudioSource>();
        src.clip = clip;
        src.spatialBlend = 0f;
        src.volume = 1f;
        src.Play();

        Destroy(tempAudio, clip.length);
    }
}