using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Ekranlar")]
    public GameObject menuEkrani;
    public GameObject oyunEkrani;
    public GameObject gameOverEkrani;

    [Header("Oyun İçi Yazılar")]
    public TextMeshProUGUI skorYazisi;
    public TextMeshProUGUI highScoreYazisi;
    public TextMeshProUGUI sonSkorYazisi;

    void Start()
    {
        GameManager.Instance.OnGameStart   += OyunBasladi;
        GameManager.Instance.OnGameOver    += OyunBitti;
        ScoreManager.Instance.OnScoreChanged     += SkoruGuncelle;
        ScoreManager.Instance.OnHighScoreChanged += HighScoreGuncelle;
        
        menuEkrani.SetActive(true);
        oyunEkrani.SetActive(false);
        gameOverEkrani.SetActive(false);

        highScoreYazisi.text = "En Yüksek: " + ScoreManager.Instance.HighScore;
    }

    void OnDisable()
    {
        GameManager.Instance.OnGameStart   -= OyunBasladi;
        GameManager.Instance.OnGameOver    -= OyunBitti;
        ScoreManager.Instance.OnScoreChanged     -= SkoruGuncelle;
        ScoreManager.Instance.OnHighScoreChanged -= HighScoreGuncelle;
    }

    public void BaslaButonuTiklandi()
    {
        GameManager.Instance.StartGame();
    }

    public void TekrarOynaButonuTiklandi()
    {
        GameManager.Instance.RestartGame();
    }

    void OyunBasladi()
    {
        menuEkrani.SetActive(false);
        oyunEkrani.SetActive(true);
        gameOverEkrani.SetActive(false);
        skorYazisi.text = "0";
    }

    void OyunBitti()
    {
        oyunEkrani.SetActive(false);
        gameOverEkrani.SetActive(true);
        sonSkorYazisi.text   = "Skor: " + ScoreManager.Instance.CurrentScore;
        highScoreYazisi.text = "En Yüksek: " + ScoreManager.Instance.HighScore;
    }

    void SkoruGuncelle(int yeniSkor)
    {
        skorYazisi.text = yeniSkor.ToString();
    }

    void HighScoreGuncelle(int yeniHighScore)
    {
        highScoreYazisi.text = "En Yüksek: " + yeniHighScore;
    }
}