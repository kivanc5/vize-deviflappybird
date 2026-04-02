using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    private const string HIGH_SCORE_KEY = "HighScore";

    public int CurrentScore { get; private set; }
    public int HighScore    { get; private set; }

    public event System.Action<int> OnScoreChanged;
    public event System.Action<int> OnHighScoreChanged;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        HighScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);
    }

    void Start()
    {
        GameManager.Instance.OnGameStart += ResetScore;
        GameManager.Instance.OnGameOver  += SaveHighScore;
    }

    void OnDisable()
    {
        GameManager.Instance.OnGameStart -= ResetScore;
        GameManager.Instance.OnGameOver  -= SaveHighScore;
    }

    void ResetScore()
    {
        CurrentScore = 0;
        OnScoreChanged?.Invoke(CurrentScore);
    }

    public void AddScore(int amount = 1)
    {
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;
        CurrentScore += amount;
        OnScoreChanged?.Invoke(CurrentScore);
    }

    void SaveHighScore()
    {
        if (CurrentScore > HighScore)
        {
            HighScore = CurrentScore;
            PlayerPrefs.SetInt(HIGH_SCORE_KEY, HighScore);
            PlayerPrefs.Save();
            OnHighScoreChanged?.Invoke(HighScore);
        }
    }
}