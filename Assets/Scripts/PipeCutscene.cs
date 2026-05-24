using System.Collections;
using UnityEngine;

public class PipeCutscene : MonoBehaviour
{
    public Transform connection;
    public KeyCode enterkeycode = KeyCode.S;
    public Vector3 enterDirection = Vector3.down;
    public Vector3 exitDirection = Vector3.zero;
    public bool isEntering = false;

    [Header("Sound")]
    public AudioClip enterPipeSound;
    private AudioSource audioSource;

    [Header("Level Type")]
    public bool isBonusLevel = false;
    public bool isUnderwater = false;
    public bool exitToUnderground = false;
    public bool exitToOverworld = false;

    [HideInInspector]
    public bool forceEnterMode = true;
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
        if (!other.CompareTag("Player") || isEntering || connection == null)
            return;

        PlayerMovement pm = other.GetComponent<PlayerMovement>();
        if (pm == null) return;

        if (forceEnterMode)
        {
            isEntering = true;
            PlaySound(enterPipeSound);
            pm.velocity = Vector2.zero;
            StartCoroutine(Enter(other.transform));
            return;
        }

        Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (Vector2.Dot(input, enterDirection) > 0.5f)
        {
            isEntering = true;
            PlaySound(enterPipeSound);
            pm.velocity = Vector2.zero;
            StartCoroutine(Enter(other.transform));
        }
    }

    private IEnumerator Enter(Transform player)
    {
        PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();
        playerMovement.EnterPipe();

        Vector3 enteredPosition = transform.position + enterDirection;

        if (enterDirection == Vector3.down)
            enteredPosition.x = player.position.x;
        else if (enterDirection == Vector3.left || enterDirection == Vector3.right)
            enteredPosition.y = player.position.y;

        yield return Move(player, enteredPosition);
        yield return new WaitForSeconds(1f);

        bool underground = connection.position.y < 0f;
        Camera.main.GetComponent<SideScrolling>()
            .SetLevelType(underground, isBonusLevel);

        if (isBonusLevel)
        {
            MusicManager.Instance.EnterBonus(GameManager.Instance.world, GameManager.Instance.stage);
        }
        else if (exitToOverworld)
        {
            MusicManager.Instance.ResumeLevelMusic(GameManager.Instance.world, GameManager.Instance.stage);
        }
        else if (exitToUnderground)
        {
            MusicManager.Instance.EnterUnderground(GameManager.Instance.world, GameManager.Instance.stage, false);
        }
        else
        {
            MusicManager.Instance.EnterUnderground(GameManager.Instance.world, GameManager.Instance.stage, isUnderwater);
        }

        if (exitDirection != Vector3.zero)
        {
            player.position = connection.position - exitDirection;
            yield return Move(player, connection.position + exitDirection);
        }
        else
        {
            player.position = connection.position;
        }

        playerMovement.ExitPipe();
        isEntering = false;
    }

    public Coroutine EnterPipeFromCutscene(Transform player)
    {
        return StartCoroutine(Enter(player));
    }
    private IEnumerator Move(Transform player, Vector3 endPosition)
    {
        float elapsed = 0f;
        float duration = 1f;

        Vector3 startPosition = player.position;

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            player.position = Vector3.Lerp(startPosition, endPosition, t);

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


