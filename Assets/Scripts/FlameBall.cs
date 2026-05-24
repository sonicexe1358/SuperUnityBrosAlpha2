using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Flameball : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 8f;
    public Vector2 direction = Vector2.left;

    [Header("Sprite Settings")]
    public bool flipSprite = true;

    [Header("Vertical Movement")]
    public float verticalDuration = 0.5f;

    [Header("Audio")]
    public AudioClip flameSound;

    private float verticalTimer;

    private Rigidbody2D rb;
    private bool isActive = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;

        verticalTimer = verticalDuration;

        PlaySound(flameSound);
    }

    private void OnBecameVisible()
    {
        isActive = true;
    }

    private void OnBecameInvisible()
    {
        isActive = false;
        Destroy(gameObject);
    }

    private void FixedUpdate()
    {
        if (!isActive) return;

        if (verticalTimer > 0f)
        {
            verticalTimer -= Time.fixedDeltaTime;
        }
        else
        {
            direction = new Vector2(direction.x, 0f);
        }

        rb.linearVelocity = direction.normalized * speed;

        if (flipSprite)
        {
            if (direction.x > 0f)
                transform.localEulerAngles = new Vector3(0f, 180f, 0f);
            else if (direction.x < 0f)
                transform.localEulerAngles = Vector3.zero;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Player player))
        {
            player.Hit();
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null) return;

        GameObject temp = new GameObject("TempAudio");
        temp.transform.position = transform.position;

        AudioSource src = temp.AddComponent<AudioSource>();
        src.clip = clip;
        src.spatialBlend = 0f;
        src.volume = 1f;
        src.Play();

        Destroy(temp, clip.length);
    }
}