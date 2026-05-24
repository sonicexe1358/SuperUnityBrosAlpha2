using UnityEngine;

public static class Extensions
{
    private static LayerMask layerMask = LayerMask.GetMask("Default", "Ground", "Platform");
    public static bool Raycast(this Rigidbody2D rigidbody, Vector2 direction, float distance = 0.375f)
    {
        if (rigidbody.isKinematic)
        {
            return false;
        }

        float radius = 0.25f;

        RaycastHit2D hit = Physics2D.CircleCast(rigidbody.position, radius, direction.normalized, distance, layerMask);
        return hit.collider != null && hit.rigidbody != rigidbody;
    }

    public static bool DotTest(this Transform transform, Transform other, Vector2 testDirection, float threshold = 0.25f)
    {
        Vector2 direction = other.position - transform.position;
        return Vector2.Dot(direction.normalized, testDirection) > threshold;
    }
}
