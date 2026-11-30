using UnityEngine;

public class Helicopter : MonoBehaviour
{
    public int abates = 10;
    public ScoreManager scoreManager;
    public GameObject vitoriaPanel;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (scoreManager.score >= abates)
        {
            vitoriaPanel.SetActive(true);
            Time.timeScale = 0f; // pausa o jogo
        }
    }
}
