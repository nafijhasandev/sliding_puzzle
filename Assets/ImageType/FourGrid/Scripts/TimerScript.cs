using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{

    public static GameTimer Instance { get; private set; }

    [Header("UI Component")]
    public TextMeshProUGUI timerText;
      public TextMeshProUGUI Win_timerText;
    private float timeElapsed = 0f;
    private bool isTimerRunning = false;

    private void Awake()
    {
      
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        StartTimer(); 
    }

    void Update()
    {
        if (isTimerRunning)
        {
            timeElapsed += Time.deltaTime;
            DisplayTime(timeElapsed);
        }
    }

    public void StartTimer()
    {
        isTimerRunning = true;
    }

    public void StopTimer()
    {
        isTimerRunning = false;
    }

    public void ResetTimer()
    {
        timeElapsed = 0f;
        DisplayTime(timeElapsed);
    }

    void DisplayTime(float timeToDisplay)
    {
        float minutes = Mathf.FloorToInt(timeToDisplay / 60);
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public float GetElapsedTime()
    {
        return timeElapsed;
    }
    
   
    public void UpdateWinTimerUI()
    {
        if (Win_timerText != null)
        {
            float minutes = Mathf.FloorToInt(timeElapsed / 60);
            float seconds = Mathf.FloorToInt(timeElapsed % 60);
            Win_timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }
  
}