using UnityEngine;
using System.Collections;

public class BowserHealth : MonoBehaviour
{
    public float destroyDelay = 3f;
    public int maxHits = 5;
    private int currentHits = 0;

    public Sprite deathSprite;
    public Rigidbody2D rb;
    public Collider2D col;
    public BowserAI ai;
    public AudioClip deathSound;

    private bool isDead = false;

    public void TakeHit()
    {
        if (isDead) return;

        currentHits++;

        if (currentHits >= maxHits)
        {
            Die();
        }
    }

    private void Die()
    {
        PlaySound(deathSound);

        isDead = true;

        AnimatedSprite anim = GetComponent<AnimatedSprite>();
        if (anim != null)
            anim.enabled = false;

        GetComponent<SpriteRenderer>().sprite = deathSprite;

        if (ai != null) ai.enabled = false;

        BowserAI aiScript = GetComponent<BowserAI>();
        if (aiScript != null)
            aiScript.StopAllCoroutines();

        if (col != null) col.enabled = false;

        rb.gravityScale = 1f;
        rb.linearVelocity = new Vector2(0, -2f);
        StartCoroutine(DestroyAfterDelay());
    }

    public void FallFromBridge()
    {
        if (isDead) return;

        PlaySound(deathSound);

        AnimatedSprite anim = GetComponent<AnimatedSprite>();
        if (anim != null)
            anim.enabled = false;

        isDead = true;

        if (ai != null) ai.enabled = false;

        if (col != null) col.enabled = false;

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.gravityScale = 1f;
        rb.linearVelocity = new Vector2(0, -2f);
        StartCoroutine(DestroyAfterDelay());
    }

    private IEnumerator DestroyAfterDelay()
    {
        yield return new WaitForSeconds(destroyDelay);
        Destroy(gameObject);
    }

    public void Freeze()
    {
        BowserAI aiScript = GetComponent<BowserAI>();
        if (aiScript != null)
            aiScript.StopAllCoroutines();

        if (ai != null)
            ai.enabled = false;

        EntityMovement movement = GetComponent<EntityMovement>();
        if (movement != null)
        {
            movement.direction = Vector2.zero;
            movement.enabled = false;
        }

        AnimatedSprite anim = GetComponent<AnimatedSprite>();
        if (anim != null)
            anim.enabled = false;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        rb.gravityScale = 0f;

        rb.constraints = RigidbodyConstraints2D.FreezeAll;
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null) return;

        GameObject temp = new GameObject("BowserDeathSound");
        temp.transform.position = transform.position;

        AudioSource source = temp.AddComponent<AudioSource>();
        source.clip = clip;
        source.spatialBlend = 0f;
        source.Play();

        Destroy(temp, clip.length);
    }
}