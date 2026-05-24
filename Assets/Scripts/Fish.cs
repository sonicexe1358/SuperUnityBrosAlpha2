using UnityEngine;

public class Fish : MonoBehaviour
{
    [Header("Death")]
    public Sprite deadSprite;
    public float deathTime = 1.5f;
    public AudioClip deathSound;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private FishMovement movement;

    private bool isDead = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        movement = GetComponent<FishMovement>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isDead) return;

        if (collision.CompareTag("Player"))
        {
            Player player = collision.GetComponent<Player>();

            if (player != null)
            {
                if (player.starpower)
                {
                    Die();
                }
                else
                {
                    player.Hit();
                }
            }
        }
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        if (movement != null)
            movement.enabled = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        if (deadSprite != null)
            sr.sprite = deadSprite;

        PlaySound(deathSound);

        Destroy(gameObject, deathTime);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null) return;

        GameObject temp = new GameObject("TempAudio");
        temp.transform.position = transform.position;

        AudioSource src = temp.AddComponent<AudioSource>();
        src.clip = clip;
        src.spatialBlend = 0f;
        src.Play();

        Destroy(temp, clip.length);
    }
}