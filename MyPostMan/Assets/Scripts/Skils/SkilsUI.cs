using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SkilsUI : MonoBehaviour
{
    [SerializeField] private Text txtLevelExp;
    [SerializeField] private Text txtFreePoints;
    [SerializeField] private GameObject[] items;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateSkilsPanel();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void UpdateSkilsPanel()
    {
        txtLevelExp.text = $"Опыт : {GameManager.Instance.currentPlayer.totalScore}        Уровень : {GameManager.Instance.currentPlayer.skils.GetExpLevel(GameManager.Instance.currentPlayer.totalScore)}";
        int freePoints = GameManager.Instance.currentPlayer.totalGold;
        txtFreePoints.text = $"Очки повышения навыков : {freePoints}";
        for (int i = 0; i < items.Length; i++)
        {
            Text txtValue = items[i].transform.GetChild(1).gameObject.GetComponent<Text>();
            Button btnConfirm = items[i].transform.GetChild(2).gameObject.GetComponent<Button>();
            switch(i)
            {
                case 0:
                    txtValue.text = $"{GameManager.Instance.currentPlayer.skils.PrcSpeed}%";
                    break;
                case 1:
                    txtValue.text = $"{GameManager.Instance.currentPlayer.skils.BagSlots} из 6";
                    break;
                case 2:
                    txtValue.text = $"{GameManager.Instance.currentPlayer.skils.MaxColor}";
                    break;
                case 3:
                    txtValue.text = $"{GameManager.Instance.currentPlayer.skils.MaxWallMat}";
                    break;
            }
            btnConfirm.interactable = GameManager.Instance.currentPlayer.skils.CheckMaximumSkils(i) && (freePoints > 0);
        }
    }

    public void LoadLevel()
    {
        SceneManager.LoadScene("LevelScene");
    }

    public void LoadMenu()
    {
        SceneManager.LoadScene("MainScene");
    }

    public void CloseGame()
    {
        UpdateSkilsPanel();
    }
}
