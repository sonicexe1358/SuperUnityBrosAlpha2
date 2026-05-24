using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadLevelSceneController : MonoBehaviour
{
    public LoadLevelUI loadLevelUI;
    
    private void Start()
    {
        if (GameManager.Instance != null && loadLevelUI != null)
        {
            loadLevelUI.SetLevel(GameManager.Instance.world, GameManager.Instance.stage, GameManager.Instance.lives);
        }

        StartCoroutine(LoadLevelAsync());
    }

    private IEnumerator LoadLevelAsync()
    {
        yield return new WaitForSeconds(0.5f);

        int world = GameManager.Instance.world;
        int stage = GameManager.Instance.stage;

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync($"{world}-{stage}");
        asyncLoad.allowSceneActivation = false;

        while (!asyncLoad.isDone)
        {
            float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);

            if (asyncLoad.progress >= 0.9f)
            {
                yield return new WaitForSeconds(0.5f);

                asyncLoad.allowSceneActivation = true;

                if (GameManager.Instance != null)
                {
                    GameManager.Instance.StartMusicForCurrentLevel();

                    GameManager.Instance.PauseTimer(false);
                }
            }

            yield return null;
        }
    }
}