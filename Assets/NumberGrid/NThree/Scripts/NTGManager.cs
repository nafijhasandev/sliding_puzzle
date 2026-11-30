using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class NTManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject startScreen;
    public GameObject effect;
    public GameObject[] winPanels;

    [Header("UI Buttons to Hide on Win")]
    public GameObject backToStartBtn;
    public GameObject reshuffleBtn;
    public GameObject Move;

    [Header("Setup")]
    public GameObject tilePrefab;
    public Transform boardTransform;

    private List<GameObject> tileObjects = new List<GameObject>();
    private List<Image> tileImages = new List<Image>();
    private List<TMP_Text> tileTexts = new List<TMP_Text>();
    private List<int> currentOrder = new List<int>();
    private int emptyIndex;
    private bool isGameStarted = false;
    private int lastSwappedIndex = -1;

    public TextMeshProUGUI Moves;
    
     public TextMeshProUGUI WinMoves;
    void Start()
    {
        CreatePuzzle();
        
        if (startScreen != null) startScreen.SetActive(false); 
        HideAllWinPanels();
        ShowGameButtons(true);
        
        StartCoroutine(ShuffleRoutine()); 
    }

    public void StartGame()
    {
        if (startScreen != null) startScreen.SetActive(false);
        HideAllWinPanels();
        ShowGameButtons(true);
        StartCoroutine(ShuffleRoutine());
    }

    void CreatePuzzle()
    {
        foreach (Transform child in boardTransform) { Destroy(child.gameObject); }
        tileImages.Clear(); tileTexts.Clear(); currentOrder.Clear(); tileObjects.Clear();

        for (int i = 0; i < 9; i++)
        {
            GameObject newTile = Instantiate(tilePrefab, boardTransform);
            tileObjects.Add(newTile);

            NTBlock tileScript = newTile.GetComponent<NTBlock>();
            if (tileScript == null) tileScript = newTile.AddComponent<NTBlock>();
            tileScript.Init(this);

            TMP_Text txt = newTile.GetComponentInChildren<TMP_Text>(true);

            if (i < 8)
            {
               
                if (txt != null)
                {
                    txt.text = (i + 1).ToString(); 
                    txt.gameObject.SetActive(true);
                }
            }
            else
            {
                tileScript.image.color = new Color(0, 0, 0, 0);
                if (txt != null)
                {
                    txt.text = ""; 
                    txt.gameObject.SetActive(false);
                }
                emptyIndex = i;
            }
            tileImages.Add(tileScript.image); 
            tileTexts.Add(txt); 
            currentOrder.Add(i);
        }
    }

    public void HandleMove(NTBlock tile, bool isSwipe = false, Vector2 start = default, Vector2 end = default) {
        if (!isGameStarted) 
            return;

        int idx = tileObjects.IndexOf(tile.gameObject);
        if (idx == -1 || idx == emptyIndex)
            return;

        int gridSize = Mathf.RoundToInt(Mathf.Sqrt(tileObjects.Count));
        bool canMove = false;

        if (!isSwipe) {
            if (idx / gridSize == emptyIndex / gridSize || idx % gridSize == emptyIndex % gridSize) canMove = true;
        } else {
            Vector2 diff = end - start;
            if (diff.magnitude > 40f) {
                float x = Mathf.Abs(diff.x);
                float y = Mathf.Abs(diff.y);
                int r = idx / gridSize, c = idx % gridSize;
                int er = emptyIndex / gridSize, ec = emptyIndex % gridSize;

                if (x > y) { 
                    if (diff.x > 0 && r == er && ec > c) canMove = true;
                    else if (diff.x < 0 && r == er && ec < c) canMove = true;
                } else { 
                    if (diff.y > 0 && c == ec && er < r) canMove = true;
                    else if (diff.y < 0 && c == ec && er > r) canMove = true;
                }
            }
            if (GameMoveCounter.Instance != null) GameMoveCounter.Instance.IncrementMove();
        }

        if (canMove) {
            MoveMultipleTiles(idx);

            if (GameMoveCounter.Instance != null) GameMoveCounter.Instance.IncrementMove();
            if (AudioManager.instance != null) AudioManager.instance.PlayMoveSound();
            CheckWin();
        }
        else {
            TriggerInvalidMoveShake(idx);
        }
    }

   void MoveMultipleTiles(int clickedIndex) {
        int gridSize = Mathf.RoundToInt(Mathf.Sqrt(tileObjects.Count));

       
        int clickRow = clickedIndex / gridSize;
        int clickCol = clickedIndex % gridSize;
        int emptyRow = emptyIndex / gridSize;
        int emptyCol = emptyIndex % gridSize;

        List<int> tilesToMove = new List<int>();

  
        if (clickRow == emptyRow)
        {
            int step = (clickCol < emptyCol) ? 1 : -1;
            for (int c = emptyCol - step; c != clickCol - step; c -= step)
            {
                tilesToMove.Add(clickRow * gridSize + c);
            }
        }
        
        else if (clickCol == emptyCol)
        {
            int step = (clickRow < emptyRow) ? 1 : -1;
            for (int r = emptyRow - step; r != clickRow - step; r -= step)
            {
                tilesToMove.Add(r * gridSize + clickCol);
            }
        }

      
        for (int i = 0; i < tilesToMove.Count; i++) {
            SwapTiles(tilesToMove[i], emptyIndex);
        }
    }

    void TriggerInvalidMoveShake(int clickedIndex)
    {
        if (clickedIndex >= 0 && clickedIndex < tileObjects.Count)
        {
            Transform tileTransform = tileObjects[clickedIndex].transform;
            tileTransform.DOComplete(); 
               tileTransform.DOShakeScale(0.3f,0.2f) 
             // tileTransform.DOShakePosition(0.25f, new Vector3(10f, 0f, 0f), 20, 90, false, true)
                         .SetEase(Ease.Linear);
        }
    }

    void SwapTiles(int a, int b) 
    {
        int sibA = tileObjects[a].transform.GetSiblingIndex();
        tileObjects[a].transform.SetSiblingIndex(tileObjects[b].transform.GetSiblingIndex());
        tileObjects[b].transform.SetSiblingIndex(sibA);

        if (isGameStarted) {
            int visibleTileIndex = (tileImages[a].color.a == 0) ? b : a;
            tileObjects[visibleTileIndex].transform.DOComplete(); 
            tileObjects[visibleTileIndex].transform
                .DOPunchScale(new Vector3(0.05f, 0.05f, 0), 0.5f, 2, 0.5f)
                .SetEase(Ease.OutQuad);
        }

        GameObject tObj = tileObjects[a]; tileObjects[a] = tileObjects[b]; tileObjects[b] = tObj;
        Image tImg = tileImages[a]; tileImages[a] = tileImages[b]; tileImages[b] = tImg;
        TMP_Text tTxt = tileTexts[a]; tileTexts[a] = tileTexts[b]; tileTexts[b] = tTxt;
        int tVal = currentOrder[a]; currentOrder[a] = currentOrder[b]; currentOrder[b] = tVal;

        emptyIndex = (tileImages[a].color.a == 0) ? a : b;
    }

    IEnumerator ShuffleRoutine()
    {
    //  if (GameTimer.Instance != null)
    //      GameTimer.Instance.StopTimer();
        isGameStarted = false;
        int moves = 0;
        while (moves < 150)
        {
            int r = Random.Range(0, 9);
            if ((Mathf.Abs(r / 3 - emptyIndex / 3) + Mathf.Abs(r % 3 - emptyIndex % 3)) == 1 && r != lastSwappedIndex)
            {
                int oldEmpty = emptyIndex;
                SwapTiles(r, emptyIndex);
                lastSwappedIndex = oldEmpty;
                moves++;
                yield return new WaitForSeconds(0f);
            }
            if (GameMoveCounter.Instance != null) GameMoveCounter.Instance.ResetMove();
             GameTimer.Instance.StopTimer();
        }
        GameTimer.Instance.StopTimer();
        isGameStarted = true;

        if (GameTimer.Instance != null)
        {
            GameTimer.Instance.ResetTimer();
            GameTimer.Instance.StopTimer();
        }

        if (GameMoveCounter.Instance != null) GameMoveCounter.Instance.ResetMove();
    }

    void CheckWin()
    {
        for (int i = 0; i < 9; i++)
        {
            if (currentOrder[i] != i) return;
        }
        isGameStarted = false;

        if (GameTimer.Instance != null) GameTimer.Instance.StopTimer();
        if (AudioManager.instance != null) AudioManager.instance.PlayWinSound();

        tileImages[emptyIndex].color = new Color(1, 1, 1, 1); 
        if (tileTexts[emptyIndex] != null) tileTexts[emptyIndex].gameObject.SetActive(true);


        if (GameMoveCounter.Instance != null && WinMoves != null)
        {
            
            WinMoves.text = GameMoveCounter.Instance.GetMoveCount().ToString();
        }


       
        if (GameTimer.Instance != null && GameTimer.Instance.Win_timerText != null)
        {
   
            float totalTime = GameTimer.Instance.GetElapsedTime();
            float minutes = Mathf.FloorToInt(totalTime / 60);
            float seconds = Mathf.FloorToInt(totalTime % 60);
            
            GameTimer.Instance.Win_timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
        ShowGameButtons(false);
        StartCoroutine(ShowWinPanelWithDelay(0.005f));
    }

    void ShowGameButtons(bool state)
    {
        if (backToStartBtn != null) backToStartBtn.SetActive(state);
        if (reshuffleBtn != null) reshuffleBtn.SetActive(state);
    }

    IEnumerator ShowWinPanelWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (winPanels.Length > 0 && winPanels[0] != null)
        {
            winPanels[0].SetActive(true);
            if (effect != null)
            {
                effect.SetActive(true); 
            }
           Move.SetActive(true);
           
        }
    }

    public void BackToStart() {
        HideAllWinPanels();
        ShowGameButtons(false); 
        if (startScreen != null) startScreen.SetActive(true);
        isGameStarted = false;
        StopAllCoroutines();

        if (GameTimer.Instance != null) {
            GameTimer.Instance.StopTimer();
            GameTimer.Instance.ResetTimer();
        }

        if (GameMoveCounter.Instance != null) GameMoveCounter.Instance.ResetMove();

        CreatePuzzle();
        if (GameMoveCounter.Instance != null) GameMoveCounter.Instance.ResetMove();
    }

    public void ReshuffleBoard()
    {
        if (GameTimer.Instance != null) GameTimer.Instance.StopTimer();

        HideAllWinPanels();
        ShowGameButtons(true);
        StartCoroutine(ShuffleRoutine());
    }

    void HideAllWinPanels()
    {
        foreach (GameObject p in winPanels)
        {
            if (p != null) p.SetActive(false);
        }
        if (effect != null)
        {
            effect.SetActive(false);
        }
    }

    public void RestartGameFromWin()
    {
        HideAllWinPanels(); 
        ShowGameButtons(true); 
        StopAllCoroutines();
        CreatePuzzle(); 
        StartCoroutine(ShuffleRoutine()); 
    }
}