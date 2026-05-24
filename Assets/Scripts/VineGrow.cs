using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class VineGrow : MonoBehaviour
{
    public AudioClip appearSound;
    public float moveDistance = 7f;
    public float duration = 0.6f;
    public float delayBetweenParts = 0.08f;
    private SpriteRenderer[] parts;
    private Collider2D[] allColliders;

    private AudioSource audioSource;
    public VineBonusTeleport teleport;
    private BoxCollider2D boxCollider;
    public bool IsFullyGrown { get; private set; } = false;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        boxCollider = GetComponent<BoxCollider2D>();

        allColliders = GetComponentsInChildren<Collider2D>(true);

        if (teleport != null)
            teleport.enabled = false;
    }

    private void Start()
    {
        StartCoroutine(Animate());
    }
    private IEnumerator Animate()
    {
        Collider2D col = GetComponent<Collider2D>();

        foreach (var collider in allColliders)
            collider.enabled = false;

        if (boxCollider != null)
            boxCollider.enabled = false;

        if (appearSound != null)
            audioSource.PlayOneShot(appearSound);

        if (parts == null || parts.Length == 0)
            parts = GetComponentsInChildren<SpriteRenderer>();
        foreach (var part in parts)
            part.enabled = false;

        Vector3 currentPos = transform.position;

        for (int i = 0; i < parts.Length; i++)
        {
            parts[i].enabled = true;

            Vector3 startPos = currentPos;
            Vector3 endPos = startPos + Vector3.up * 1f;

            float elapsed = 0f;
            while (elapsed < duration / parts.Length)
            {
                float t = elapsed / (duration / parts.Length);
                transform.position = Vector3.Lerp(startPos, endPos, t);
                elapsed += Time.deltaTime;
                yield return null;
            }
            transform.position = endPos;

            currentPos = endPos;

            UpdateCollider();
        }
        IsFullyGrown = true;

        foreach (var collider in allColliders)
            collider.enabled = true;

        if (teleport != null)
            teleport.enabled = true;
    }

    private void UpdateCollider()
    {
        if (parts.Length == 0) return;

        float minY = float.MaxValue;
        float maxY = float.MinValue;
        foreach (var part in parts)
        {
            if (!part.enabled) continue;
            float y = part.transform.position.y;
            if (y < minY) minY = y;
            if (y > maxY) maxY = y;
        }

        float height = maxY - minY;
        boxCollider.size = new Vector2(boxCollider.size.x, height);
        boxCollider.offset = new Vector2(0, minY + height / 2f - transform.position.y);
    }
}