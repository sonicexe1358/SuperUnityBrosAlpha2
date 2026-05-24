using UnityEngine;
using System.Collections;

public class Axe : MonoBehaviour
{
    public Bridge bridge;
    public FinalLevelCutscene finalCutscene;
    public SideScrolling cameraController;
    public BowserHealth bowser;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(CutBridge(other.gameObject));
        }
    }

    private IEnumerator CutBridge(GameObject player)
    {
        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        PlayerMovement pm = player.GetComponent<PlayerMovement>();

        rb.linearVelocity = Vector2.zero;
        rb.constraints = RigidbodyConstraints2D.FreezeAll;

        pm.inputLocked = true;

        yield return new WaitForSeconds(0.5f);

        if (bowser != null && !bowser.gameObject.activeInHierarchy)
        {
            bowser = null;
        }

        if (bowser != null)
        {
            bowser.Freeze();
            yield return StartCoroutine(bridge.DestroyBridge());
            bowser.FallFromBridge();
        }


        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        Player p = player.GetComponent<Player>();
        cameraController.StartAutoScroll(164.35f);
        finalCutscene.StartCutscene(p);

        Destroy(gameObject);
    }
}