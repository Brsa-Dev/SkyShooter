using TMPro;   // pour les textes TextMeshPro
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Singleton : accessible partout via GameManager.Instance
    public static GameManager Instance { get; private set; }

    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private GameObject gameOverPanel;
    private int score = 0;

    void Awake()
    {
        Instance = this;   // (1)
    }

    void Start()
    {
        UpdateScoreText();
        gameOverPanel.SetActive(false);
    }

    public void AddScore(int points)
    {
        score += points;   // (2)
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        scoreText.text = "Score : " + score;   // (3)
    }

    public void GameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;                // fige le jeu
    }

    public void Restart()
    {
        Time.timeScale = 1f;   // (4) remettre le temps à vitesse normale
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);   // recharger la scène
    }
}