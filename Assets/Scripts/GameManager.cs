using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    static int savedLives = 3, savedScore = 0, savedLevel = 1;
    public int lives = 3, score = 0, level = 1;
    public Text hudText;
    public Text livesText;
    public GameObject gameOverPanel, winPanel;
    void Awake() {
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance=this; Time.timeScale=1;
        lives=savedLives; score=savedScore; level=savedLevel;
    }
    void Start() { RefreshHUD(); if(gameOverPanel) gameOverPanel.SetActive(false); if(winPanel) winPanel.SetActive(false); }
    public void AddScore(int amount) { score += amount; savedScore=score; RefreshHUD(); }
    public void LoseLife() {
        lives = Mathf.Max(0, lives-1); savedLives=lives; RefreshHUD();
        if(lives <= 0) { if(gameOverPanel) gameOverPanel.SetActive(true); Time.timeScale=0; }
    }
    public void RefreshHUD() {
        if(hudText) hudText.text=$"ECO RUNNER   •   FASE {level}/3   •   MOEDAS {score}";
        if(livesText) livesText.text = "x " + lives.ToString();
    }
    public void NextLevel() {
        savedLevel=level+1;
        if(savedLevel > 3) { if(winPanel) winPanel.SetActive(true); Time.timeScale=0; }
        else { SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1); }
    }
    public void Restart() {
        Time.timeScale=1; savedLives=3; savedScore=0; savedLevel=1;
        SceneManager.LoadScene("Fase1_Floresta");
    }
}
