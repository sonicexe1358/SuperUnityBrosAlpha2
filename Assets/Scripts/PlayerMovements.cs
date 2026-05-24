using UnityEngine;
using System.Collections;
public class PlayerMovement : MonoBehaviour
{
    private Camera _camera;
    private Rigidbody2D _rigidbody;
    private Collider2D _collider;
    private AnimatedSprite animatedSprite;

    private float inputAxis;
    public Vector2 velocity;
    private bool autoMove = false;
    private float autoMoveDirection = 1f;

    public float moveSpeed = 7f;
    public float runSpeed = 10f;
    public float accel = 12f;
    public float decel = 16f;
    public float skidDecel = 60f;

    public float maxJumpHeight = 4f;
    public float maxJumpTime = 1.10f;
    public float maxFallSpeed = -20f;
    public float lowJumpMultiplier = 3f;
    public float highJumpMultiplier = 0.90f;
    private float animationSpeedFactor = 0f;
    public float animationAccel = 3f;

    public int facingDirection = 1;
    private bool isInPipe = false;

    [Header("Sounds")]
    public AudioClip slideSound;
    public AudioClip smallJumpSound;
    public AudioClip bigJumpSound;
    public AudioClip fireballSound;
    private AudioSource audioSource;

    private bool wasSliding = false;
    [HideInInspector]
    public Player player;

    [Header("Fireball")]
    public GameObject fireballPrefab;
    public Transform firePoint;
    public float fireCooldown = 0.4f;
    private float fireTimer;

    [Header("Fireball Limit")]
    public int maxFireballs = 2;
    private int currentFireballs = 0;

    [Header("Crouch Settings")]
    public bool canCrouch = true;
    public float crouchDecel = 10f;
    [HideInInspector] public bool crouching = false;
    [HideInInspector] public bool crouchJumping = false;
    private bool crouchKeyHeld => Input.GetKey(KeyCode.S);

    [Header("Vine Climbing")]
    public bool onVine = false;
    public bool climbing = false;
    [HideInInspector] public Transform currentVine;
    public float climbSpeed = 4f;
    public float vineJumpDelay = 0.2f;
    private float horizontalHeldTime = 0f;

    [Header("Water")]
    public bool inWater = false;
    public float waterGravityMultiplier = 0.4f;
    public float swimForce = 8f;
    public AudioClip swimSound;

    [Header("Water Jump Tuning")]
    public float swimHoldMultiplier = 0.8f;

    [HideInInspector] public bool gravityLocked = false;

    public float jumpForce => (2f * maxJumpHeight) / (maxJumpTime / 2f);
    public float gravity => (-2f * maxJumpHeight) / Mathf.Pow((maxJumpTime / 2f), 2);

    public bool grounded { get; private set; }
    public bool onWaterGround { get; private set; }
    public bool jumping { get; set; }
    public bool running =>
        Mathf.Abs(velocity.x) > 0.25f || Mathf.Abs(inputAxis) > 0.25f;

    public bool sliding =>
        (inputAxis > 0f && velocity.x < 0f) ||
        (inputAxis < 0f && velocity.x > 0f);

