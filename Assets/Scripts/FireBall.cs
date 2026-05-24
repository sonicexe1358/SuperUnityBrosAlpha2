using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Fireball : MonoBehaviour
{
    public float speed = 6f;
    public float bounceForce = 7f;
    public GameObject explosionPrefab;
    public AudioClip explosionSound;
    private PlayerMovement owner;
    private Camera mainCamera;

    private Rigidbody2D rb;
    private bool hasExploded = false;
    private bool playExplosionSound = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
    }

    public void SetOwner(PlayerMovement player)
    {
        owner = player;
    }

    private void Start()
    {
        rb.linearVelocity = new Vector2(transform.localScale.x * speed, bounceForce);
    }

    private void Update()
    {
        CheckOutOfScreen();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasExploded) return;

        string layer = LayerMask.LayerToName(collision.gameObject.layer);

        if (layer == "Default" || layer == "Ground" || layer == "Platform")
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (Vector2.Dot(contact.normal, Vector2.up) > 0.5f)
                {
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, bounceForce);
                    return;
                }
            }
            Explode();
        }
        else if (layer == "Enemies")
        {
            if (collision.gameObject.TryGetComponent<Goomba>(out Goomba goomba))
            {
                goomba.DieFromHit(transform);
            }


            if (collision.gameObject.TryGetComponent<Koopa>(out Koopa koopa))
            {
                koopa.Hit();
                GameManager.Instance.AddScore(200);
            }

            if (collision.gameObject.TryGetComponent<RedKoopa>(out RedKoopa redKoopa))
            {
                redKoopa.Hit();
                GameManager.Instance.AddScore(200);
            }

            if (collision.gameObject.TryGetComponent<RedFlyKoopa>(out RedFlyKoopa redFlyKoopa))
            {
                redFlyKoopa.Hit();
                GameManager.Instance.AddScore(200);
            }

            if (collision.gameObject.TryGetComponent<PiranhaPlant>(out PiranhaPlant plant))
            {
                plant.Die();
                Explode();
            }

            if (collision.gameObject.TryGetComponent<BowserHealth>(out BowserHealth bowser))
            {
                bowser.TakeHit();
                Explode();
                GameManager.Instance.AddScore(5000);
                return;
            }

            if (collision.gameObject.TryGetComponent<Fish>(out Fish fish))
            {
                fish.Die();
            }

            if (collision.gameObject.TryGetComponent<SquidMovement>(out SquidMovement squid))
            {
                squid.Die();
            }

            if (collision.gameObject.TryGetComponent<RedJumpFish>(out RedJumpFish jumpFish))
            {
                jumpFish.Die();
            }

            if(collision.gameObject.TryGetComponent<HammerBros>(out HammerBros hammerBros))
            {
                hammerBros.Die();
                GameManager.Instance.AddScore(1000);
            }

            else if (layer == "Shell")
            {
                Explode();
            }
            else
            {
                Explode();
            }
        }
    }
    public void ExplodeSilent()
    {
        playExplosionSound = false;
        Explode();
    }

    private void Explode()
    {
        if (hasExploded) return;
        hasExploded = true;

        if (playExplosionSound && explosionSound != null)
            PlaySound(explosionSound);

        if (explosionPrefab != null)
        {
            GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);

            if (explosion.TryGetComponent<AnimatedSprite>(out AnimatedSprite anim))
            {
                anim.PlayOnce(() => Destroy(explosion));
            }
            else
            {
                Destroy(explosion, 1f);
            }
        }

        if (owner != null)
        {
            owner.OnFireballDestroyed();
        }

        Destroy(gameObject);
    }

    private void CheckOutOfScreen()
    {
        if (mainCamera == null) return;

        Vector3 screenPos = mainCamera.WorldToViewportPoint(transform.position);

        if (screenPos.x < -0.1f || screenPos.x > 1.1f ||
            screenPos.y < -0.1f || screenPos.y > 1.1f)
        {
            ExplodeSilent();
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
        src.Play();

        Destroy(temp, clip.length);
    }
}
