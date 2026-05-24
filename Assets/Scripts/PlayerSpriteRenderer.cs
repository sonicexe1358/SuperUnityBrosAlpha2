using UnityEngine;

public class PlayerSpriteRenderer : MonoBehaviour
{
    public SpriteRenderer spriteRenderer { get; private set; }
    private PlayerMovement movement;

    public Sprite idle;
    public Sprite jump;
    public Sprite slide;
    public AnimatedSprite run;
    public Sprite shoot;
    public Sprite crouch;
    public bool freezeAnimation = false;
    public bool showSingleSprite = false;
    public Sprite animSprite1;
    public Sprite animSprite2;
    public float animSpeed = 0.2f;

    [Header("Vine Climbing Animation")]
    public AnimatedSprite climb;
    public float climbSpeedFactor = 0.5f;

    [Header("Swimming")]
    public AnimatedSprite swimFall;
    public AnimatedSprite swimStroke;
    private bool isPlayingSwimStroke = false;

    private float animTimer = 0f;
    private bool toggleSprite = false;

    [Header("Auto Climb")]
    public bool autoClimbing = false;
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        movement = GetComponentInParent<PlayerMovement>();
    }

    private void OnEnable()
    {
        spriteRenderer.enabled = true;
    }

    private void OnDisable()
    {
        spriteRenderer.enabled = false;
        run.enabled = false;
    }
    private void LateUpdate()
    {
        if (!movement) return;

        if (movement.inWater && !movement.onWaterGround)
        {
            bool isSwimmingUp = Input.GetButtonDown("Jump");

            if (isSwimmingUp && !isPlayingSwimStroke)
            {
                isPlayingSwimStroke = true;
                swimStroke.enabled = true;
                swimStroke.ResetAnimation();
                swimFall.enabled = false;
            }

            if (isPlayingSwimStroke)
            {
                if (swimStroke.GetCurrentFrameIndex() >= swimStroke.sprites.Length - 1)
                {
                    isPlayingSwimStroke = false;
                    swimStroke.enabled = false;
                }
            }

            if (!isPlayingSwimStroke)
            {
                swimFall.enabled = true;
                swimStroke.enabled = false;
            }

            run.enabled = false;
            climb.enabled = false;

            return;
        }

        if (movement.climbing || autoClimbing)
        {
            float verticalSpeed = autoClimbing ? 1f : Mathf.Abs(movement.velocity.y);

            if (verticalSpeed > 0.05f)
            {
                climb.enabled = true;
                climb.SetSpeed01(climbSpeedFactor);
            }
            else
            {
                climb.enabled = false;
                if (climb.sprites.Length > 0)
                    spriteRenderer.sprite = climb.sprites[0];
            }
            run.enabled = false;
            return;
        }

        swimFall.enabled = false;
        swimStroke.enabled = false;
        climb.enabled = false;

        if (showSingleSprite)
        {
            run.enabled = false;
            spriteRenderer.sprite = animSprite1;
            return;
        }

        if (freezeAnimation)
        {
            run.enabled = false;
            PlayTwoSpriteAnimation();
            return;
        }

            run.enabled = movement.running;
        if (run.enabled)
        {
            float speed = Mathf.Abs(movement.velocity.x);
            float t = Mathf.Clamp01(speed / movement.runSpeed);
            run.SetSpeed01(t);
        }


        if (movement.crouching || movement.crouchJumping)
        {
            spriteRenderer.sprite = crouch;
        }
        else if (movement.jumping)
        {
            spriteRenderer.sprite = jump;
        }

        else if (movement.sliding)
        {
            spriteRenderer.sprite = slide;
        }
        else if (movement.shooting && !movement.running)
        {
            spriteRenderer.sprite = shoot;
        }

        else if (!movement.running)
        {
            spriteRenderer.sprite = idle;
        }
    }

    private void PlayTwoSpriteAnimation()
    {
        animTimer += Time.deltaTime;
        if (animTimer >= animSpeed)
        {
            toggleSprite = !toggleSprite;
            spriteRenderer.sprite = toggleSprite ? animSprite1 : animSprite2;
            animTimer = 0f;
        }
    }
}