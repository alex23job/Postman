using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class EndDayUI : MonoBehaviour
{
    [SerializeField] private GameObject endDayPanel;

    [SerializeField] private Text txtDayTitle;
    [SerializeField] private Text txtAtempt;
    [SerializeField] private Text txtExp;
    [SerializeField] private Text txtSucces;
    [SerializeField] private Text txtMsg;
    [SerializeField] private Text txtBox;
    [SerializeField] private Text txtTlg;
    [SerializeField] private Text txtFastMsg;
    [SerializeField] private Text txtFastBox;
    [SerializeField] private Text txtFastTlg;
    [SerializeField] private Text txtPoints;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public void ViewReport(StatMails stat, int countAtemptDelivery, int dopPoints, int totalPoints)
    {
        endDayPanel.SetActive(true);
        txtDayTitle.text = $"Итоги  {GameManager.Instance.currentPlayer.maxLevel}  дня";
        txtAtempt.text = $"Выполнено попыток доставки : {countAtemptDelivery}";
        string info = "----------------------------------------------------";
        if (dopPoints > 0) info = $"Повышен уровень! Очки навыков : +{dopPoints} из {totalPoints}";
        txtExp.text = $"Получено опыта : {GameManager.Instance.currentPlayer.currentScore}   \n{info}";
        txtSucces.text = $"Успешно доставлено отправлений - {stat.CountAllMails}, из них :";
        txtMsg.text = $"Письма : {stat.CountMessages}";
        txtBox.text = $"Посылки : {stat.CountBoxes}";
        txtTlg.text = $"Телеграммы : {stat.CountTlg}";
        txtFastMsg.text = $"Письма срочные : {stat.CountFastMessages}";
        txtFastBox.text = $"Посылки срочные : {stat.CountFastBoxes}";
        txtFastTlg.text = $"Телеграммы срочные : {stat.CountFastTlg}";
        txtPoints.text = $"Набрано штрафных очков : {stat.CountPoints}";
        GameManager.Instance.currentPlayer.numberBonusDay += stat.CountPoints;


        GameManager.Instance.currentPlayer.maxLevel++;

    }

    public void NextDay()
    {
        int expLevel = GameManager.Instance.currentPlayer.skils.GetExpLevel(GameManager.Instance.currentPlayer.totalScore);
        int strafPoints = GameManager.Instance.currentPlayer.numberBonusDay;
        endDayPanel.SetActive(false);
        if (expLevel >= 20 || strafPoints >= 10) SceneManager.LoadScene("MainScene");
    }

    public void LernSkils()
    {
        SceneManager.LoadScene("SkilsScene");
    }
}
