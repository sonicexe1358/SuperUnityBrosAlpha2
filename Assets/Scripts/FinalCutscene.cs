using System.Collections;
using UnityEngine;

public class FinalLevelCutscene : MonoBehaviour
{
    public Transform targetNPC;
    public int nextWorld = 1;
    public int nextStage = 1;
    public float stopDistance = 0.2f;

    [Header("Audio")]
    public AudioClip levelCompleteMusic;
    public AudioClip FinishSound;

    [Header("Dialogue")]
    public GameObject[] dialogueObjects;
    public float timeBetweenTexts = 2f;

    private bool activated = false;

    public void StartCutscene(Player player)
    {
        if (activated) return;

        activated = true;
        StartCoroutine(Play(player));
    }

    private void Start()
    {
        foreach (var obj in dialogueObjects)
        {
            obj.SetActive(false);
        }
    }

    private IEnumerator ShowDialogue()
    {
        foreach (var obj in dialogueObjects)
        {
            obj.SetActive(true);
            yield return new WaitForSeconds(timeBetweenTexts);
        }
    }

    private IEnumerator Play(Player player)
    {
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.StopMusic();
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.PauseTimer(true);
        }

        PlaySound(FinishSound);

        PlayerMovement pm = player.GetComponent<PlayerMovement>();

        float targetX = targetNPC.position.x - 1.5f;

        float dir = targetX > player.transform.position.x ? 1f : -1f;

        Vector3 rot = player.transform.eulerAngles;
        rot.y = dir > 0 ? 0f : 180f;
        player.transform.eulerAngles = rot;

        pm.StartAutoMove(dir);

        while (Mathf.Abs(player.transform.position.x - targetX) > stopDistance)
        {
            yield return null;
        }

        pm.StopAutoMove();
        pm.inputLocked = true;
        pm.velocity = Vector2.zero;

        PlayerSpriteRenderer sr = player.GetComponentInChildren<PlayerSpriteRenderer>();

        sr.run.enabled = false;
        sr.freezeAnimation = false;
        sr.showSingleSprite = true;
        sr.animSprite1 = sr.idle;

        player.transform.position = new Vector3(
            targetX,
            player.transform.position.y,
            player.transform.position.z
        );

        yield return new WaitForSeconds(0.3f);

        Vector3 scale = player.transform.localScale;
        scale.x = Mathf.Abs(scale.x);
        player.transform.localScale = scale;

        yield return StartCoroutine(ShowDialogue());

        AudioSource audio = PlaySound(levelCompleteMusic);

        yield return new WaitForSeconds(3f);

        while (audio != null && audio.isPlaying)
            yield return null;

        yield return new WaitForSeconds(1f);

         GameManager.Instance.LoadLevel(nextWorld, nextStage);
    }

    private AudioSource PlaySound(AudioClip clip)
    {
        if (clip == null) return null;

        GameObject temp = new GameObject("TempAudio");
        AudioSource src = temp.AddComponent<AudioSource>();

        src.clip = clip;
        src.Play();

        Destroy(temp, clip.length);

        return src;
    }
}