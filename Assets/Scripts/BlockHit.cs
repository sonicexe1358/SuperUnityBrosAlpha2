using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class BlockHit : MonoBehaviour
{
    [SerializeField] private bool isItemBlock = false;
    public GameObject item;

    [Header("PowerUp Variants")]
    public GameObject mushroomPrefab;
    public GameObject flowerPrefab;

    public Sprite emptyBlock;
    public int maxHits = -1;

    [Header("Enemy kill (universal)")]
    public LayerMask enemyLayer;
    public float enemyCheckHeight = 0.6f;

    [Header("Brick Pieces")]
    public GameObject brickPiecePrefab;

    [Header("Sounds")]
    public AudioClip hitSound;
    public AudioClip breakSound;

    private bool animating;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (animating) return;
        if (!collision.gameObject.CompareTag("Player")) return;

        if (collision.transform.DotTest(transform, Vector2.up, 0.9f))
        {
            Hit();
        }
    }

    private void Hit()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Player player = FindObjectOfType<Player>();

        bool isEmptyBlock = (maxHits == 0);
        bool hasPowerUp = (mushroomPrefab != null && flowerPrefab != null);
bool hasItem = item != null || hasPowerUp;
        bool isMultiHitBlock = maxHits != -1;

        if (!sr.enabled)
            sr.enabled = true;

        if (isEmptyBlock)
        {
            PlaySound(hitSound);
            return;
        }

        if (isItemBlock || isMultiHitBlock)
        {
            PlaySound(hitSound);

            if (hasItem)
            {
                GameObject spawnItem = item;

                if (hasPowerUp)
                {
                    if (!player.big && !player.fire)
                        spawnItem = mushroomPrefab;
                    else
                        spawnItem = flowerPrefab;
                }

                Instantiate(spawnItem, transform.position, Quaternion.identity);

                if (maxHits > 0)
                    maxHits--;

                if (maxHits == 0)
                {
                    sr.sprite = emptyBlock;

                    AnimatedSprite anim = GetComponent<AnimatedSprite>();
                    if (anim != null)
                    {
                        anim.sprites = new Sprite[] { emptyBlock };
                        anim.ResetAnimation();
                    }

                    item = null;
                }
            }

            KillEnemiesAbove();
            StartCoroutine(Animate());
            return;
        }

        if ((player.big || player.fire))
        {
            PlaySound(breakSound);
            SpawnBrickPieces();
            GameManager.Instance.AddScore(50);
            KillEnemiesAbove();
            Destroy(gameObject);
        }
        else
        {
            PlaySound(hitSound);
            KillEnemiesAbove();
            StartCoroutine(Animate());
        }
    }

    private void KillEnemiesAbove()
    {
        Collider2D col = GetComponent<Collider2D>();
        Bounds b = col.bounds;

        Vector2 boxCenter = new Vector2(
            b.center.x,
            b.max.y + enemyCheckHeight * 0.5f
        );

        Vector2 boxSize = new Vector2(
            b.size.x * 0.9f,
            enemyCheckHeight
        );

        Collider2D[] hits = Physics2D.OverlapBoxAll(
            boxCenter,
            boxSize,
            0f,
            enemyLayer
        );

        foreach (Collider2D hit in hits)
        {
            Goomba goomba = hit.GetComponent<Goomba>();
            if (goomba != null)
            {
                goomba.DieFromBlock(transform);
            }
        }
    }

    private IEnumerator Animate()
    {
        animating = true;

        Vector3 start = transform.localPosition;
        Vector3 up = start + Vector3.up * 0.5f;

        yield return Move(start, up);
        yield return Move(up, start);

        animating = false;
    }

    private IEnumerator Move(Vector3 from, Vector3 to)
    {
        float time = 0f;
        float duration = 0.125f;

        while (time < duration)
        {
            transform.localPosition = Vector3.Lerp(from, to, time / duration);
            time += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = to;
    }

    private void SpawnBrickPieces()
    {
        if (brickPiecePrefab == null) return;

        Vector3 pos = transform.position;

        float upY = 16f;
        float downY = 10f;
        float sideX = 3f;

        CreatePiece(pos + new Vector3(-0.1f, 0.15f), new Vector2(-sideX, upY));
        CreatePiece(pos + new Vector3(0.1f, 0.15f), new Vector2(sideX, upY));

        CreatePiece(pos + new Vector3(-0.1f, 0.05f), new Vector2(-sideX, downY));
        CreatePiece(pos + new Vector3(0.1f, 0.05f), new Vector2(sideX, downY));
    }

    private void CreatePiece(Vector3 position, Vector2 force)
    {
        GameObject piece = Instantiate(brickPiecePrefab, position, Quaternion.identity);

        Rigidbody2D rb = piece.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = force;
        }

        Destroy(piece, 2f);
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
