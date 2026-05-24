using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    public PlayerSpriteRenderer smallRenderer;
    public PlayerSpriteRenderer bigRenderer;
    public PlayerSpriteRenderer fireRenderer;
    private PlayerSpriteRenderer activeRenderer;
    private PlayerMovement movement;

    private DeathAnimation deathAnimation;
    private CapsuleCollider2D capsuleCollider;

    public bool big => bigRenderer.enabled;
    public bool small => smallRenderer.enabled;
    public bool dead => deathAnimation.enabled;
    public bool fire => fireRenderer.enabled;
    public static Player Instance { get; private set; }
    public bool starpower {  get; private set; }
    public bool invincible = false;
    public float invincibleDuration = 2f;

    [Header("Sounds")]
    public AudioClip growSound;
    public AudioClip shrinkSound;
    public AudioClip deathSound;
    private AudioSource audioSource;

    public PlayerSpriteRenderer GetActiveRenderer()
    {
        return activeRenderer;
    }
    private void ApplySavedState()
    {
        var state = GameManager.Instance.marioState;

        smallRenderer.enabled = false;
        bigRenderer.enabled = false;
        fireRenderer.enabled = false;

        switch (state)
        {
            case GameManager.MarioState.Small:
                smallRenderer.enabled = true;
                activeRenderer = smallRenderer;

                capsuleCollider.size = new Vector2(0.9f, 0.9f);
                capsuleCollider.offset = new Vector2(0f, -0.05f);
                break;

            case GameManager.MarioState.Big:
                bigRenderer.enabled = true;
                activeRenderer = bigRenderer;

                capsuleCollider.size = new Vector2(0.9f, 1.9f);
                capsuleCollider.offset = new Vector2(0f, 0.4f);
                break;

            case GameManager.MarioState.Fire:
                fireRenderer.enabled = true;
                activeRenderer = fireRenderer;

                capsuleCollider.size = new Vector2(0.9f, 1.9f);
                capsuleCollider.offset = new Vector2(0f, 0.4f);
                break;
        }
    }
    private void Awake()
    {
        Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("Enemies"), false);

        deathAnimation = GetComponent<DeathAnimation>();
        capsuleCollider = GetComponent<CapsuleCollider2D>();
        activeRenderer = smallRenderer;
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        ApplySavedState();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Default"))
        {
            GameManager.Instance.ResetAllCombos();
        }
    }
    public void Hit()
    {
        if (!dead && !starpower && !invincible)
        {
            if (big || fire)
            {
                Shrink();
            }
            else
            {
                Death();
            }
        }
    }

    public void Death()
    {
        if (MusicManager.Instance != null)
            MusicManager.Instance.StopMusic();

        PlaySound(deathSound);
        smallRenderer.enabled = false;
        bigRenderer.enabled = false;
        fireRenderer.enabled = false;
        deathAnimation.enabled = true;

        GameManager.Instance.ResetLevel(3f);
        GameManager.Instance.PauseTimer(true);
    }

    public void Grow()
    {
        if (big || fire)
        {
            PlaySound(growSound);
            return;
        }

        GameManager.Instance.marioState = GameManager.MarioState.Big;

        PlaySound(growSound);
        smallRenderer.enabled = false;
        bigRenderer.enabled = true;
        activeRenderer = bigRenderer;

        capsuleCollider.size = new Vector2(0.9f, 1.9f);
        capsuleCollider.offset = new Vector2(0f, 0.4f);

        StartCoroutine(ScaleAnimation());
    }

    public void FireFlower()
    {
        if (fire)
        {
            PlaySound(growSound);
            return;
        }

        GameManager.Instance.marioState = GameManager.MarioState.Fire;

        PlaySound(growSound);
        capsuleCollider.size = new Vector2(0.9f, 1.9f);
        capsuleCollider.offset = new Vector2(0f, 0.4f);

        if (small)
        {
            Grow();
        }
        else if (big)
        {
            StartCoroutine(ScaleAnimationBigToFire());
        }
    }

    private void Shrink()
    {
        if (GameManager.Instance.IsGamePaused)
            return;

        GameManager.Instance.marioState = GameManager.MarioState.Small;

        PlaySound(shrinkSound);
        smallRenderer.enabled = true;
        bigRenderer.enabled = false;
        fireRenderer.enabled = false;
        activeRenderer = smallRenderer;

        capsuleCollider.size = new Vector2(0.9f, 0.9f);
        capsuleCollider.offset = new Vector2(0f, -0.05f);

        StartCoroutine(ScaleAnimationShrink());
    }

    private IEnumerator ScaleAnimation()
    {
        Time.timeScale = 0f;

        float elapsed = 0f;
        float duration = 0.5f;

        while (elapsed < duration)
        {
            if (!GameManager.Instance.IsGamePaused)
            {
                elapsed += Time.unscaledDeltaTime;

                if (Time.frameCount % 4 == 0)
                {
                    smallRenderer.enabled = !smallRenderer.enabled;
                    bigRenderer.enabled = !smallRenderer.enabled;
                }
            }
            yield return null;
        }

        smallRenderer.enabled = false;
        bigRenderer.enabled = false;
        activeRenderer.enabled = true;

        Time.timeScale = 1f;
    }

    private IEnumerator ScaleAnimationBigToFire()
    {
        Time.timeScale = 0f;

        float elapsed = 0f;
        float duration = 0.5f;

        while (elapsed < duration)
        {
            if (!GameManager.Instance.IsGamePaused)
            {

                elapsed += Time.unscaledDeltaTime;

                if (Time.frameCount % 4 == 0)
                {
                    bigRenderer.enabled = !bigRenderer.enabled;
                    fireRenderer.enabled = !bigRenderer.enabled;
                }
            }
            yield return null;
        }

        smallRenderer.enabled = false;
        bigRenderer.enabled = false;
        fireRenderer.enabled = true;

        activeRenderer = fireRenderer;

        Time.timeScale = 1f;
    }

    private IEnumerator ScaleAnimationShrink()
    {
        Time.timeScale = 0f;
        invincible = true;

        Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("Enemies"), true);

        float frameTime = 0.001f;
        float elapsed = 0f;
        float duration = 0.5f;

        while (elapsed < duration)
        {
            if (!GameManager.Instance.IsGamePaused)
            {
                elapsed += Time.unscaledDeltaTime;

                if (Time.frameCount % 4 == 0)
                {
                    smallRenderer.enabled = !smallRenderer.enabled;
                    bigRenderer.enabled = !smallRenderer.enabled;
                }
            }
            yield return null;
        }

        smallRenderer.enabled = false;
        bigRenderer.enabled = false;
        activeRenderer.enabled = true;

        Time.timeScale = 1f;

        StartCoroutine(InvincibilityTimer(invincibleDuration));
    }

    private IEnumerator InvincibilityTimer(float duration)
    {
        SpriteRenderer sr = activeRenderer.spriteRenderer;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (Time.timeScale > 0f)
            {
                elapsed += Time.unscaledDeltaTime;

                sr.enabled = !sr.enabled;
            }
            yield return new WaitForSecondsRealtime(0.1f);
        }

        sr.enabled = true;
        invincible = false;
        Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("Enemies"), false);
    }



    public void StarPower(float duration = 11f)
    {
        PlaySound(growSound);
        StartCoroutine(StarpowerAnimation(duration));
    }

    private IEnumerator StarpowerAnimation(float duration)
    {
        starpower = true;

        if (MusicManager.Instance != null)
            MusicManager.Instance.StartStarMusic();

        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (Time.timeScale > 0f)
                elapsed += Time.deltaTime;

            if (Time.timeScale > 0f && Time.frameCount % 4 == 0)
                activeRenderer.spriteRenderer.color = Random.ColorHSV(0f, 1f, 1f, 1f, 1f, 1f);

            yield return null;
        }

        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.ResumeLevelMusicAfterStar(
                GameManager.Instance.world,
                GameManager.Instance.stage
            );
        }

        float postDuration = 2f;
        elapsed = 0f;

        while (elapsed < postDuration)
        {
            if (Time.timeScale > 0f)
                elapsed += Time.deltaTime;

            if (Time.timeScale > 0f && Time.frameCount % 10 == 0)
                activeRenderer.spriteRenderer.color = Random.ColorHSV(0f, 1f, 1f, 1f, 1f, 1f);

            yield return null;
        }

        activeRenderer.spriteRenderer.color = Color.white;
        starpower = false;
    }
    private void PlaySound(AudioClip clip)
    {
        if (clip == null) return;
        audioSource.PlayOneShot(clip);
    }
}
