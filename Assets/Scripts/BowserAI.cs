using UnityEngine;
using System.Collections;

[RequireComponent(typeof(EntityMovement))]
[RequireComponent(typeof(Rigidbody2D))]
public class BowserAI : MonoBehaviour
{
    private EntityMovement movement;
    private Transform player;
    private Rigidbody2D rb;
    private bool isActive = false;

    [Header("AI Settings")]
    public float decisionDelay = 2f;

    [Header("Zone Settings")]
    public Collider2D zone;

    [Header("Jump Settings")]
    public float jumpForce = 10f;
    public float jumpChance = 0.3f;

    [Header("Fire Settings")]
    public GameObject flameballPrefab;
    public Transform firePoint;
    public float fireChance = 0.5f;

    [Header("Ground Check")]
    public LayerMask groundLayer;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;

    private void Awake()
    {
        movement = GetComponent<EntityMovement>();
        rb = GetComponent<Rigidbody2D>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    private void OnBecameVisible()
    {
        isActive = true;
        StartCoroutine(AI());
    }

    private void OnBecameInvisible()
    {
        isActive = false;
        StopAllCoroutines();
    }

    private void Update()
    {
        if (!isActive) return;

        LookAtPlayer();
        CheckBounds();
    }

    private IEnumerator AI()
    {
        while (true)
        {
            ChooseRandomAction();
            yield return new WaitForSeconds(decisionDelay);
        }
    }

    private void ChooseRandomAction()
    {
        int action = Random.Range(0, 5);

        switch (action)
        {
            case 0:
                movement.direction = Vector2.left;
                break;

            case 1:
                movement.direction = Vector2.right;
                break;

            case 2:
                movement.direction = Vector2.zero;
                break;

            case 3:
                TryJump();
                break;

            case 4:
                TryFire();
                break;
        }
    }

    private void TryJump()
    {
        if (Random.value > jumpChance) return;

        if (IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    private void TryFire()
    {
        if (Random.value > fireChance) return;
        if (flameballPrefab == null || firePoint == null) return;

        GameObject flame = Instantiate(flameballPrefab, firePoint.position, Quaternion.identity);

        Flameball fb = flame.GetComponent<Flameball>();
        if (fb == null) return;

        float dirX = (player != null && player.position.x > transform.position.x) ? 1f : -1f;

        int rand = Random.Range(0, 3);

        switch (rand)
        {
            case 0:
                fb.direction = new Vector2(dirX, 0f);
                break;

            case 1:
                fb.direction = new Vector2(dirX, 0.5f);
                break;

            case 2:
                fb.direction = new Vector2(dirX, -0.5f);
                break;
        }
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );
    }

    private void LookAtPlayer()
    {
        if (player == null) return;

        if (player.position.x > transform.position.x)
            transform.localEulerAngles = new Vector3(0f, 180f, 0f);
        else
            transform.localEulerAngles = Vector3.zero;
    }

    private void CheckBounds()
    {
        if (zone == null) return;

        float left = zone.bounds.min.x;
        float right = zone.bounds.max.x;
        float x = transform.position.x;

        if (x > right && movement.direction.x > 0)
        {
            movement.direction = Vector2.left;
        }
        else if (x < left && movement.direction.x < 0)
        {
            movement.direction = Vector2.right;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Player player = collision.gameObject.GetComponent<Player>();

            if (player != null)
            {
                player.Hit();
            }
        }
    }
}