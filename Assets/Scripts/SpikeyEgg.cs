using UnityEngine;

public class SpikeyEgg : MonoBehaviour
{
    public float jumpForce = 7f;
    public GameObject spikeyPrefab;

    private Rigidbody2D rb;
    private bool hasLanded = false;

    [Header("Sounds")]
    public AudioClip hitSound;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasLanded) return;

        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground") || collision.gameObject.layer == LayerMask.NameToLayer("Ignore Raycast") || collision.gameObject.layer == LayerMask.NameToLayer("Default") || collision.gameObject.layer == LayerMask.NameToLayer("Platform"))
        {
            hasLanded = true;
            Instantiate(spikeyPrefab, transform.position, Quaternion.identity);
            Destroy(gameObject);
            return;
        }

        if (collision.gameObject.CompareTag("Player"))
        {
            Player player = collision.gameObject.GetComponent<Player>();
            if (player == null) return;

            if (player.starpower)
            {
                DieFromHit(player.transform);
                return;
            }

            if (!player.invincible)
            {
                player.Hit();
            }
        }
    }

    public void DieFromHit(Transform killer)
    {
        PlaySound(hitSound);

        GameManager.Instance.AddScore(100);

        EnemyDeathAnimation death = GetComponent<EnemyDeathAnimation>();
        if (death != null)
        {
            death.killDirection = killer.position.x < transform.position.x ? 1 : -1;
            death.enabled = true;
        }

        Destroy(gameObject, 3f);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null) return;

        GameObject tempAudio = new GameObject("TempSound");
        tempAudio.transform.position = transform.position;

        AudioSource src = tempAudio.AddComponent<AudioSource>();
        src.clip = clip;
        src.spatialBlend = 0f;
        src.volume = 1f;
        src.Play();

        Destroy(tempAudio, clip.length);
    }
}