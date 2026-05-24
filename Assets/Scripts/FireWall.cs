using UnityEngine;

public class FireWallRotate : MonoBehaviour
{
    public float rotateSpeed = 100f;

    private Renderer rend;

    private void Awake()
    {
        rend = GetComponentInChildren<Renderer>();
    }

    void Update()
    {
        if (!rend.isVisible) return;

        transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);
    }
}