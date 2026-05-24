using System.Collections;
using UnityEngine;

public class FlagPole : MonoBehaviour
{
    public Transform flag;
    public Transform poleBottom;
    public Transform castle;
    public float speed = 6f;
    public int nextWorld = 1;
    public int nextStage = 1;
    public int[] flagScores = { 5000, 5000, 2000, 2000, 800, 800, 400, 400, 100, 100 };

    [Header("Sound")]
    public AudioClip flagDownSound;
    [Header("Music")]
    public AudioClip levelCompleteMusic;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out Player player))
        {
            // Заблокировать управление и повернуть игрока вправо
            var pm = player.GetComponent<PlayerMovement>();
            if (pm != null)
            {
                pm.enabled = false;
                pm.facingDirection = 1;
                pm.velocity = Vector2.zero;
            }

            Vector3 rot = player.transform.eulerAngles;
            rot.y = 0f; // строго вправо
            player.transform.eulerAngles = rot;

            var spriteRendererComponent = player.GetActiveRenderer();
            if (spriteRendererComponent != null)
            {
                spriteRendererComponent.freezeAnimation = true;
            }

            PlaySound(flagDownSound);
            AddScoreByFlagHeight(player.transform.position.y);

            StartCoroutine(MoveTo(flag, poleBottom.position));
            StartCoroutine(LevelCompleteSequence(player));
        }
    }

    private void AddScoreByFlagHeight(float playerY)
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col == null || flagScores.Length == 0) return;

        float topY = col.bounds.max.y;
        float bottomY = col.bounds.min.y;

        float normalizedHeight = Mathf.Clamp01((playerY - bottomY) / (topY - bottomY));

        int index = Mathf.FloorToInt((1f - normalizedHeight) * flagScores.Length);

        index = Mathf.Clamp(index, 0, flagScores.Length - 1);

        GameManager.Instance.AddScore(flagScores[index]);
    }

    private IEnumerator LevelCompleteSequence(Player player)
    {
        GameManager.Instance.PauseTimer(true);

        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.isHurryUp = false;
            MusicManager.Instance.StopMusic();
        }


        var spriteRendererComponent = player.GetActiveRenderer();
        var animatedSprite = spriteRendererComponent.GetComponent<AnimatedSprite>();
        float originalMinFrameRate = 3f;

        if (animatedSprite != null)
        {
            originalMinFrameRate = animatedSprite.minFrameRate;
            animatedSprite.minFrameRate = originalMinFrameRate * 3f;
        }

        player.GetComponent<PlayerMovement>().enabled = false;

        Vector3 playerPos = player.transform.position;

        if (playerPos.y > poleBottom.position.y)
        {
            yield return MoveTo(player.transform, poleBottom.position);
        }

        while (Vector3.Distance(flag.position, poleBottom.position) > 0.125f)
        {
            spriteRendererComponent.freezeAnimation = false;
            spriteRendererComponent.showSingleSprite = true;
            yield return null;
        }

        player.transform.position += Vector3.right * 1f;

        Vector3 scale = player.transform.localScale;
        scale.x *= -1;
        player.transform.localScale = scale;

        yield return new WaitForSeconds(0.2f);

        if (spriteRendererComponent != null)
        {
            spriteRendererComponent.showSingleSprite = false;
        }
        yield return new WaitForSeconds(0.1f);

        scale.x *= -1;
        player.transform.localScale = scale;

        AudioSource victoryAudio = PlaySound(levelCompleteMusic);

        yield return MoveTo(player.transform, player.transform.position + Vector3.right);
        yield return MoveTo(player.transform, player.transform.position + Vector3.right + Vector3.down);
        yield return MoveTo(player.transform, castle.position);

        if (animatedSprite != null)
        {
            animatedSprite.minFrameRate = originalMinFrameRate;
        }

        player.gameObject.SetActive(false);

        Coroutine timeRoutine = GameManager.Instance.StartCoroutine(
            GameManager.Instance.ConvertTimeToScore(50f)
        );

        while (true)
        {
            bool musicFinished = victoryAudio == null || !victoryAudio.isPlaying;
            bool timeFinished = GameManager.Instance.timer <= 0;

            if (musicFinished && timeFinished)
                break;

            yield return null;
        }

        yield return new WaitForSeconds(0.5f);

        if (player.fire)
        {
            GameManager.Instance.marioState = GameManager.MarioState.Fire;
        }
        else if (player.big)
        {
            GameManager.Instance.marioState = GameManager.MarioState.Big;
        }
        else
        {
            GameManager.Instance.marioState = GameManager.MarioState.Small;
        }

        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.StopMusic();
        }
        GameManager.Instance.LoadLevel(nextWorld, nextStage);
    }

    private IEnumerator MoveTo(Transform subject, Vector3 position)
    {
        while (Vector3.Distance(subject.position, position) > 0.125f)
        {
            subject.position = Vector3.MoveTowards(subject.position, position, speed * Time.deltaTime);
            yield return null;
        }

        subject.position = position;
    }

    private AudioSource PlaySound(AudioClip clip)
    {
        if (clip == null) return null;

        GameObject tempAudio = new GameObject("TempSound");
        tempAudio.transform.position = transform.position;

        AudioSource src = tempAudio.AddComponent<AudioSource>();
        src.clip = clip;
        src.spatialBlend = 0f;
        src.volume = 1f;
        src.Play();

        Destroy(tempAudio, clip.length);

        return src;
    }
}
