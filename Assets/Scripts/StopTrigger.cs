using UnityEngine;

public class StopTrigger : MonoBehaviour
{
    public FishSpawner spawner;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            spawner.StopSpawner();

            gameObject.SetActive(false);
        }
    }
}