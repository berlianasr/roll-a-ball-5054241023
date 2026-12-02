using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [SerializeField] private Text scoreText;
    [SerializeField] private Text messageText;
    [SerializeField] private Text timerText;
    [SerializeField] private int totalCollectibles;
    [SerializeField] private float timeLimit = 90f;
    private int score;
    private bool ended;
    private float timeRemaining;

    public bool IsEnded => ended;

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Configure(Text scoreLabel, Text messageLabel, Text timerLabel, int collectibleCount, float duration)
    {
        scoreText = scoreLabel;
        messageText = messageLabel;
        timerText = timerLabel;
        totalCollectibles = collectibleCount;
        timeLimit = duration;
        timeRemaining = timeLimit;
        UpdateScore();
        UpdateTimer();
        messageText.text = "Collect every orb before time runs out!";
    }

    private void Awake()
    {
        Instance = this;
        score = 0;
        ended = false;
        timeRemaining = timeLimit;
        UpdateScore();
        UpdateTimer();
        if (messageText != null) messageText.text = "Collect every orb before time runs out!";
    }

    private void Update()
    {
        if (ended) return;
        timeRemaining = Mathf.Max(0f, timeRemaining - Time.deltaTime);
        UpdateTimer();
        if (timeRemaining <= 0f)
        {
            ended = true;
            messageText.text = "TIME UP!  •  Press R to try again";
        }
    }

    public void Collect()
    {
        if (ended) return;
        score++;
        UpdateScore();
        if (score >= totalCollectibles)
        {
            ended = true;
            messageText.text = "YOU WIN!  •  Press R to play again";
        }
    }

    public void ShowCaught()
    {
        if (ended) return;
        ended = true;
        messageText.text = "Caught!  •  Press R to try again";
    }

    private void UpdateScore()
    {
        if (scoreText != null) scoreText.text = "ENERGY  " + score + " / " + totalCollectibles;
    }

    private void UpdateTimer()
    {
        if (timerText == null) return;
        int totalSeconds = Mathf.CeilToInt(timeRemaining);
        timerText.text = "TIME  " + (totalSeconds / 60).ToString("00") + ":" + (totalSeconds % 60).ToString("00");
        timerText.color = timeRemaining <= 15f ? new Color(1f, 0.32f, 0.28f) : Color.white;
    }
}
