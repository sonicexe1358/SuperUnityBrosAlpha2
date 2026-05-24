using System.Collections;
using UnityEngine;

public class PipeToWorld : MonoBehaviour
{
    public KeyCode enterKey = KeyCode.S;
    public Vector3 enterDirection = Vector3.down;

    [Header("Target World")]
    public int targetWorld = 1;
    public int targetStage = 1;

    private bool isEntering = false;

    [Header("Sound")]
    public AudioClip enterPipeSound;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || isEntering)
            return;

        PlayerMovement pm = other.GetComponent<PlayerMovement>();
        if (pm == null) return;

        Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        if (Vector2.Dot(input, enterDirection) > 0.5f)
        {
            isEntering = true;
            PlaySound(enterPipeSound);

            pm.velocity = Vector2.zero;
            StartCoroutine(EnterPipe(other.transform));
        }
    }

    private IEnumerator EnterPipe(Transform player)
    {
        GameManager.Instance.PauseTimer(true);

        PlayerMovement pm = player.GetComponent<PlayerMovement>();
        pm.EnterPipe();

        Vector3 targetPos = transform.position + enterDirection;

        yield return Move(player, targetPos);

        yield return new WaitForSeconds(0.5f);

        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.StopMusic();
        }

        GameManager.Instance.LoadLevel(targetWorld, targetStage);
        GameManager.Instance.hurryUpTriggered = false;
    }

    private IEnumerator Move(Transform player, Vector3 endPosition)
    {
        float elapsed = 0f;
        float duration = 0.5f;

        Vector3 startPosition = player.position;

        while (elapsed < duration)
        {
            player.position = Vector3.Lerp(startPosition, endPosition, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        player.position = endPosition;
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null) return;
        audioSource.PlayOneShot(clip);
    }
}