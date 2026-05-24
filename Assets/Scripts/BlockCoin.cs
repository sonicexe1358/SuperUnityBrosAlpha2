using System.Collections;
using UnityEngine;

public class BlockCoin : MonoBehaviour
{
    private void Start()
    {
        GameManager.Instance.AddCoin();
        StartCoroutine(Animate());
    }

    private IEnumerator Animate()
    {
        Vector3 startPos = transform.localPosition;
        Vector3 endPos = startPos + Vector3.up * 2f;

        float duration = 0.6f;
        float height = 2.8f;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            float t = elapsed / duration;

            float yOffset = 4f * height * t * (1f - t);

            Vector3 horizontal = Vector3.Lerp(startPos, endPos, t);

            transform.localPosition = horizontal + Vector3.up * yOffset;

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = startPos + Vector3.up * 0f;
        Destroy(gameObject);
    }
}
