using UnityEngine;
using UnityEngine.SceneManagement;

public class LobbyManagers : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject startScreen;      
    public GameObject gridSelectionPanel_Img; 
    public GameObject gridSelectionPanel_Number;

 
    public static bool shouldShowSelectionDirectly = false;
    public static bool shouldShowSelection_Directly = false;

    void Start()
    {
        if (shouldShowSelectionDirectly)
        {
            if (startScreen != null) startScreen.SetActive(false);
            if (gridSelectionPanel_Img != null) gridSelectionPanel_Img.SetActive(true);
            if (gridSelectionPanel_Number != null) gridSelectionPanel_Number.SetActive(false);
            shouldShowSelectionDirectly = false; 
        }
        else if (shouldShowSelection_Directly) 
        {
            if (startScreen != null) startScreen.SetActive(false);
            if (gridSelectionPanel_Img != null) gridSelectionPanel_Img.SetActive(false);
            if (gridSelectionPanel_Number != null) gridSelectionPanel_Number.SetActive(true);
            shouldShowSelection_Directly = false;
        }
        else
        {
            if (startScreen != null) startScreen.SetActive(true);
            if (gridSelectionPanel_Img != null) gridSelectionPanel_Img.SetActive(false);
            if (gridSelectionPanel_Number != null) gridSelectionPanel_Number.SetActive(false); 
        }
    }

    public void GoBackTo_NumLobby()
    {
        shouldShowSelection_Directly = true; 
        shouldShowSelectionDirectly = false;
        SceneManager.LoadScene("Loby"); 
    }

   
    public void PressPlayButton1()
    {
        if (startScreen != null) startScreen.SetActive(false);
        if (gridSelectionPanel_Img != null) gridSelectionPanel_Img.SetActive(true);
         if(gridSelectionPanel_Number!=null) gridSelectionPanel_Number.SetActive(false);
    }

    public void PressPlayButton2()
    {
        if(startScreen!=null){startScreen.SetActive(false);}
        if(gridSelectionPanel_Img!=null) gridSelectionPanel_Img.SetActive(false);
        if(gridSelectionPanel_Number!=null) gridSelectionPanel_Number.SetActive(true);
    }

    public void Load3x3()
    {
        SceneManager.LoadScene("ThreeGrid");
    }

    public void Load4x4()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void Load5x5()
    {
        SceneManager.LoadScene("FiveGrid");
    }   

    public void Load6x6()
    {
        SceneManager.LoadScene("SixGrid");
    }
    public void Load7x7()
    {
        SceneManager.LoadScene("SevenGrid");
    }
     public void Load8x8()
    {
        SceneManager.LoadScene("EightGrid");
    }

    public void NumLoad3X3()
    {
        SceneManager.LoadScene("NumThree");
    }

    public void NumLoad4X4()
    {
        SceneManager.LoadScene("NumFour");
    }

    public void NumLoad5X5()
    {
        SceneManager.LoadScene("NumFive");
    }

    
    public void Load(string gtidName)
    {
       SceneManager.LoadScene(gtidName);
    }

   
    public void GoBackToLobby()
    {
      
        shouldShowSelectionDirectly = true; 
        SceneManager.LoadScene("Loby"); 
    }

    

    public void Go_To_HomeScene()
    {
        shouldShowSelection_Directly = true; 
        if(startScreen!=null) startScreen.SetActive(true);
    }
}