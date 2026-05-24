using UnityEngine;

public class Lakitu : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    private PlayerMovement playerMovement;

    [Header("Offsets")]
    public float idleOffset = 4f;
    public float walkOffset = 3f;
    public float runOffset = 6f;

    [Header("Movement")]
    public float baseSpeed = 3f;
    public float catchUpSpeed = 10f;

    [Header("Delay")]
    public float rightStartDelay = 0.4f;

    [Header("Smoothing")]
    public float stateLerpSpeed = 3f;

    [Header("Throw")]
    public GameObject eggPrefab;
    public Transform throwPoint;

    [Header("Sprites")]
    private SpriteRenderer sr;
    public Sprite normalSprite;
    public Sprite preThrowSprite;

    [Header("Timing")]
    public float preThrowTime = 1f;
    public float cooldownTime = 4f;
    private float throwTimer;
    private bool isPreparing;
    private bool isCooldown;

    [Header("State")]
    public bool isRetreating = false;
    public float retreatSpeed = 3f;

    [Header("Sound")]
    public AudioClip hitSound;

    private int side = 1;

    private bool prevMovingRight;
    private float rightTimer;

    private float rightBlend;

    private float moveBlend;
    private bool isVisible;

    private void Start()
    {
        if (player != null)
            playerMovement = player.GetComponent<PlayerMovement>();

        sr = GetComponent<SpriteRenderer>();
    }

    private void OnBecameVisible()
    {
        isVisible = true;
    }

    private void OnBecameInvisible()
    {
        isVisible = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        Player player = collision.gameObject.GetComponent<Player>();
        if (player == null)
            return;

        bool isStar = player.starpower;

        // сравнение позиций вместо нормалей
        bool hitFromAbove = player.transform.position.y > transform.position.y + 0.2f;

        // ⭐ звезда всегда убивает врага
        if (isStar)
        {
            DieFromHit(player.transform);
            return;
        }

        // 👇 только если реально сверху
        if (hitFromAbove)
        {
            DieFromHit(player.transform);
            return;
        }

        // иначе урон игроку
        player.Hit();
    }

    public void DieFromHit(Transform killer)
    {
        PlaySound(hitSound);

        GameManager.Instance.AddScore(100);

        EnemyDeathAnimation death = GetComponent<EnemyDeathAnimation>();
        if (death != null)
        {
            death.killDirection = killer.position.x < transform.position.x ? 1 : -1;
            death.enabled = true;
        }

        Destroy(gameObject, 3f);
    }

    private void Update()
    {
        if (!isVisible) return;
        if (player == null || playerMovement == null) return;

        if (isRetreating)
        {
            HandleRetreat();
            return;
        }

        float marioVelX = playerMovement.velocity.x;
        float marioSpeed = Mathf.Abs(marioVelX);

        bool movingRight = marioVelX > 0.1f;

        float targetBlend = (marioSpeed > playerMovement.moveSpeed + 0.1f) ? 1f : 0f;
        moveBlend = Mathf.Lerp(moveBlend, targetBlend, Time.deltaTime * stateLerpSpeed);

        float newX;

        if (movingRight)
        {
            if (!prevMovingRight)
                rightTimer = 0f;

            rightTimer += Time.deltaTime;
            prevMovingRight = true;

            if (rightTimer < rightStartDelay)
            {
                rightBlend = 0f;

                float targetXIdle = player.position.x + side * idleOffset;

                float delayT = Mathf.Clamp01(rightTimer / rightStartDelay);
                float speedFactor = 1f - Mathf.SmoothStep(0f, 1f, delayT);

                newX = Mathf.MoveTowards(
                    transform.position.x,
                    targetXIdle,
                    baseSpeed * speedFactor * Time.deltaTime
                );

                transform.position = new Vector2(newX, transform.position.y);
                return;
            }

            rightBlend = Mathf.MoveTowards(rightBlend, 1f, Time.deltaTime * 2f);

            float offset = Mathf.Lerp(walkOffset, runOffset, moveBlend);
            float targetX = player.position.x + offset;

            float smoothVel = marioVelX * rightBlend;

            newX = transform.position.x + smoothVel * Time.deltaTime;

            newX = Mathf.MoveTowards(
                newX,
                targetX,
                catchUpSpeed * Time.deltaTime
            );
        }
        else
        {
            prevMovingRight = false;
            rightTimer = 0f;
            rightBlend = 0f;

            float offset = Mathf.Lerp(walkOffset, runOffset, moveBlend);
            float targetX = player.position.x + side * idleOffset;

            newX = Mathf.MoveTowards(
                transform.position.x,
                targetX,
                baseSpeed * Time.deltaTime
            );

            if (Mathf.Abs(newX - targetX) < 0.1f)
            {
                side *= -1;
            }
        }

        transform.position = new Vector2(newX, transform.position.y);

        Vector3 scale = transform.localScale;

        if (movingRight)
            scale.x = -Mathf.Abs(scale.x);
        else
            scale.x = Mathf.Abs(scale.x);

        transform.localScale = scale;

        HandleThrowing();
    }

    private void HandleRetreat()
    {
        transform.position += Vector3.left * retreatSpeed * Time.deltaTime;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x);
        transform.localScale = scale;
    }

    private void HandleThrowing()
    {
        if (isRetreating) return;

        throwTimer += Time.deltaTime;

        if (!isPreparing && !isCooldown)
        {
            isPreparing = true;
            throwTimer = 0f;
            sr.sprite = preThrowSprite;
        }

        if (isPreparing && throwTimer >= preThrowTime)
        {
            ThrowEgg();
            isPreparing = false;
            isCooldown = true;
            throwTimer = 0f;
            sr.sprite = normalSprite;
        }

        if (isCooldown && throwTimer >= cooldownTime)
        {
            isCooldown = false;
            throwTimer = 0f;
        }
    }

    private void ThrowEgg()
    {
        if (eggPrefab == null || throwPoint == null) return;

        Instantiate(eggPrefab, throwPoint.position, Quaternion.identity);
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