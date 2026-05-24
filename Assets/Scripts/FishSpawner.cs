using System.Collections;
using UnityEngine;

public class FishSpawner : MonoBehaviour
{
    public GameObject fishPrefab;

    public float minDelay = 0.5f;
    public float maxDelay = 2f;

    private bool isActive = false;
    private Coroutine spawnCoroutine;

    public void ActivateSpawner()
    {
        if (isActive) return;

        isActive = true;
        spawnCoroutine = StartCoroutine(SpawnLoop());
    }

    public void StopSpawner()
    {
        if (!isActive) return;

        isActive = false;

        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
        }
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            SpawnFish();

            float delay = Random.Range(minDelay, maxDelay);
            yield return new WaitForSeconds(delay);
        }
    }

    void SpawnFish()
    {
        Vector2 spawnPos = GetSpawnPoint();
        Instantiate(fishPrefab, spawnPos, Quaternion.identity);
    }

    Vector2 GetSpawnPoint()
    {
        Camera cam = Camera.main;

        float height = 2f * cam.orthographicSize;
        float width = height * cam.aspect;

        float margin = 1f;
        float x = Random.Range(-width / 2f + margin, width / 2f - margin);

        float y = transform.position.y;

        Vector3 camPos = cam.transform.position;

        return new Vector2(camPos.x + x, y);
    }
}