using UnityEngine;

public class Goomba : MonoBehaviour
{
    [Header("Sounds")]
    public AudioClip flattenSound;
    public AudioClip hitSound;

    public Sprite flatSprite;

    private bool isDead;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            Player player = collision.gameObject.GetComponent<Player>();

            if (player.starpower)
            {
                DieFromHit(player.transform);
            }
            else if (collision.transform.DotTest(transform, Vector2.down))
            {
                Flatten();
            }
            else
            {
                player.Hit();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return;

        if (other.gameObject.layer == LayerMask.NameToLayer("Shell"))
        {
            Transform shell = other.transform;
            DieFromHit(shell);
        }
    }

    public void Flatten()
    {
        isDead = true;

        PlaySound(flattenSound);

        GetComponent<Collider2D>().enabled = false;
        GetComponent<EntityMovement>().enabled = false;
        GetComponent<AnimatedSprite>().enabled = false;

        GetComponent<SpriteRenderer>().sprite = flatSprite;

        GameManager.Instance.AddJumpCombo();

        Destroy(gameObject, 0.5f);
    }

    public void DieFromHit(Transform killer)
    {
        isDead = true;

        PlaySound(hitSound);

        GameManager.Instance.AddScore(100);

        GetComponent<AnimatedSprite>().enabled = false;

        EnemyDeathAnimation death = GetComponent<EnemyDeathAnimation>();
        if (death != null)
        {
            death.killDirection = killer.position.x < transform.position.x ? 1 : -1;
            death.enabled = true;
        }

        Destroy(gameObject, 3f);
    }

    public void DieFromBlock(Transform block)
    {
        if (isDead) return;

        DieFromHit(block);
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
