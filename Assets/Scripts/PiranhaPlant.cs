using UnityEngine;
using System.Collections;

public class PiranhaPlant : MonoBehaviour
{
    public float moveDistance = 1.5f;
    public float speed = 2f;
    public float waitTime = 2f;

    private Vector3 startPos;
    private Vector3 topPos;
    private bool isVisible = false;

    public float playerBlockDistance = 1.5f;

    private Transform player;
    public Transform pipe;

    public float firstAppearDelay = 1.5f;
    void OnBecameVisible()
    {
        isVisible = true;
    }

    void OnBecameInvisible()
    {
        isVisible = false;
    }
    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;

        startPos = transform.position;
        topPos = startPos + Vector3.up * moveDistance;

        StartCoroutine(MovePlant());
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") &&
            collision.gameObject.TryGetComponent(out Player player))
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

    public void Die()
    {
        Destroy(gameObject);
    }

    IEnumerator MovePlant()
    {
        yield return new WaitForSeconds(firstAppearDelay);

        while (true)
        {
            if (!isVisible)
            {
                yield return null;
                continue;
            }

            float distance = Vector2.Distance(player.position, pipe.position);

            if (distance < playerBlockDistance)
            {
                yield return null;
                continue;
            }

            while (Vector3.Distance(transform.position, topPos) > 0.01f)
            {
                transform.position = Vector3.MoveTowards(
                transform.position,
                topPos,
                speed * Time.deltaTime
                );

                yield return null;
            }

                yield return new WaitForSeconds(waitTime);

            while (Vector3.Distance(transform.position, startPos) > 0.01f)
            {
                transform.position = Vector3.MoveTowards(
                transform.position,
                startPos,
                speed * Time.deltaTime
                );

                yield return null;
            }

            yield return new WaitForSeconds(waitTime);
        }
    }
}