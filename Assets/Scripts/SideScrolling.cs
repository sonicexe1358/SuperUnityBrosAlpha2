using UnityEngine;

public class SideScrolling : MonoBehaviour
{
    private Transform player;

    [Header("Y Positions")]
    public float height = 6.5f;
    public float undergroundHeight = -9.5f;
    public float bonusHeight = -20f;

    [Header("X Positions")]
    public float normalX = 0f;
    public float bonusX = 0f;

    [Header("Camera Bounds")]
    public float maxXOverworld;
    public float maxXUnderground;
    public float maxXTopBonus;

    [Header("Exit Offset")]
    public float exitOffsetX = 6f;

    [Header("Auto Scrolling")]
    private bool isAutoScrolling = false;
    private float autoScrollTargetX;
    public float autoScrollSpeed = 5f;

    [Header("Top Bonus Camera")]
    public float topBonusX = 0f;
    public float topBonusY = 15f;

    private bool isBonusLevel = false;
    private bool isTopBonus = false;

    private void Awake()
    {
        player = GameObject.FindWithTag("Player").transform;
    }

    private void LateUpdate()
    {
        Vector3 cameraposition = transform.position;

        if (isAutoScrolling)
        {
            cameraposition.x = Mathf.MoveTowards(
                cameraposition.x,
                autoScrollTargetX,
                autoScrollSpeed * Time.deltaTime
            );

            transform.position = cameraposition;
            return;
        }


        if (!isBonusLevel)
        {
            float targetX = Mathf.Max(cameraposition.x, player.position.x);

            float currentMaxX;

            if (isTopBonus)
                currentMaxX = maxXTopBonus;
            else if (cameraposition.y == undergroundHeight)
                currentMaxX = maxXUnderground;
            else
                currentMaxX = maxXOverworld;

            cameraposition.x = Mathf.Min(targetX, currentMaxX);
        }

        transform.position = cameraposition;
    }

    public void SnapToExit(Vector3 exitPosition)
    {
        Vector3 cameraposition = transform.position;

        cameraposition.x = exitPosition.x + exitOffsetX;

        float currentMaxX;

        if (isTopBonus)
            currentMaxX = maxXTopBonus;
        else if (cameraposition.y == undergroundHeight)
            currentMaxX = maxXUnderground;
        else
            currentMaxX = maxXOverworld;
        cameraposition.x = Mathf.Min(cameraposition.x, currentMaxX);

        transform.position = cameraposition;
    }

    public void StartAutoScroll(float targetX)
    {
        isAutoScrolling = true;
        autoScrollTargetX = targetX;
        maxXOverworld = targetX;
    }

    public void SetLevelType(bool underground, bool bonus, bool topBonus = false)
    {
        isBonusLevel = bonus;
        isTopBonus = topBonus;

        Vector3 cameraposition = transform.position;

        if (isTopBonus)
        {
            cameraposition.y = topBonusY;
            cameraposition.x = topBonusX;
        }
        else if (bonus)
        {
            cameraposition.y = bonusHeight;
            cameraposition.x = bonusX;
        }
        else if (underground)
        {
            cameraposition.y = undergroundHeight;
            cameraposition.x = normalX;
        }
        else
        {
            cameraposition.y = height;
            cameraposition.x = normalX;
        }

        transform.position = cameraposition;
    }

    public void ResetCameraPosition(bool underground, bool bonus)
    {
        Vector3 cameraposition = transform.position;

        if (bonus)
        {
            cameraposition.y = bonusHeight;
            cameraposition.x = bonusX;
        }
        else if (underground)
        {
            cameraposition.y = undergroundHeight;
            cameraposition.x = Mathf.Max(cameraposition.x, player.position.x);
        }
        else
        {
            cameraposition.y = height;
            cameraposition.x = Mathf.Max(cameraposition.x, player.position.x);
        }

        transform.position = cameraposition;
    }
}
