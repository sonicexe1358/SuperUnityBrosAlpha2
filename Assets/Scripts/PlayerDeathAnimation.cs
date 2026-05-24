using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerDeathAnimation : MonoBehaviour
{
    public Sprite deadSprite;
    public float delayBeforeFall = 0.5f;
    public float jumpVelocity = 12f;
    public float gravity = -36f;
    public float duration = 3f;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        DisableDefaultDeath();
        DisablePhysics();
        StartCoroutine(Animate());
    }

    private void DisableDefaultDeath()
    {
        DeathAnimation death = GetComponent<DeathAnimation>();
        if (death != null)
        {
            death.enabled = false;
        }
    }

    private void DisablePhysics()
    {
        foreach (Collider2D col in GetComponents<Collider2D>())
        {
            col.enabled = false;
        }

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;
        rb.isKinematic = true;

        PlayerMovement pm = GetComponent<PlayerMovement>();
        if (pm != null) pm.enabled = false;
    }

    private IEnumerator Animate()
    {
        spriteRenderer.enabled = true;
        spriteRenderer.sprite = deadSprite;
        spriteRenderer.sortingOrder = 10;

        yield return new WaitForSeconds(delayBeforeFall);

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
