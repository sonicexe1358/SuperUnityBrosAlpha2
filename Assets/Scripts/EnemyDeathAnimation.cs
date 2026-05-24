using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyDeathAnimation : MonoBehaviour
{
    public Sprite deathSprite;
    public float horizontalForce = 2f;
    public float verticalForce = 7f;
    public float gravity = -30f;
    public float duration = 1.5f;

    [HideInInspector] public int killDirection = 1;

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

        EntityMovement em = GetComponent<EntityMovement>();
        if (em != null) em.enabled = false;
    }

    private IEnumerator Animate()
    {
        spriteRenderer.enabled = true;
        spriteRenderer.sprite = deathSprite;
        spriteRenderer.sortingOrder = 10;
        transform.rotation = Quaternion.Euler(0f, 0f, 180f);

        float elapsed = 0f;
        Vector3 velocity = new Vector3(horizontalForce * killDirection, verticalForce, 0f);

        while (elapsed < duration)
        {
            transform.position += velocity * Time.deltaTime;
            velocity.y += gravity * Time.deltaTime;
            elapsed += Time.deltaTime;
            yield return null;
        }
    }
}
