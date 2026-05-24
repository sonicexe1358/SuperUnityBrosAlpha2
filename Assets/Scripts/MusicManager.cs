using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [System.Serializable]
    public class LevelMusic
    {
        public int world;
        public int stage;
        public AudioClip overworld;
        public AudioClip underground;
        public AudioClip underwater;
        public AudioClip Skyworld;
        public AudioClip castle;
        public AudioClip bonus;
        public bool shortIntro = false;
    }

    public LevelMusic[] levelMusic;

    [Header("Special Music")]
    public AudioClip starMusic;

    private AudioSource audioSource;

    private AudioClip previousMusic;

    [Header("Hurry Up")]
    public AudioClip hurryUpMusic;
    public AudioClip hurryWarningSound;

    public bool isHurryUp = false;
    private AudioClip savedMusicBeforeHurry;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.loop = true;
        audioSource.spatialBlend = 0f;
        audioSource.playOnAwake = false;
    }

    public void PlayLevelMusic(int world, int stage, bool underground = false, bool underwater = false, bool bonus = false)
    {
        LevelMusic music = GetLevelMusic(world, stage);
        if (music == null) return;

        audioSource.loop = true;

        if (bonus && music.bonus != null)
            audioSource.clip = music.bonus;
        else if (underground)
            audioSource.clip = underwater && music.underwater != null ? music.underwater : music.underground;
        else
            audioSource.clip = music.overworld;

        audioSource.Play();
    }

    public void StartHurryUp()
    {
        if (isHurryUp || hurryUpMusic == null) return;

        isHurryUp = true;

        StartCoroutine(HurryUpSequence());
    }

    private IEnumerator HurryUpSequence()
    {
        isHurryUp = true;

        audioSource.Stop();

        audioSource.loop = false;

        if (hurryWarningSound != null)
        {
            audioSource.clip = hurryWarningSound;
            audioSource.Play();

            yield return new WaitForSeconds(hurryWarningSound.length);
        }

        audioSource.clip = hurryUpMusic;
        audioSource.loop = true;
        audioSource.Play();
    }

    public void StopHurryUp(int world, int stage)
    {
        if (!isHurryUp) return;

        isHurryUp = false;

        ResumeLevelMusic(world, stage);
    }

    public void StartLevelMusic(int world, int stage)
    {
        if (isHurryUp) return;

        LevelMusic music = GetLevelMusic(world, stage);
        if (music == null) return;

        if (music.shortIntro)
        {
            StartCoroutine(PlayShortIntro(music.overworld));
        }
        else
        {
            audioSource.clip = music.overworld;
            audioSource.loop = true;
            audioSource.Play();
        }
    }

    private IEnumerator PlayShortIntro(AudioClip clip)
    {
        audioSource.clip = clip;
        audioSource.loop = false;
        audioSource.Play();

        yield return new WaitForSeconds(2.25f);

        audioSource.Stop();
    }

    public void EnterUnderground(int world, int stage, bool underwater)
    {
        if (isHurryUp) return;

        LevelMusic music = GetLevelMusic(world, stage);
        if (music == null) return;

        audioSource.loop = true;

        if (underwater && music.underwater != null)
            audioSource.clip = music.underwater;
        else
            audioSource.clip = music.underground;

        audioSource.Play();
    }

    public void EnterBonus(int world, int stage)
    {
        if (isHurryUp) return;

        LevelMusic music = GetLevelMusic(world, stage);
        if (music == null || music.bonus == null) return;

        audioSource.clip = music.bonus;
        audioSource.loop = true;
        audioSource.Play();
    }

    private LevelMusic GetLevelMusic(int world, int stage)
    {
        foreach (var music in levelMusic)
        {
            if (music.world == world && music.stage == stage)
                return music;
        }
        return null;
    }

    public void EnterSkyWorld(int world, int stage)
    {
        if (isHurryUp) return;

        LevelMusic music = GetLevelMusic(world, stage);
        if (music == null || music.Skyworld == null) return;

        audioSource.clip = music.Skyworld;
        audioSource.loop = true;
        audioSource.Play();
    }

    public void ResumeLevelMusic(int world, int stage)
    {
        if (isHurryUp) return;

        LevelMusic music = GetLevelMusic(world, stage);
        if (music == null) return;

        audioSource.loop = true;
        audioSource.clip = music.overworld;
        audioSource.Play();
    }

    public void StartStarMusic()
    {
        if (starMusic == null) return;

        previousMusic = audioSource.clip;

        audioSource.clip = starMusic;
        audioSource.loop = true;
        audioSource.Play();
    }

    public void ResumeLevelMusicAfterStar(int world, int stage)
    {
        if (previousMusic != null)
        {
            audioSource.clip = previousMusic;
            audioSource.loop = true;
            audioSource.Play();
        }
    }

    public void StopMusic()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }

    public void PauseMusic()
    {
        if (audioSource != null && audioSource.isPlaying)
            audioSource.Pause();
    }

    public void ResumeMusic()
    {
        if (audioSource != null)
            audioSource.UnPause();
    }
}