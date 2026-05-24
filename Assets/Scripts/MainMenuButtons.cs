using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuButtons : MonoBehaviour
{
    public Button startButton;
    public Button exitButton;

    private void Start()
    {
        if (startButton != null)
            startButton.onClick.AddListener(StartGame);

        if (exitButton != null)
            exitButton.onClick.AddListener(ExitGame);
    }

    private void StartGame()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartNewGame();
        }
        else
        {
            GameObject gmObj = new GameObject("GameManager");
            gmObj.AddComponent<GameManager>();
            GameManager.Instance.StartNewGame();
        }
    }

    private void ExitGame()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.ExitGame();
        else
            Application.Quit();
    }
}