using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class SquidMovement : MonoBehaviour
{
    public float horizontalSpeed = 4f;
    public float verticalSpeed = 3f;
    public float riseHeight = 1.5f;   // стандартная высота подъема
    public float fallDepth = 1f;      // глубина спуска
    public float pauseTime = 0;
    private bool isForceFalling = false;
    public float heightThreshold = 0.2f;
    public Transform player;

    [Header("Death")]
    public Sprite deadSprite;
    public float deathTime = 1.5f;
    public AudioClip deathSound;

    [Header("Animation")]
    public Sprite descendSprite;
    public float descendDuration = 0.5f;

    private Sprite defaultSprite;
    private float descendTimer = 0f;
    private bool isDescendingAnim = false;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private SquidMovement movement;

    private float startY;
    private bool goingUp = true;
    private bool wasGoingUp;
    private bool isPaused = false;
    private float pauseTimer = 0f;

    private int direction = 1;
    private float currentRiseHeight; // для динамического удвоения
    private bool isDead = false;

    private void OnBecameInvisible()
    {
        enabled = false;
    }

    private void OnBecameVisible()
    {
        enabled = true;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        movement = GetComponent<SquidMovement>();
        rb.gravityScale = 0f;

        defaultSprite = sr.sprite;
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

        startY = transform.position.y;
        currentRiseHeight = riseHeight;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isDead) return;

        if (collision.CompareTag("Player"))
        {
            Player player = collision.GetComponent<Player>();

            if (player != null)
            {
                if (player.starpower)
                {
                    Die();
                }
                else
                {
                    player.Hit();
                }
            }
        }
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        if (movement != null)
            movement.enabled = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        if (deadSprite != null)
            sr.sprite = deadSprite;

        PlaySound(deathSound);

        Destroy(gameObject, deathTime);
    }

    private void FixedUpdate()
    {
        wasGoingUp = goingUp;

        if (isDescendingAnim)
        {
            descendTimer -= Time.fixedDeltaTime;
            if (descendTimer <= 0f)
            {
                sr.sprite = defaultSprite;
                isDescendingAnim = false;
            }
        }

        if (isPaused)
        {
            rb.linearVelocity = Vector2.zero;

            pauseTimer -= Time.fixedDeltaTime;
            if (pauseTimer <= 0f)
            {
                isPaused = false;
                goingUp = true;

                // Определяем горизонтальное направление к игроку
                if (player != null)
                {
                    direction = (player.position.x > transform.position.x) ? 1 : -1;
                }

                // Если кальмар ниже игрока, удваиваем текущий подъём
                if (player != null && transform.position.y < player.position.y)
                {
                    currentRiseHeight = riseHeight;
                }
                else
                {
                    currentRiseHeight = riseHeight;
                }

                // Обновляем стартовую Y после спуска, чтобы следующий подъём был корректным
                startY = transform.position.y;
            }
            return;
        }

        float yDiff = transform.position.y - player.position.y;

        // Включаем ТОЛЬКО один раз
        if (!isForceFalling && yDiff > heightThreshold)
        {
            isForceFalling = true;
            goingUp = false; // сразу переводим в падение
        }

        // Выключаем только когда реально опустились ниже
        if (isForceFalling && yDiff < -0.2f)
        {
            isForceFalling = false;
        }

        Vector2 velocity = Vector2.zero;

        // Минимальная точка спуска
        float minBottomY = startY - fallDepth;

        // Вычисляем, куда спускаться
        float targetBottomY = minBottomY;
        if (player != null && player.position.y > transform.position.y)
        {
            targetBottomY = Mathf.Min(startY + currentRiseHeight - 0.5f, player.position.y - 1f);
            targetBottomY = Mathf.Max(targetBottomY, startY - fallDepth);
        }

        if (goingUp && !isForceFalling)
        {
            velocity.x = direction * horizontalSpeed;
            velocity.y = verticalSpeed;

            if (transform.position.y >= startY + currentRiseHeight)
            {
                goingUp = false;

                if (descendSprite != null)
                {
                    sr.sprite = descendSprite;
                    isDescendingAnim = true;
                    descendTimer = descendDuration;
                }
            }
        }
        else
        {
            velocity.x = 0f;
            velocity.y = -verticalSpeed;

            if (transform.position.y <= targetBottomY)
            {
                rb.linearVelocity = Vector2.zero;
                isPaused = true;
                pauseTimer = pauseTime;
                return;
            }
        }

        if (wasGoingUp && !goingUp)
        {
            if (!isDescendingAnim && descendSprite != null)
            {
                sr.sprite = descendSprite;
                isDescendingAnim = true;
                descendTimer = descendDuration;
            }
        }

        rb.linearVelocity = velocity;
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