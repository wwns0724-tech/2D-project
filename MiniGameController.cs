using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MiniGameController : MonoBehaviour
{
    public GameObject panelIntro;
    public GameObject panelResult;
    public TextMeshProUGUI scoreText;

    private int score = 0;

    private void Start()
    {
        panelIntro.SetActive(true);
        panelResult.SetActive(false);
    }

    public void StartGame()
    {
        panelIntro.SetActive(false);
        score = 0;
    }
    public void EndGame()
    {
        panelResult.SetActive(true);
        scoreText.text = $"점수: {score}";
    }
    public void ReturnToMap()
    {
        SceneManager.LoadScene("MainScene");
    }
}
