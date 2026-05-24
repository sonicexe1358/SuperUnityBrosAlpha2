using System.Collections;
using UnityEngine;

public class TopBonusExitTrigger : MonoBehaviour
{
    public Transform respawnPoint; // куда возвращаем игрока
    public float delayBeforeTeleport = 2f;

    private bool isTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isTriggered) return;
        if (!other.CompareTag("Player")) return;

        PlayerMovement pm = other.GetComponent<PlayerMovement>();
        if (pm == null) return;

        isTriggered = true;
        StartCoroutine(ExitSequence(other.transform, pm));
    }

    private IEnumerator ExitSequence(Transform player, PlayerMovement pm)
    {
        // ❌ отключаем управление
        pm.enabled = false;
        pm.velocity = Vector2.zero;

        // ⏸️ можно остановить таймер
        GameManager.Instance.PauseTimer(true);

        // ⏳ задержка (типо "уход за экран")
        yield return new WaitForSeconds(delayBeforeTeleport);

        // 🎥 возвращаем камеру в обычный мир
        Camera.main.GetComponent<SideScrolling>()
            .SetLevelType(false, false);

        Camera.main.GetComponent<SideScrolling>()
            .SnapToExit(respawnPoint.position);

        // 🎵 возвращаем обычную музыку
        MusicManager.Instance.ResumeLevelMusic(GameManager.Instance.world, GameManager.Instance.stage);

        // 📍 телепорт игрока
        player.position = respawnPoint.position;

        yield return new WaitForSeconds(0.2f);

        // ✅ включаем управление обратно
        pm.enabled = true;

        GameManager.Instance.PauseTimer(false);

        isTriggered = false;
    }
}