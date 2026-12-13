using TMPro;   // pour les textes TextMeshPro
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Singleton : accessible partout via GameManager.Instance
    public static GameManager Instance { get; private set; }
    [SerializeField] private TMP_Text highScoreText;
    private const string HighScoreKey = "HighScore";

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
        // 1. Lire le record actuel (0 s'il n'existe pas encore)
        int best = PlayerPrefs.GetInt(HighScoreKey, 0);

        // 2. Nouveau record ?
        if (score > best)
        {
            best = score;
            PlayerPrefs.SetInt(HighScoreKey, best);
            PlayerPrefs.Save();
        }

        // 3. Afficher
        highScoreText.text = "Meilleur score : " + best;

        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;   // (4) remettre le temps à vitesse normale
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);   // recharger la scène
    }
}