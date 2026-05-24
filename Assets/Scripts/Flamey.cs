using System.Collections;
using UnityEngine;

public class Flamey : MonoBehaviour
{
    public float jumpForce = 12f;
    public float gravity = -25f;
    public float delayBetweenJumps = 2f;

    private Vector3 startPosition;
    private float verticalVelocity;
    private bool isJumping = false;
    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        startPosition = transform.position;
        StartCoroutine(Loop());
    }

    private void Update()
    {
        if (!isJumping) return;

        if (verticalVelocity < 0)
            sr.flipY = true;
        else
            sr.flipY = false;

        verticalVelocity += gravity * Time.deltaTime;
        transform.position += Vector3.up * verticalVelocity * Time.deltaTime;

        if (transform.position.y <= startPosition.y)
        {
            transform.position = startPosition;
            verticalVelocity = 0f;
            isJumping = false;

            sr.flipY = false;
        }
    }

    private IEnumerator Loop()
    {
        while (true)
        {
            yield return new WaitForSeconds(delayBetweenJumps);

            verticalVelocity = jumpForce;
            isJumping = true;

            yield return new WaitUntil(() => !isJumping);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Player player))
        {
            player.Hit();
        }
    }
}