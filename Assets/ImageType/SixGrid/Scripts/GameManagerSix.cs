using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class GameManagerSix : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject startScreen;
    public GameObject effect;
    public GameObject[] winPanels;

    [Header("UI Buttons to Hide on Win")]
    public GameObject backToStartBtn;
    public GameObject reshuffleBtn;

    [Header("Setup")]
    public Texture2D[] puzzleImages;
    public GameObject tilePrefab;
    public Transform boardTransform;

    private Texture2D currentSourceImage;
    private int currentImageIndex;
    private List<GameObject> tileObjects = new List<GameObject>();
    private List<Image> tileImages = new List<Image>();
    private List<TMP_Text> tileTexts = new List<TMP_Text>();
    private List<int> currentOrder = new List<int>();
    private int emptyIndex;
    private bool isGameStarted = false;
    private int lastSwappedIndex = -1;

     public TextMeshProUGUI Level_Txt;
    public int L=1;
   
    public TextMeshProUGUI WinMoves;      
    public TextMeshProUGUI Win_timerText; 
   private List<int> blockImageIndices = new List<int>(); 
    private int lastBlockNumber = -1;      


public TextMeshProUGUI Moves;
    
    void Start()
    {
        if (GameMoveCounter.Instance != null) GameMoveCounter.Instance.ResetMove();
        if (GameTimer.Instance != null) GameTimer.Instance.ResetTimer();

       
        L = PlayerPrefs.GetInt("SavedLevel6X6", 1); 

        UpdateUI(); 
        SetRandomImage(); 
        CreatePuzzle();
        
        if (startScreen != null) startScreen.SetActive(false); 
        HideAllWinPanels();
        ShowGameButtons(true);
        
        StartCoroutine(ShuffleRoutine()); 
    }

   void SetRandomImage() 
    { 
        if (puzzleImages == null || puzzleImages.Length == 0) return;

      
        if (L <= 10)
        {
            currentImageIndex = (L - 1) % puzzleImages.Length;
            currentSourceImage = puzzleImages[currentImageIndex];
        }
    
        else 
        {
  int currentBlock = (L- 1) / 5;

         
            if (currentBlock != lastBlockNumber || blockImageIndices.Count == 0)
            {
                lastBlockNumber = currentBlock;
                GenerateShuffledBlockIndices();
            }
  
            currentImageIndex = blockImageIndices[0];
            blockImageIndices.RemoveAt(0);

            currentSourceImage = puzzleImages[currentImageIndex];
        }
    }

 
    void GenerateShuffledBlockIndices()
    {
        blockImageIndices.Clear();
        List<int> allPossibleIndices = new List<int>();

       
        for (int i = 0; i < puzzleImages.Length; i++)
        {
            allPossibleIndices.Add(i);
        }

        int itemsToPick = Mathf.Min(5, puzzleImages.Length);

        for (int i = 0; i < itemsToPick; i++)
        {
            int randomIndex = Random.Range(0, allPossibleIndices.Count);
            blockImageIndices.Add(allPossibleIndices[randomIndex]);
            allPossibleIndices.RemoveAt(randomIndex); 
        }

        
        while (blockImageIndices.Count < 5)
        {
            blockImageIndices.Add(Random.Range(0, puzzleImages.Length));
        }
    }
 public void IncrementLevel()
    {
        L++;
        
       
        PlayerPrefs.SetInt("SavedLevel6X6", L);
        PlayerPrefs.Save(); 

        UpdateUI();
    }

     private void UpdateUI()
    {
        if (Level_Txt != null)
        {
            Level_Txt.text = ""+ L;
        }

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
        if (currentSourceImage == null) return;

        foreach (Transform child in boardTransform) { Destroy(child.gameObject); }
        tileImages.Clear(); tileTexts.Clear(); currentOrder.Clear(); tileObjects.Clear();

        int sw = currentSourceImage.width / 6;
        int sh = currentSourceImage.height / 6;

        for (int i = 0; i < 36; i++)
        {
            GameObject newTile = Instantiate(tilePrefab, boardTransform);
            tileObjects.Add(newTile);

            SixTile tileScript = newTile.GetComponent<SixTile>();
            if (tileScript == null) tileScript = newTile.AddComponent<SixTile>();
            tileScript.Init(this);

            TMP_Text txt = newTile.GetComponentInChildren<TMP_Text>(true);

            int row = i / 6;
            int col = i % 6;

            Rect rect = new Rect(col * sw, (5 - row) * sh, sw, sh);
            Sprite tileSprite = Sprite.Create(currentSourceImage, rect, new Vector2(0.5f, 0.5f));

            if (i < 35)
            {
                tileScript.image.sprite = tileSprite;
                if (txt != null)
                {
                    txt.text = (i + 1).ToString(); txt.gameObject.SetActive(true);
                }
            }
            else
            {
                tileScript.image.color = new Color(0, 0, 0, 0);
                if (txt != null)
                {
                    txt.text = ""; txt.gameObject.SetActive(false);
                }
                emptyIndex = i;
            }
            tileImages.Add(tileScript.image); tileTexts.Add(txt); currentOrder.Add(i);
        }
    }

    public void HandleMove(SixTile tile, bool isSwipe = false, Vector2 start = default, Vector2 end = default) {
        if (!isGameStarted) 
            return;

        int idx = tileObjects.IndexOf(tile.gameObject);
        if (idx == -1)
            return;

        if (idx == emptyIndex)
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

      
        int dirX = (clickedIndex % gridSize == emptyIndex % gridSize) ? 0 : (clickedIndex % gridSize < emptyIndex % gridSize ? 1 : -1);
        int dirY = (clickedIndex / gridSize == emptyIndex / gridSize) ? 0 : (clickedIndex / gridSize < emptyIndex / gridSize ? 1 : -1);
        
      
        List<int> tilesToMove = new List<int>();
        int curr = emptyIndex;
        
        while (curr != clickedIndex) {
            int next = (curr / gridSize - dirY) * gridSize + (curr % gridSize - dirX);
            tilesToMove.Add(next);
            curr = next;
        }

        
        for (int i = 0; i < tilesToMove.Count; i++) {
            SwapTiles(tilesToMove[i], emptyIndex);
        }
    }

    //tile shaking
    void TriggerInvalidMoveShake(int clickedIndex)
    {
        if (clickedIndex >= 0 && clickedIndex < tileObjects.Count)
        {
            Transform tileTransform = tileObjects[clickedIndex].transform;
            
            tileTransform.DOComplete(); //reset
            
        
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
        // if (GameTimer.Instance != null) GameTimer.Instance.StopTimer();
        isGameStarted = false;
        int moves = 0;
        while (moves < 150)
        {
            int r = Random.Range(0, 36);
            if ((Mathf.Abs(r / 6 - emptyIndex / 6) + Mathf.Abs(r % 6 - emptyIndex % 6)) == 1 && r != lastSwappedIndex)
            {
                int oldEmpty = emptyIndex;
                SwapTiles(r, emptyIndex);
                lastSwappedIndex = oldEmpty;
                moves++;
                yield return new WaitForSeconds(0f);
                GameTimer.Instance.StopTimer();
            }
            if (GameMoveCounter.Instance != null) GameMoveCounter.Instance.ResetMove();
        }
        GameTimer.Instance.StopTimer();
        isGameStarted = true;
       
       if (GameTimer.Instance != null) {
            GameTimer.Instance.ResetTimer();
           GameTimer.Instance.StopTimer();
        }

        
        if (GameMoveCounter.Instance != null) GameMoveCounter.Instance.ResetMove();
    
    }


    void CheckWin()
    {
         for (int i = 0; i < 36; i++)
        {
            if (currentOrder[i] != i) return;
        }
        isGameStarted = false;

        if (GameTimer.Instance != null) GameTimer.Instance.StopTimer();
        if (AudioManager.instance != null) AudioManager.instance.PlayMoveSound(); //  PlayWinSound();

        tileImages[emptyIndex].color = Color.white;
        if (tileTexts[emptyIndex] != null) tileTexts[emptyIndex].gameObject.SetActive(false);

    
        if (GameMoveCounter.Instance != null && WinMoves != null)
        {
            WinMoves.text = GameMoveCounter.Instance.GetMoveCount().ToString();
        }

        if (GameTimer.Instance != null && Win_timerText != null)
        {
            float totalTime = GameTimer.Instance.GetElapsedTime();
            float minutes = Mathf.FloorToInt(totalTime / 60);
            float seconds = Mathf.FloorToInt(totalTime % 60);
            Win_timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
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

        if (winPanels.Length > currentImageIndex && winPanels[currentImageIndex] != null)
        {
            winPanels[currentImageIndex].SetActive(true);
            if (effect != null)
            {
                effect.SetActive(true); 
            }
        }
    }

    // public void BackToStart()
    // {
    //     HideAllWinPanels();
    //     ShowGameButtons(false);
    //     if (startScreen != null) startScreen.SetActive(true);
    //     isGameStarted = false;
    //     StopAllCoroutines();
    //     SetRandomImage();
    //     CreatePuzzle();
    // }
public void BackToStart() 
    {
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

        
        
        
        L= PlayerPrefs.GetInt("SavedLevel6X6", L); 
        
        
        if (L <= 10 || blockImageIndices.Count == 0)
        {
            lastBlockNumber = -1; 
            SetRandomImage();
        }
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
        
        
        if (Level_Txt != null)
        {
            IncrementLevel();
        }
         SetRandomImage(); 
        CreatePuzzle();      
        StartCoroutine(ShuffleRoutine()); 
    }
}

