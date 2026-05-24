using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class LineStretch : MonoBehaviour
{
    public SpriteRenderer platform;
    public SpriteRenderer corner;
    private SpriteRenderer rope;
    public LinkedPlatforms manager;

    void Awake()
    {
        rope = GetComponent<SpriteRenderer>();
    }

    void LateUpdate()
    {
        if (manager != null && manager.IsBroken())
        {
            return;
        }

        if (platform == null || corner == null) return;

        float topY = platform.bounds.max.y;

        float bottomY = corner.bounds.min.y;

        float centerY = (topY + bottomY) / 2f;

        float height = Mathf.Abs(topY - bottomY);

        transform.position = new Vector3(transform.position.x, centerY, transform.position.z);

        rope.size = new Vector2(rope.size.x, height);
    }
}