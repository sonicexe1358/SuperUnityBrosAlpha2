using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum MarioState
    {
        Small,
        Big,
        Fire
    }

    public MarioState marioState = MarioState.Small;

    public static GameManager Instance { get; private set; }
    private bool isPaused = false;
    public int world { get; private set; }
    public int stage { get; private set; }
    public int lives { get; private set; }
    public int coins { get; private set; }
    public int score { get; private set; }
    public bool IsGamePaused { get; private set; }
    private int jumpComboCount = 0;
    private int shellComboCount = 0;
    private float comboResetTime = 3f;
    private Coroutine jumpComboCoroutine;
    private Coroutine shellComboCoroutine;
    private readonly int[] jumpComboScores = { 100, 200, 400, 500, 800, 1000, 2000, 4000, 5000, 8000 };
    private readonly int[] shellComboScores = { 500, 800, 1000, 2000, 4000, 5000, 8000 };

    [Header("Sounds")]
    public AudioClip pauseSound;
    public AudioClip resumeSound;
    public AudioClip coinSound;
    public AudioClip lifeSound;
    private AudioSource audioSource;

    [Header("Time")]
    public int levelTime = 400;
    public float timerSpeed = 1.5f;
    public float timer;
    public Vector3 checkpointPosition { get; private set; }

    public bool isUnderground { get; private set; }
    public bool isBonusLevel { get; private set; }
    private bool timerPaused = false;
    private int targetWorld;
    private int targetStage;
    public bool isUndergroundLevel { get; private set; }
    public bool hurryUpTriggered = false;
    private void Awake()
    {
        if (Instance != null)
        {
            DestroyImmediate(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.ignoreListenerPause = true;
        audioSource.spatialBlend = 0f;
    }

    public void StartMusicForCurrentLevel()
    {
        if (MusicManager.Instance == null) return;


        if (isBonusLevel)
            MusicManager.Instance.EnterBonus(world, stage);
        else if (isUndergroundLevel)
            MusicManager.Instance.EnterUnderground(world, stage, false);
        else
            MusicManager.Instance.StartLevelMusic(world, stage);
    }
    public void PauseTimer(bool pause)
    {
        timerPaused = pause;
    }

    public void Start()
    {
        Application.targetFrameRate = 60;
        ShowMainMenu();

        if (GameManager.Instance != null)
            GameManager.Instance.enabled = false;
    }

    public void ShowMainMenu()
    {
        marioState = MarioState.Small;
        SceneManager.LoadScene("MainMenu");
    }

    public void StartNewGame()
    {
        NewGame();
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        // Для редактора чтобы сразу выйти лол
        UnityEditor.EditorApplication.isPlaying = false;
#else
    // для приложения 
    Application.Quit();
#endif
    }

    private void Update()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        if (!isPaused && !timerPaused && timer > 0f && sceneName != "MainMenu" && sceneName != "GameOverScreen")
        {
            timer -= Time.deltaTime * timerSpeed;

            if (CounterSystem.Instance != null)
                CounterSystem.Instance.UpdateTime(Mathf.CeilToInt(timer));

            if (!hurryUpTriggered && timer <= 100f)
            {
                hurryUpTriggered = true;

                if (MusicManager.Instance != null)
                    MusicManager.Instance.StartHurryUp();
            }

            if (timer <= 0f)
            {
                timer = 0f;

                if (MusicManager.Instance != null)
                    MusicManager.Instance.StopMusic();

                Player player = FindObjectOfType<Player>();
                if (player != null && !player.dead)
                {
                    player.Death();
                }
            }
        }

        if (sceneName == "MainMenu" || sceneName == "GameOverScreen")
        {
            if (CounterSystem.Instance != null)
                CounterSystem.Instance.UpdateTime(0);
        }

        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (sceneName != "LoadLevelScene" && sceneName != "MainMenu" && sceneName != "GameOverScreen")
            {
                TogglePause();
            }
        }
    }

    private void TogglePause()
    {
        IsGamePaused = !IsGamePaused;

        if (IsGamePaused)
        {
            Time.timeScale = 0f;
            AudioListener.pause = true;
            PlaySound(pauseSound, true);
            MusicManager.Instance?.PauseMusic();
        }
        else
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            PlaySound(resumeSound, true);
            MusicManager.Instance?.ResumeMusic();
        }
    }

    private IEnumerator MuteAllExceptResume(float duration)
    {
        AudioSource[] allSources = FindObjectsOfType<AudioSource>();

        float[] originalVolumes = new float[allSources.Length];
        for (int i = 0; i < allSources.Length; i++)
        {
            originalVolumes[i] = allSources[i].volume;

            if (!allSources[i].ignoreListenerPause)
                allSources[i].volume = 0f;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        for (int i = 0; i < allSources.Length; i++)
            allSources[i].volume = originalVolumes[i];
    }
    public void AddCoin()
    {
        coins++;
        AddScore(200);
        PlaySound(coinSound);

        if (CounterSystem.Instance != null)
            CounterSystem.Instance.UpdateCoins(coins);

        if (coins == 100)
        {
            AddLife();
            coins = 0;

            if (CounterSystem.Instance != null)
                CounterSystem.Instance.UpdateCoins(coins);
        }
    }

    public void AddLife()
    {
        lives++;
        PlaySound(lifeSound);
    }

    public void AddScore(int points)
    {
        score += points;
        if (CounterSystem.Instance != null)
        {
            CounterSystem.Instance.UpdateScore(score);
        }
    }

    public void AddJumpCombo()
    {
        jumpComboCount++;
        int index = Mathf.Min(jumpComboCount - 1, jumpComboScores.Length - 1);
        int points = jumpComboScores[index];

        AddScore(points);

        if (points >= 8000)
        {
            AddLife();
        }

        if (jumpComboCoroutine != null)
            StopCoroutine(jumpComboCoroutine);
        jumpComboCoroutine = StartCoroutine(ResetJumpCombo());
    }

    private IEnumerator ResetJumpCombo()
    {
        yield return new WaitForSeconds(comboResetTime);
        jumpComboCount = 0;
    }

    public void AddShellCombo()
    {
        shellComboCount++;
        int index = Mathf.Min(shellComboCount - 1, shellComboScores.Length - 1);
        int points = shellComboScores[index];

        AddScore(points);

        if (points >= 8000)
            AddLife();

        if (shellComboCoroutine != null)
            StopCoroutine(shellComboCoroutine);
        shellComboCoroutine = StartCoroutine(ResetShellCombo());
    }

    public IEnumerator ResetShellCombo()
    {
        yield return new WaitForSeconds(comboResetTime);
        shellComboCount = 0;
    }

    public void ResetAllCombos()
    {
        if (jumpComboCoroutine != null)
        {
            StopCoroutine(jumpComboCoroutine);
            jumpComboCoroutine = null;
        }
        jumpComboCount = 0;

        if (shellComboCoroutine != null)
        {
            StopCoroutine(shellComboCoroutine);
            shellComboCoroutine = null;
        }
        shellComboCount = 0;
    }

    private void PlaySound(AudioClip clip, bool ignorePause = false)
    {
        if (clip == null) return;

        GameObject temp = new GameObject("TempAudio");
        temp.transform.position = Vector3.zero;

        AudioSource src = temp.AddComponent<AudioSource>();
        src.clip = clip;
        src.spatialBlend = 0f;
        src.ignoreListenerPause = ignorePause;
        src.Play();

        Destroy(temp, clip.length);
    }

    private IEnumerator ResumeWithMute(float duration)
    {
        AudioListener.pause = false;

        PlaySound(resumeSound, true);

        AudioListener.volume = 0f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        AudioListener.volume = 1f;
    }

    public void SetCheckpoint(Vector3 position, bool underground)
    {
        checkpointPosition = position;
        isUndergroundLevel = underground;
    }

    private void NewGame()
    {
        lives = 3;
        marioState = MarioState.Small;
        checkpointPosition = Vector3.zero;
        LoadLevel(1, 1);
    }

    public void LoadLevel(int world, int stage)
    {
        PlayerMovement player = FindObjectOfType<PlayerMovement>();
        if (player != null)
            player.enabled = true;

        this.enabled = true;

        isUndergroundLevel = false;
        isBonusLevel = false;

        this.world = world;
        this.stage = stage;

        hurryUpTriggered = false;

        if (MusicManager.Instance != null)
            MusicManager.Instance.StopHurryUp(world, stage);

        checkpointPosition = Vector3.zero;

        timer = levelTime;

        if (CounterSystem.Instance != null)
            CounterSystem.Instance.UpdateTime((int)timer);

        if (CounterSystem.Instance != null)
            CounterSystem.Instance.UpdateWorld(world, stage);

        PauseTimer(true);

        SceneManager.LoadScene("LoadLevelScene");
    }

    public IEnumerator StartMusic()
    {
        yield return null;

        if (MusicManager.Instance != null)
            MusicManager.Instance.StartLevelMusic(world, stage);
    }
    public void NextLevel()
    {
        LoadLevel(world, stage + 1);
    }

    public void ResetLevel(float delay)
    {
        Invoke(nameof(ResetLevel), delay);
    }

    public void ResetLevel()
    {
        lives--;
        timer = levelTime;
        PauseTimer(false);
        marioState = MarioState.Small;

        if (lives > 0)
        {
            targetWorld = world;
            targetStage = stage;

            hurryUpTriggered = false;

            if (MusicManager.Instance != null)
                MusicManager.Instance.StopHurryUp(world, stage);

            if (checkpointPosition != Vector3.zero)
            {
                SceneManager.sceneLoaded += MovePlayerToCheckpointFromLoadScene;
                SceneManager.LoadScene("LoadLevelScene");
            }
            else
            {
                LoadLevel(world, stage);
            }
        }
        else
        {
            GameOver();
        }
    }
    private void MovePlayerToCheckpointFromLoadScene(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= MovePlayerToCheckpointFromLoadScene;

        SceneManager.sceneLoaded += MovePlayerToCheckpointAfterLevel;
        SceneManager.LoadScene(GetLevelSceneName(targetWorld, targetStage));
    }

    private void MovePlayerToCheckpointAfterLevel(Scene scene, LoadSceneMode mode)
    {
        Player player = FindObjectOfType<Player>();
        if (player != null)
        {
            player.transform.position = checkpointPosition;

            SideScrolling cam = FindObjectOfType<SideScrolling>();
            if (cam != null)
            {
                bool bonus = false;
                cam.ResetCameraPosition(isUndergroundLevel, bonus);
            }

            if (MusicManager.Instance != null)
            {
                MusicManager.Instance.StopMusic();

                bool bonus = false;
                if (bonus)
                    MusicManager.Instance.EnterBonus(world, stage);
                else if (isUndergroundLevel)
                    MusicManager.Instance.EnterUnderground(world, stage, false);
                else
                    MusicManager.Instance.StartLevelMusic(world, stage);
            }
        }

        SceneManager.sceneLoaded -= MovePlayerToCheckpointAfterLevel;
        timer = levelTime;
        PauseTimer(false);
    }

    private string GetLevelSceneName(int world, int stage)
    {
        return $"World{world}-{stage}";
    }

    private void GameOver()
    {
        StartCoroutine(ShowGameOverScreen());
    }

    private IEnumerator ShowGameOverScreen()
    {
        SceneManager.LoadScene("GameOverScreen");

        yield return new WaitForSecondsRealtime(8.1f);

        Start();
    }

    public IEnumerator ConvertTimeToScore(float pointsPerSecond)
    {
        while (timer > 0f)
        {
            int points = Mathf.CeilToInt(pointsPerSecond);
            AddScore(points);

            timer -= 1f;
            if (CounterSystem.Instance != null)
                CounterSystem.Instance.UpdateTime(Mathf.CeilToInt(timer));

            yield return new WaitForSeconds(0.01f);
        }

        timer = 0f;
    }
}



