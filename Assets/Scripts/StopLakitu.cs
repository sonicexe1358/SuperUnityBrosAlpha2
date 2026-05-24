using UnityEngine;

public class StopLakitu : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Lakitu lakitu = FindFirstObjectByType<Lakitu>();
            if (lakitu != null)
            {
                lakitu.isRetreating = true;
            }

            gameObject.SetActive(false);
        }
    }
}