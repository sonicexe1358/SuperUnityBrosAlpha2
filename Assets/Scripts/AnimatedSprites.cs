using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class AnimatedSprite : MonoBehaviour
{
    public Sprite[] sprites;

    [Header("Animation Speed")]
    public float minFrameRate = 3f;
    public float baseFrameRate = 10f;
    public float maxFrameRate = 20f;
    public float runMultiplier = 2.5f;

    private SpriteRenderer spriteRenderer;
    private int frame;
    private float timer;
    private float currentFrameRate;

    private bool playOnce = false;
    private System.Action onAnimationEnd;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentFrameRate = baseFrameRate;
    }

    private void Update()
    {
        if (sprites == null || sprites.Length == 0)
            return;

        timer += Time.deltaTime;
        float frameTime = 1f / currentFrameRate;

        if (timer >= frameTime)
        {
            timer -= frameTime;
            frame++;

            if (frame >= sprites.Length)
            {
                if (playOnce)
                {
                    onAnimationEnd?.Invoke();
                    enabled = false;
                    return;
                }
                else
                {
                    frame = 0;
                }
            }

            spriteRenderer.sprite = sprites[frame];
        }
    }

    public void SetSpeed01(float t)
    {
        t = Mathf.Clamp01(t);

        if (t <= 0.5f)
        {
            currentFrameRate = Mathf.Lerp(minFrameRate, baseFrameRate, t * 2f);
        }
        else
        {
            currentFrameRate = Mathf.Lerp(baseFrameRate, baseFrameRate * runMultiplier, (t - 0.5f) * 2f);
        }
    }

    public void ResetAnimation()
    {
        frame = 0;
        timer = 0f;
    }

    public void PlayOnce(System.Action onComplete = null)
    {
        playOnce = true;
        onAnimationEnd = onComplete;
        ResetAnimation();
        enabled = true;
    }

    public int GetCurrentFrameIndex()
    {
        return frame;
    }

}
