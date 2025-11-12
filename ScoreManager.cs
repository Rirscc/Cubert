using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    public TextMeshProUGUI scoreText;
    private float score = 0;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;

        }

    }

    public void AddScore(float points)
    {
        score += points;
        scoreText.text = "Score: " + score;
    }

}