    public bool shooting = false;
    public bool inputLocked = false;
    public float bounceLockTimer = 0f;
    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _collider = GetComponent<Collider2D>();
        _camera = Camera.main;
        animatedSprite = GetComponentInChildren<AnimatedSprite>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        player = GetComponent<Player>();
    }

    private void OnEnable()
    {
        _rigidbody.isKinematic = false;
        _collider.enabled = true;
        velocity = Vector2.zero;
        jumping = false;
    }

    private void OnDisable()
    {
        _rigidbody.isKinematic = true;
        _collider.enabled = false;
        velocity = Vector2.zero;
        jumping = false;
    }

    public void StartAutoMove(float direction)
    {
        inputLocked = true;
        autoMove = true;
        autoMoveDirection = Mathf.Sign(direction);
    }

    public void StopAutoMove()
    {
        autoMove = false;
        inputLocked = false;
    }

    private void Update()
    {
        if (onVine)
        {
            float horizontalInput = Input.GetAxisRaw("Horizontal");
            float verticalInput = Input.GetAxisRaw("Vertical");

            if (Mathf.Abs(horizontalInput) > 0.1f)
            {
                if (horizontalInput > 0 && facingDirection != 1)
                {
                    facingDirection = 1;
                    transform.eulerAngles = Vector3.zero;
                }
                else if (horizontalInput < 0 && facingDirection != -1)
                {
                    facingDirection = -1;
                    transform.eulerAngles = new Vector3(0f, 180f, 0f);
                }

                horizontalHeldTime += Time.deltaTime;

                if (horizontalHeldTime >= vineJumpDelay)
                {
                    climbing = false;
                    onVine = false;
                    velocity.x = horizontalInput * moveSpeed;
                    horizontalHeldTime = 0f;
                }
            }
            else
            {
                horizontalHeldTime = 0f;
            }

            if (climbing)
            {
                Vector3 pos = transform.position;
                pos.x = currentVine.position.x;
                transform.position = pos;

                velocity.y = verticalInput * climbSpeed;
                grounded = false;
                return;
            }
        }

        bounceLockTimer -= Time.deltaTime;
        if (inputLocked && !autoMove)
        {
            velocity.x = 0f;
            return;
        }

        fireTimer -= Time.deltaTime;

        if(player != null && player.fire && Input.GetKeyDown(KeyCode.LeftShift) && fireTimer <= 0f)
        {
            ShootFireball();
            fireTimer = fireCooldown;
        }

        if (!isInPipe)
        {
            HorizontalMovement();
            HandleCrouch();
        }


        grounded = _rigidbody.Raycast(Vector2.down);

        if (inWater)
        {
            SwimMovement();
        }
        else if (grounded)
        {
            GroundedMovement();
        }

        ApplyGravity();
        UpdateAnimationSpeed();
        HandleSlideSound();
    }

    private void HandleCrouch()
    {
        if (inputLocked || autoMove)
        {
            crouching = false;
            crouchJumping = false;
            return;
        }

        if (!canCrouch || player.small)
        {
            crouching = false;
            crouchJumping = false;
            return;
        }

        if (crouchKeyHeld)
        {
            if (grounded)
            {
                crouching = true;
                crouchJumping = false;

                velocity.x = Mathf.MoveTowards(velocity.x, 0f, crouchDecel * Time.deltaTime);
            }
            else if (!grounded && velocity.y > 0f)
            {
                crouching = false;
                crouchJumping = true;
            }
        }
        else
        {
            crouching = false;

            if (grounded)
                crouchJumping = false;
        }
    }

    private void ShootFireball()
    {
        if (player == null || !player.fire) return;
        if (fireballPrefab == null || firePoint == null) return;

        if (currentFireballs >= maxFireballs)
            return;

        GameObject fireball = Instantiate(fireballPrefab, firePoint.position, Quaternion.identity);

        currentFireballs++;

        Vector3 scale = fireball.transform.localScale;
        scale.x = facingDirection;
        fireball.transform.localScale = scale;

        Collider2D playerCol = GetComponent<Collider2D>();
        Collider2D ballCol = fireball.GetComponent<Collider2D>();

        Physics2D.IgnoreCollision(playerCol, ballCol);

        ballCol.enabled = false;
        StartCoroutine(EnableFireballCollider(ballCol));

        fireball.GetComponent<Fireball>().SetOwner(this);

        StartCoroutine(DoShootAnimation());

        PlayFireballSound();
    }

    private IEnumerator DoShootAnimation()
    {
        shooting = true;
        yield return new WaitForSeconds(0.1f);
        shooting = false;
    }

    private void PlayFireballSound()
    {
        if (fireballSound == null) return;

        GameObject tempAudio = new GameObject("TempFireballSound");
        tempAudio.transform.position = transform.position;

        AudioSource src = tempAudio.AddComponent<AudioSource>();
        src.clip = fireballSound;
        src.spatialBlend = 0f;
        src.volume = 1f;
        src.Play();

        Destroy(tempAudio, fireballSound.length);
    }
    private void HorizontalMovement()
    {
        if (autoMove)
        {
            velocity.x = moveSpeed * autoMoveDirection;
            return;
        }

        if (crouching && !crouchJumping)
            return;

        inputAxis = Input.GetAxis("Horizontal");
        float targetSpeed;

        if (inWater)
        {
            if (onWaterGround)
            {
                targetSpeed = moveSpeed * 0.5f;
            }
            else
            {
                targetSpeed = moveSpeed * 0.85f;
            }
        }
        else
        {
            targetSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : moveSpeed;
        }

        if (inputAxis != 0)
        {
            if (!grounded && Mathf.Sign(inputAxis) != Mathf.Sign(velocity.x))
                velocity.x = Mathf.MoveTowards(velocity.x, inputAxis * targetSpeed, skidDecel * 0.2f * Time.deltaTime);
            else if (Mathf.Sign(inputAxis) != Mathf.Sign(velocity.x) && Mathf.Abs(velocity.x) > 0.1f)
                velocity.x = Mathf.MoveTowards(velocity.x, inputAxis * targetSpeed, skidDecel * Time.deltaTime);
            else
                velocity.x = Mathf.MoveTowards(velocity.x, inputAxis * targetSpeed, accel * Time.deltaTime);
        }
        else
        {
            velocity.x = Mathf.MoveTowards(velocity.x, 0f, decel * Time.deltaTime);
        }

        if (grounded)
        {
            if (inputAxis > 0 && facingDirection != 1)
            {
                facingDirection = 1;
                transform.eulerAngles = Vector3.zero;
            }
            else if (inputAxis < 0 && facingDirection != -1)
            {
                facingDirection = -1;
                transform.eulerAngles = new Vector3(0f, 180f, 0f);
            }
        }
    }

    private void GroundedMovement()
    {
        if (bounceLockTimer > 0f)
            return;

        if (!inWater)
        {
            velocity.y = Mathf.Max(velocity.y, 0f);
        }
        jumping = velocity.y > 0f;

        if (!inputLocked && Input.GetButtonDown("Jump"))
        {

            velocity.y = jumpForce;
            jumping = true;

            PlayJumpSound();
        }
    }

    private void SwimMovement()
    {
        if (inputLocked) return;

        if (Input.GetButtonDown("Jump"))
        {
            velocity.y = swimForce;

            if (swimSound != null)
                audioSource.PlayOneShot(swimSound);
        }

        if (Input.GetButton("Jump") && velocity.y > 0)
        {
            velocity.y *= 0.95f;
        }
    }

    private void ApplyGravity()
    {
        if (gravityLocked)
            return;

        bool jumpHeld = Input.GetButton("Jump");
        float mult = jumpHeld && velocity.y > 0 ? highJumpMultiplier : lowJumpMultiplier;

        float finalGravity = gravity;

        if (inWater)
            finalGravity *= waterGravityMultiplier;

        velocity.y += finalGravity * mult * Time.deltaTime;
        velocity.y = Mathf.Max(velocity.y, maxFallSpeed);
    }

    private void FixedUpdate()
    {
        if (isInPipe)
            return;

        if (climbing)
        {
            _rigidbody.MovePosition(_rigidbody.position + new Vector2(0f, velocity.y) * Time.fixedDeltaTime);
            return;
        }

        Vector2 position = _rigidbody.position;
        position += velocity * Time.fixedDeltaTime;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 0.1f);

        if (hit.collider != null)
        {
            MovingPlatform platform1 = hit.collider.GetComponent<MovingPlatform>();
            VerticalPlatform platform2 = hit.collider.GetComponent<VerticalPlatform>();

            if (platform1 != null)
            {
                position += (Vector2)platform1.PlatformVelocity * Time.fixedDeltaTime;
            }

            if (platform2 != null)
            {
                position += (Vector2)platform2.PlatformVelocity * Time.fixedDeltaTime;
            }
        }

        Vector2 leftEdge = _camera.ScreenToWorldPoint(Vector2.zero);
        Vector2 rightEdge = _camera.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height));

        position.x = Mathf.Clamp(position.x, leftEdge.x + 0.5f, rightEdge.x - 0.5f);
        _rigidbody.MovePosition(position);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Enemies") || collision.gameObject.layer == LayerMask.NameToLayer("Shell"))
        {
            if (transform.DotTest(collision.transform, Vector2.down))
            {
                velocity.y = jumpForce / 2f;
                jumping = true;
            }
        }
        else if (collision.gameObject.layer != LayerMask.NameToLayer("PowerUp"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                // Удар головой (снизу вверх)
                if (contact.normal.y < -0.7f)
                {
                    velocity.y = 0f;
                    break;
                }
            }
        }
        if (collision.gameObject.layer != LayerMask.NameToLayer("Enemies") &&
            collision.gameObject.layer != LayerMask.NameToLayer("Shell") &&
            collision.gameObject.layer != LayerMask.NameToLayer("PowerUp"))
        {
            if (transform.DotTest(collision.transform, Vector2.right) ||
                transform.DotTest(collision.transform, Vector2.left))
            {
                if (Mathf.Abs(collision.GetContact(0).normal.x) > 0.7f)
                {
                    velocity.x = 0f;
                }
            }
        }

        if (!inWater) return;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                onWaterGround = true;
                break;
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!inWater) return;

        onWaterGround = false;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                onWaterGround = true;
                return;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (inWater)
        {
            onWaterGround = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Water"))
        {
            inWater = true;
            velocity.y = 0f;
        }

        if (collision.CompareTag("Vine"))
        {
            onVine = true;
            climbing = true;
            currentVine = collision.transform;

            Vector3 pos = transform.position;
            pos.x = currentVine.position.x;
            transform.position = pos;

            velocity.y = 0f;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Water"))
        {
            inWater = false;
        }

        if (collision.CompareTag("Vine"))
        {
            onVine = false;
            climbing = false;
            currentVine = null;
        }
    }

    private void UpdateAnimationSpeed()
    {
        if (animatedSprite == null)
            return;

        float speed = Mathf.Abs(velocity.x);
        float t = Mathf.Clamp01(speed / runSpeed);
        animationSpeedFactor = Mathf.MoveTowards(animationSpeedFactor, t, animationAccel * Time.deltaTime);

        animatedSprite.SetSpeed01(animationSpeedFactor);
    }

    private void HandleSlideSound()
    {
        if (sliding && !wasSliding && grounded)
        {
            if (slideSound != null)
                audioSource.PlayOneShot(slideSound);
        }

        wasSliding = sliding;
    }

    private void PlayJumpSound()
    {
        if (player == null) return;

        if (player.big || player.fire && bigJumpSound != null)
        {
            audioSource.PlayOneShot(bigJumpSound);
        }
        else if (player.small && smallJumpSound != null)
        {
            audioSource.PlayOneShot(smallJumpSound);
        }
    }


    public void EnterPipe()
    {
        isInPipe = true;
        velocity.x = 0f;
        animatedSprite?.ResetAnimation();

        int playerLayer = LayerMask.NameToLayer("Player");
        int enemyLayer = LayerMask.NameToLayer("Enemies");
        int shellLayer = LayerMask.NameToLayer("Shell");

        Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, true);
        Physics2D.IgnoreLayerCollision(playerLayer, shellLayer, true);
    }

    public void ExitPipe()
    {
        isInPipe = false;

        int playerLayer = LayerMask.NameToLayer("Player");
        int enemyLayer = LayerMask.NameToLayer("Enemies");
        int shellLayer = LayerMask.NameToLayer("Shell");

        Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, false);
        Physics2D.IgnoreLayerCollision(playerLayer, shellLayer, false);
    }

    private IEnumerator EnableFireballCollider(Collider2D col)
    {
        yield return new WaitForSeconds(0.05f);
        col.enabled = true;
    }

    public void OnFireballDestroyed()
    {
        currentFireballs--;
        if (currentFireballs < 0)
            currentFireballs = 0;
    }
}
