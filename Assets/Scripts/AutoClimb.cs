using System.Collections;
using UnityEngine;

public class AutoClimb : MonoBehaviour
{
    public float climbHeight = 3f;     // на сколько поднимается Марио
    public float climbDuration = 1f;   // время подъёма
    private bool isClimbing = false;
    private VineGrowCutscene vine;
    private Transform playerInside;

    private void Start()
    {
        vine = GetComponentInParent<VineGrowCutscene>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = other.transform;

        // НЕ запускаем сразу!
    }

    public void StartClimb()
    {
        if (isClimbing || playerInside == null)
            return;

        StartCoroutine(Climb(playerInside));
    }

    private IEnumerator Climb(Transform player)
    {
        isClimbing = true;

        // Отключаем управление игроком
        PlayerMovement pm = player.GetComponent<PlayerMovement>();
        if (pm != null)
            pm.enabled = false;

        PlayerSpriteRenderer sr = player.GetComponentInChildren<PlayerSpriteRenderer>();
        if (sr != null)
        {
            sr.autoClimbing = true;
        }

        Vector3 startPos = player.position;
        Vector3 endPos = startPos + Vector3.up * climbHeight;

        float elapsed = 0f;
        while (elapsed < climbDuration)
        {
            player.position = Vector3.Lerp(startPos, endPos, elapsed / climbDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        player.position = endPos;

        // Включаем управление игроком обратно
        if (pm != null)
            pm.enabled = true;

        if (sr != null)
        {
            sr.autoClimbing = false;
        }

        isClimbing = false;
    }
}