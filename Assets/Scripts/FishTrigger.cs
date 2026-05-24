using UnityEngine;

public class FishTrigger : MonoBehaviour
{
    public FishSpawner spawner;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            spawner.ActivateSpawner();

            gameObject.SetActive(false);
        }
    }
}