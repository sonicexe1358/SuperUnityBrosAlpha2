using UnityEngine;
using System.Collections;

[RequireComponent(typeof(BoxCollider2D))]
public class Spring : MonoBehaviour
{
    [Header("Sprites")]
    public Sprite[] sprites; // 0 - ÌÓÏ, 1 - ÒÂ‰ÌËÈ, 2 - ÒÊ‡Ú˚È

    [Header("Bounce Settings")]
    public float normalBounce = 12f;
    public float strongBounce = 18f;

    [Header("Timing")]
    public float bounceLockTime = 0.1f;
    public float animationSpeed = 0.05f;

    private SpriteRenderer spriteRenderer;
    private BoxCollider2D box;

    private Vector3 startLocalPos;
    private bool isAnimating = false;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        box = GetComponent<BoxCollider2D>();

        startLocalPos = transform.localPosition;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isAnimating) return;

        PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();
        if (player == null) return;

        if (!player.transform.DotTest(transform, Vector2.down))
            return;

        if (player.velocity.y > 0f)
            return;

        StartCoroutine(SpringAnimation(player));
    }

    private IEnumerator SpringAnimation(PlayerMovement player)
    {
        isAnimating = true;

        bool jumpPressed = Input.GetButton("Jump");
        float bounce = jumpPressed ? strongBounce : normalBounce;

        // —∆¿“»≈
        SetState(1);
        yield return new WaitForSeconds(animationSpeed);

        SetState(2);
        yield return new WaitForSeconds(animationSpeed);

        // –¿«∆¿“»≈
        SetState(1);
        yield return new WaitForSeconds(animationSpeed);

        SetState(0);

        // “ŒÀ◊Œ  œŒ—À≈
        Bounce(player, bounce);

        isAnimating = false;
    }

    private void SetState(int index)
    {
        spriteRenderer.sprite = sprites[index];

        Vector3 pos = startLocalPos;

        switch (index)
        {
            case 0: // ÌÓÏ
                box.size = new Vector2(box.size.x, 1.9375f);
                pos.y = startLocalPos.y;
                break;

            case 1: // ÒÂ‰ÌËÈ
                box.size = new Vector2(box.size.x, 1.4375f);
                pos.y = startLocalPos.y - 0.25f;
                break;

            case 2: // ÒÊ‡Ú˚È
                box.size = new Vector2(box.size.x, 0.9375f);
                pos.y = startLocalPos.y - 0.5f;
                break;
        }

        transform.localPosition = pos;
    }

    private void Bounce(PlayerMovement player, float force)
    {
        player.velocity.y = 0f;
        player.velocity.y = force;

        player.jumping = true;
        player.bounceLockTimer = bounceLockTime;
    }
}