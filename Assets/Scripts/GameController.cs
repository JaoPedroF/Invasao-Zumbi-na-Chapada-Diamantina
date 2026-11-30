using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{

    public GameObject gameOverScreen;
    private PlayerHealth playerHealth;
    public GameObject lowHealthScreen;
    void Start()
    {
        PlayerHealth.OnPlayedDied += GameOverScreen;
        gameOverScreen.SetActive(false);
    }

    void GameOverScreen()
    {
        gameOverScreen.SetActive(true);
        Time.timeScale = 0;
    }

    public void LowHealthScreen()
    {
        if (playerHealth.currentHealth == 1)
        {
            lowHealthScreen.SetActive(true);
        }
        
    }
    public void ResetGame()
    {
        gameOverScreen.SetActive(false);
        lowHealthScreen.SetActive(false);
        SceneManager.LoadScene("Start Scene");
        Time.timeScale = 1;
    }
}
