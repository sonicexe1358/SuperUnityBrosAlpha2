using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public Transform spawnPoint;
    public bool isUnderground;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Vector3 pos = spawnPoint != null ? spawnPoint.position : transform.position;
            GameManager.Instance.SetCheckpoint(pos, isUnderground);
            Debug.Log("Checkpoint spawn set to: " + pos + ", underground: " + isUnderground);
        }
    }
}