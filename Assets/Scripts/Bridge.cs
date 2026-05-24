using UnityEngine;
using System.Collections;

public class Bridge : MonoBehaviour
{
    public Transform[] blocks;
    public AudioClip breakSound;

    public IEnumerator DestroyBridge()
    {
        foreach (Transform block in blocks)
        {
            PlaySound(breakSound, block.position);

            Destroy(block.gameObject);

            yield return new WaitForSeconds(0.1f);
        }
    }

    private void PlaySound(AudioClip clip, Vector3 position)
    {
        if (clip == null) return;

        GameObject temp = new GameObject("BridgeBreakSound");
        temp.transform.position = position;

        AudioSource source = temp.AddComponent<AudioSource>();
        source.clip = clip;
        source.spatialBlend = 0f;
        source.Play();

        Destroy(temp, clip.length);
    }
}