using UnityEngine;

public class LinkedPlatforms : MonoBehaviour
{
    [Header("Platforms")]
    public Rigidbody2D platformA;
    public Rigidbody2D platformB;

    [Header("Limits")]
    public Transform topLimitA; // скругление для A
    public Transform topLimitB; // скругление для B
    public Transform bottomLimitA;
    public Transform bottomLimitB;

    [Header("Movement")]
    public float maxSpeed = 3f;
    public float acceleration = 5f;
    public float deceleration = 6f;

    private float speedA = 0f;
    private float speedB = 0f;

    private bool playerOnA;
    private bool playerOnB;
    private bool isBroken = false;

    private void FixedUpdate()
    {
        if (isBroken) return;

        float posA = platformA.position.y;
        float posB = platformB.position.y;

        float bottomA = bottomLimitA.position.y;
        float bottomB = bottomLimitB.position.y;

        float targetSpeedA = 0f;
        float targetSpeedB = 0f;

        if (playerOnA)
        {
            if (posA > bottomA)
                targetSpeedA = -maxSpeed;

            if (posB < topLimitB.position.y)
                targetSpeedB = maxSpeed;
        }
        else if (playerOnB)
        {
            if (posA < topLimitA.position.y)
                targetSpeedA = maxSpeed;

            if (posB > bottomB)
                targetSpeedB = -maxSpeed;
        }

        speedA = Mathf.MoveTowards(speedA, targetSpeedA,
            (targetSpeedA == 0 ? deceleration : acceleration) * Time.fixedDeltaTime);

        speedB = Mathf.MoveTowards(speedB, targetSpeedB,
            (targetSpeedB == 0 ? deceleration : acceleration) * Time.fixedDeltaTime);

        MovePlatform(platformA, ref speedA, topLimitA, bottomLimitA);
        MovePlatform(platformB, ref speedB, topLimitB, bottomLimitB);

        playerOnA = false;
        playerOnB = false;
    }

    private void MovePlatform(Rigidbody2D rb, ref float speed, Transform topLimit, Transform bottomLimit)
    {
        float currentY = rb.position.y;
        float nextY = currentY + speed * Time.fixedDeltaTime;

        float topOffset = topLimit.GetComponent<SpriteRenderer>().bounds.extents.y;
        float topY = topLimit.position.y - topOffset;
        float bottomY = bottomLimit.position.y;

        if (nextY <= bottomY)
        {
            BreakPlatforms();
            return;
        }

        // 🔼 ВЕРХ
        if (nextY >= topY)
        {
            BreakPlatforms();
            return;
        }

        rb.MovePosition(new Vector2(rb.position.x, nextY));
    }

    void BreakPlatforms()
    {
        if (isBroken) return;
        isBroken = true;

        speedA = 0;
        speedB = 0;

        platformA.bodyType = RigidbodyType2D.Dynamic;
        platformB.bodyType = RigidbodyType2D.Dynamic;

        platformA.gravityScale = 1f;
        platformB.gravityScale = 1f;
    }

    public void SetPlayerOnPlatform(Rigidbody2D platform)
    {
        if (platform == platformA)
            playerOnA = true;

        if (platform == platformB)
            playerOnB = true;
    }

    public bool IsBroken()
    {
        return isBroken;
    }
}