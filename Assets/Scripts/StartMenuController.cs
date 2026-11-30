using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartMenuController : MonoBehaviour
{
    public GameObject controls;
    public GameObject rules;
    public GameObject telaCinza;
    public GameObject personagemTela;
    public GameObject config;
    public void OnStartClick()
    {
        personagemTela.SetActive(true);
        telaCinza.SetActive(true);
        // SceneManager.LoadScene("MainScene");
    }

    public void OnExitStartClick()
    {
        personagemTela.SetActive(false);
        telaCinza.SetActive(false);
        // SceneManager.LoadScene("MainScene");
    }

    public void OnExitClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif 
        Application.Quit();
    }

    public void OnControlsClick()
    {
        controls.SetActive(true);
        telaCinza.SetActive(true);
    }

    public void OnRulesClick()
    {
        rules.SetActive(true);
        telaCinza.SetActive(true);
    }

    public void OnConfigClick()
    {
        config.SetActive(true);
        telaCinza.SetActive(true);
    }

    public void OnExitRulesClick()
    {
        rules.SetActive(false);
        telaCinza.SetActive(false);
    }
    public void OnExitControlsClick()
    {
        controls.SetActive(false);
        telaCinza.SetActive(false);
    }

    public void OnExitConfigClick()
    {
        config.SetActive(false);
        telaCinza.SetActive(false);
    }
}
