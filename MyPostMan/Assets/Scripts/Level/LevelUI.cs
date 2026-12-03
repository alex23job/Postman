using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelUI : MonoBehaviour
{
    [SerializeField] private Text txtTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ViewTime(int minute)
    {
        txtTime.text = $"{(minute / 60):D02}:{(minute % 60):D02}";
    }

    public void LoadMenu()
    {
        SceneManager.LoadScene("MainScene");
    }
}
