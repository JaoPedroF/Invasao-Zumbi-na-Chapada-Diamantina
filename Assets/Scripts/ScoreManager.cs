using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public int score = 0;
    public TMP_Text scoreText;

    public void UpdateScore(int points)
    {
        score += points;
        scoreText.text = "Zumbis abatidos: " + score;
    }
}
