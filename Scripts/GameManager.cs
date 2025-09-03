using Microsoft.Unity.VisualStudio.Editor;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   private int score;
   public static GameManager instance;
   public TextMeshProUGUI currentScore;
   public TextMeshProUGUI highScore;
   public GameObject gameOver;
   public GameObject playButton;


    private void Awake()
    {
         if (instance == null) {
            instance = this;
         }
         Time.timeScale = 1f;
    }

    private void Start()
    {
        score = 0;
        currentScore.text = score.ToString();
        highScore.text = PlayerPrefs.GetInt("HighScore",0).ToString();    
    }

    public void IncreaseScore() {
        score ++;
        currentScore.text = score.ToString();
        if (score > PlayerPrefs.GetInt("HighScore")) {
            PlayerPrefs.SetInt("HighScore",score);
            highScore.text = score.ToString();
        }
       
    }
    public void GameOver() {
        Time.timeScale = 0f;
        gameOver.SetActive(true);
        playButton.SetActive(true);
        
    }

    public void RestartGame() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
