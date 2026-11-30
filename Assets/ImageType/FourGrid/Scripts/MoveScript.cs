using UnityEngine;
using TMPro;

public class GameMoveCounter : MonoBehaviour
{
    public static GameMoveCounter Instance { get; private set; }

    [Header("UI Component")]
    public TextMeshProUGUI moveText;
     public TextMeshProUGUI Win_moveText;
    private int moveCount = 0;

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

    public void IncrementMove()
    {
        moveCount++;
        UpdateUI();
    }

    public void ResetMove()
    {
        moveCount = 0;
        UpdateUI();
    }

   private void UpdateUI()
    {
        if (moveText != null)
        {
            moveText.text = ""+ moveCount;
        }

        
        if (Win_moveText != null)
        {
            Win_moveText.text = moveCount.ToString();
        }
    }

    public int GetMoveCount()
    {
        return moveCount;
    }
}