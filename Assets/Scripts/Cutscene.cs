using System.Collections;
using UnityEngine;

public class Cutscene : MonoBehaviour
{
    public Transform pipeTarget;
    public float stopDistance = 0.1f;

    private bool activated = false;
    public PipeCutscene pipeCutscene;
    private float originalMoveSpeed;
    private float originalRunSpeed;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated) return;

        PlayerMovement pm = other.GetComponent<PlayerMovement>();
        if (pm != null)
        {
            activated = true;
            StartCoroutine(PlayCutscene(pm));
        }
    }

    private IEnumerator PlayCutscene(PlayerMovement pm)
    {
        GameManager.Instance.PauseTimer(true);

        Transform player = pm.transform;

        float originalMoveSpeed = pm.moveSpeed;
        float originalRunSpeed = pm.runSpeed;

        pm.moveSpeed = 2.8f;
        pm.runSpeed = 6f;

        float dir = pipeTarget.position.x > player.position.x ? 1 : -1;

        pm.StartAutoMove(dir);

        while (Mathf.Abs(player.position.x - pipeTarget.position.x) > stopDistance)
        {
            yield return null;
        }

        pm.velocity = Vector2.zero;

        player.position = new Vector3(pipeTarget.position.x, player.position.y, player.position.z);

        if (pipeCutscene != null)
        {
            pipeCutscene.isEntering = true;
            yield return pipeCutscene.EnterPipeFromCutscene(player);
            GameManager.Instance.PauseTimer(false);
            pipeCutscene.isEntering = false;
        }
        pm.StopAutoMove();

        pm.moveSpeed = originalMoveSpeed;
        pm.runSpeed = originalRunSpeed;
    }
}