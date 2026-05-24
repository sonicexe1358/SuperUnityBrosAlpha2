using System.Collections;
using UnityEngine;

public class VineBonusTeleport : MonoBehaviour
{
    public string exitObjectName = "VineBonusExit";

    public float moveDuration = 1f;
    public float vineClimbHeight = 3f;
    public bool isTopBonus = true;

    private bool isEntering = false;
    private Transform exitPoint;

    private void Start()
    {
        GameObject exitObj = GameObject.Find(exitObjectName);
        if (exitObj != null)
        {
            exitPoint = exitObj.transform;
        }
        else
        {
            Debug.LogError("Не найден объект выхода: " + exitObjectName);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || isEntering || exitPoint == null)
            return;

        StartCoroutine(EnterBonus(other.transform));
    }

    private IEnumerator EnterBonus(Transform player)
    {
        isEntering = true;

        GameManager.Instance.PauseTimer(true);

        PlayerSpriteRenderer sr = player.GetComponentInChildren<PlayerSpriteRenderer>();
        if (sr != null)
        {
            sr.autoClimbing = true;
        }

        PlayerMovement pm = player.GetComponent<PlayerMovement>();
        pm.velocity = Vector2.zero;
        pm.EnterPipe();

        Vector3 target = transform.position + Vector3.up * vineClimbHeight;
        yield return Move(player, target);

        yield return new WaitForSeconds(0.5f);

        SideScrolling cam = Camera.main.GetComponent<SideScrolling>();
        if (isTopBonus)
        {
            cam.SetLevelType(false, false, true);
            MusicManager.Instance.EnterSkyWorld(GameManager.Instance.world, GameManager.Instance.stage);
        }
        else
        {
            cam.SetLevelType(false, true, false);
            MusicManager.Instance.EnterBonus(GameManager.Instance.world, GameManager.Instance.stage);
        }

        player.position = exitPoint.position;

        pm.velocity = Vector2.zero;
        pm.gravityLocked = true;
        pm.inputLocked = true;

        VineGrowCutscene vine = FindObjectOfType<VineGrowCutscene>();
        vine.PlayGrowth();

        yield return new WaitUntil(() => vine.IsFullyGrown);

        AutoClimb climb = FindObjectOfType<AutoClimb>();
        if (climb != null)
        {
            climb.StartClimb();
        }

        pm.gravityLocked = false;
        pm.inputLocked = false;

        pm.ExitPipe();
        GameManager.Instance.PauseTimer(false);
        isEntering = false;
    }

    private IEnumerator Move(Transform player, Vector3 endPosition)
    {
        float elapsed = 0f;
        Vector3 start = player.position;

        while (elapsed < moveDuration)
        {
            player.position = Vector3.Lerp(start, endPosition, elapsed / moveDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        player.position = endPosition;
    }
}