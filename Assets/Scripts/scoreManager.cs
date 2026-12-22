using TMPro;
using UnityEngine;

public class scoreManager : MonoBehaviour
{
    private int score = 0;
    public TMP_Text scoreText;

    public void updateScore()
    {
        score += 1;
        scoreText.text = score.ToString();
    }
}
