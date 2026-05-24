using UnityEngine;

public class DeathBarrier : MonoBehaviour
{
    [Header("Sound")]
    public AudioClip deathBarrierSound;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (MusicManager.Instance != null)
                MusicManager.Instance.StopMusic();

            if (deathBarrierSound != null)
            {
                audioSource.PlayOneShot(deathBarrierSound);
            }

            other.gameObject.SetActive(false);
            GameManager.Instance.ResetLevel(3f);
        }
        else
        {
            Fireball fireball = other.GetComponent<Fireball>();
            if (fireball != null)
            {
                fireball.ExplodeSilent();
            }
            else
            {
                Destroy(other.gameObject);
            }
        }
    }
}