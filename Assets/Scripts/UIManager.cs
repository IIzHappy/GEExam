using TMPro;
using UnityEngine;

public class UIManager : Observer
{
    public static UIManager Instance = null;

    [SerializeField] GameObject _winText;
    [SerializeField] GameObject _loseText;
    [SerializeField] TMP_Text _livesText;
    [SerializeField] TMP_Text _scoreText;
    [SerializeField] TMP_Text _highScoreText;

    int _score = 0;
    int _highScore = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(this);
        }
    }

    void Start()
    {
        
    }

    public void UpdateScore()
    {
        _scoreText.text = "Score: " + WaveManager.Instance._score;
        _highScoreText.text = "High Score: " + WaveManager.Instance._highScore;
    }

    public void UpdateLives()
    {
        _livesText.text = "Lives Remaining: " + PlayerController.instance._lives;
    }

    //Score observer
    public override void Notify(Subject subject)
    {
        
    }

    public void GameOver()
    {
        if (PlayerController.instance._lives > 0)
        {
            _winText.SetActive(true);
        }
        else
        {
            _loseText.SetActive(true);
        }
    }
}
