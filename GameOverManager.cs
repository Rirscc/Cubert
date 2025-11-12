using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    public void RestartGame()
    {
        SceneManager.LoadScene("SampleScene"); // กลับไปที่ฉากหลัก
    }
    public void Howtoplay()
    {
        SceneManager.LoadScene("Howto");
    }
    public void StartGame()
    {
        SceneManager.LoadScene("StratGame");
    }

}
