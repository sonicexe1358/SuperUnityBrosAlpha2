using System.Collections;
using UnityEngine;

public class DeathAnimation : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public Sprite deadSprite;

    [Header("Player Only")]
    public float playerDelayBeforeFall = 0.5f;
    public float playerJumpVelocity = 12f;

    [Header("Default")]
    public float framerate = 1f / 6f;
    public float enemyJumpVelocity = 10f;
    public float gravity = -36f;
    public float duration = 3f;

    private void Reset()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        UpdateSprite();
        DisablePhysics();
        StartCoroutine(Animate());
    }

    private void UpdateSprite()
    {
        spriteRenderer.enabled = true;
        spriteRenderer.sortingOrder = 10;

        if (deadSprite != null)
        {
            spriteRenderer.sprite = deadSprite;
        }
    }

    private void DisablePhysics()
    {
        foreach (Collider2D collider in GetComponents<Collider2D>())
        {
            collider.enabled = false;
        }

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;
        rb.isKinematic = true;

        PlayerMovement playerMovement = GetComponent<PlayerMovement>();
        EntityMovement entityMovement = GetComponent<EntityMovement>();

        if (playerMovement != null)
        {
            playerMovement.enabled = false;
        }

        if (entityMovement != null)
        {
            entityMovement.enabled = false;
        }
    }

    private IEnumerator Animate()
    {
        bool isPlayer = GetComponent<PlayerMovement>() != null;

        if (isPlayer)
        {
            yield return new WaitForSeconds(playerDelayBeforeFall);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0f, 0f, 180f);
        }

        float jumpVelocity = isPlayer ? playerJumpVelocity : enemyJumpVelocity;
        float elapsed = 0f;

        Vector3 velocity = Vector3.up * jumpVelocity;

        while (elapsed < duration)
        {
            transform.position += velocity * Time.deltaTime;
            velocity.y += gravity * Time.deltaTime;
            elapsed += Time.deltaTime;
            yield return null;
        }
    }
}
