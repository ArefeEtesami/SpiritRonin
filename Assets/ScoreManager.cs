using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public int score;
    public Text scoreText;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    //void Start()
    // {
    // UpdateUI();
    //}

    public void AddScore(int amount)
    {
        Debug.Log("AddScore called with: " + amount);

        score += amount;
        scoreText.text = "Score: " + score;
    }

    void UpdateUI()
    {
        scoreText.text = "Score: " + score;
    }

    void Start()
    {
        Debug.Log("ScoreManager STARTED");
    }
}