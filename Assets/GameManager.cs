using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public GameObject overlayPanel;
    public GameObject gameOverText;
    public GameObject startButton;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        Time.timeScale = 0f;

        overlayPanel.SetActive(true);
        gameOverText.SetActive(false);
        startButton.SetActive(true);
    }

    public void StartGame()
    {
        Time.timeScale = 1f;

        overlayPanel.SetActive(false);
        gameOverText.SetActive(false);
        startButton.SetActive(false);
    }

    public void GameOver()
    {
        Time.timeScale = 0f;

        overlayPanel.SetActive(true);
        gameOverText.SetActive(true);
        startButton.SetActive(true);
    }


}