using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainUI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Application.targetFrameRate = 60;

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LoadLevel()
    {
        SceneManager.LoadScene("LevelScene");
    }

    public void NewGame()
    {
        GameManager.Instance.totalRegionInfo = RegionsInfo.GenerateRegion();
        GameManager.Instance.SaveGame();
        print(GameManager.Instance.totalRegionInfo);
        SceneManager.LoadScene("LevelScene");
    }

    public void Quit()
    {
        Application.Quit();
    }

}
