using UnityEngine;
using TMPro;

public class LoadLevelUI : MonoBehaviour
{
    public TMP_Text levelText;
    public TMP_Text livesText;

    public void SetLevel(int world, int stage, int lives)
    {
        if (levelText != null)
            levelText.text = $"World {world}-{stage}";

        if (livesText != null)
            livesText.text = $"x {lives}";
    }
}