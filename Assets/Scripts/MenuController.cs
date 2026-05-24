using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Collections;

public class MenuController : MonoBehaviour
{
    [Header("Cursor Settings")]
    public RectTransform cursor;
    public float offsetX = -100f;

    public List<Button> buttons = new List<Button>();
    private int currentIndex = 0;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;

        StartCoroutine(DelayedRefresh());
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Update()
    {
        if (cursor == null || buttons.Count == 0) return;

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            MoveCursor(-1);
        }

        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            MoveCursor(1);
        }

        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (buttons[currentIndex] != null)
            {
                Debug.Log("Clicked button: " + buttons[currentIndex].name);
                buttons[currentIndex].onClick.Invoke();
            }
        }
    }

    private void MoveCursor(int direction)
    {
        if (buttons.Count == 0) return;

        int startIndex = currentIndex;

        do
        {
            currentIndex += direction;

            if (currentIndex < 0) currentIndex = buttons.Count - 1;
            if (currentIndex >= buttons.Count) currentIndex = 0;

            if (currentIndex == startIndex && buttons[currentIndex] == null) return;

        } while (buttons[currentIndex] == null);

        Debug.Log("Cursor moved to index: " + currentIndex + " (" + buttons[currentIndex].name + ")");
        UpdateCursor();
    }

    private void UpdateCursor()
    {
        if (cursor == null || buttons.Count == 0 || buttons[currentIndex] == null) return;
        RectTransform target = buttons[currentIndex].GetComponent<RectTransform>();
        cursor.position = target.position + new Vector3(offsetX, 0, 0);
    }

    public void RefreshButtons()
    {
        buttons.Clear();
        Button[] foundButtons = FindObjectsOfType<Button>(true);
        foreach (var btn in foundButtons)
        {
            if (btn.gameObject.activeInHierarchy)
                buttons.Add(btn);
        }

        Debug.Log("MenuCursor: Found buttons = " + buttons.Count);
        currentIndex = 0;
        UpdateCursor();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(DelayedRefresh());
    }

    private IEnumerator DelayedRefresh()
    {
        yield return null;
        RefreshButtons();
    }
}