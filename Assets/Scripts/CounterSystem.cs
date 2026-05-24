using UnityEngine;
using TMPro;

public class CounterSystem : MonoBehaviour
{
    public static CounterSystem Instance;

    [Header("UI")]
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI worldText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI scoreText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        UpdateCoins(GameManager.Instance.coins);
        UpdateWorld(GameManager.Instance.world, GameManager.Instance.stage);
    }

    public void UpdateCoins(int coins)
    {
        coinsText.text = "Coins\n" + coins.ToString(" 000");
    }

    public void UpdateWorld(int world, int stage)
    {
        if (world <= 0) world = 1;
        if (stage <= 0) stage = 1;

        worldText.text = "World\n" + " " + world + "-" + stage;
    }

    public void UpdateTime(int time)
    {
        timeText.text = "Time\n" + time.ToString(" 000");
    }

    public void UpdateScore(int score)
    {
        scoreText.text = "Mario\n" + score.ToString("000000");
    }
}