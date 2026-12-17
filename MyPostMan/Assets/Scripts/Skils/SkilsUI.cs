using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SkilsUI : MonoBehaviour
{
    [SerializeField] private Text txtLevelExp;
    [SerializeField] private Text txtFreePoints;
    [SerializeField] private GameObject[] items;

    [SerializeField] private Text txtColor;
    [SerializeField] private Text txtWallMat;
    [SerializeField] private GameObject infoPanel;
    [SerializeField] private Text txtInfo;

    [SerializeField] private PlaySounds _fone;
    [SerializeField] private PlaySounds _effects;

    private int atemptColor = 2;
    private int atemptWallMat = 2;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateSkilsPanel();
        Invoke("SetPlaySounds", 0.05f);
    }

    private void SetPlaySounds()
    {
        if (_fone != null)
        {
            _fone.SetVolume(GameManager.Instance.currentPlayer.volumeFone);
            if (GameManager.Instance.currentPlayer.isSoundFone == false) _fone.PauseSounds();
            else _fone.PlayClip(0);
        }
        if (_effects != null)
        {
            _effects.SetVolume(GameManager.Instance.currentPlayer.volumeEffects);
            if (GameManager.Instance.currentPlayer.isSoundEffects == false) _effects.PauseSounds();
            //else _fone.PlayClip(0);
        }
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
                    txtValue.text = $"{GameManager.Instance.currentPlayer.skils.MaxColor & 0xf}";
                    break;
                case 3:
                    txtValue.text = $"{GameManager.Instance.currentPlayer.skils.MaxWallMat & 0xf}";
                    break;
            }
            if (i < 2) btnConfirm.interactable = GameManager.Instance.currentPlayer.skils.CheckMaximumSkils(i) && (freePoints > 0);
            else
            {
                bool isAtempt = true;
                if (i == 2 && atemptColor <= 0) isAtempt = false;
                if (i == 3 && atemptWallMat <= 0) isAtempt = false;
                btnConfirm.interactable = GameManager.Instance.currentPlayer.skils.CheckMaximumSkils(i) && (isAtempt);
            }
        }
    }

    public void SkilsAdd(int numSkils)
    {
        if (numSkils == 1)
        {
            GameManager.Instance.currentPlayer.skils.AddSpeedMult();
            GameManager.Instance.currentPlayer.totalGold--;
            UpdateSkilsPanel();
        }
        if (numSkils == 2)
        {
            GameManager.Instance.currentPlayer.skils.AddBagSlots();
            GameManager.Instance.currentPlayer.totalGold--;
            UpdateSkilsPanel();
        }
    }

    public void SkilsLern(int numSkils)
    {
        if (numSkils == 3)
        {
            atemptColor--; 
            if (atemptColor < 0) atemptColor = 0;
        }
        if (numSkils == 4)
        {
            atemptWallMat--;
            if (atemptWallMat < 0) atemptWallMat = 0;
        }
        UpdateSkilsPanel();
    }

    public void LoadLevel()
    {
        GameManager.Instance.SaveGame();
        SceneManager.LoadScene("LevelScene");
    }

    public void LoadMenu()
    {
        GameManager.Instance.SaveGame();
        SceneManager.LoadScene("MainScene");
    }

    public void CloseGame()
    {
        UpdateSkilsPanel();
        PlayFone(0);
    }

    public void ViewColor(int count, int second)
    {
        if (second < 0) second = 0;
        txtColor.text = $"{(second / 60):D02}:{(second % 60):D02} {count}";
    }

    public void ViewWallMat(int second, int count, int countMax, bool viewCount = true)
    {
        if (second < 0) second = 0;
        string strCount = viewCount ? $"{count}({countMax})" : "";
        txtWallMat.text = $"{(second / 60):D02}:{(second % 60):D02} {strCount}";
    }

    public void ViewInfo(string txt, Color colText, Color colFone, float timeHide)
    {
        infoPanel.SetActive(true);
        txtInfo.text = txt;
        Image imgFone = infoPanel.GetComponent<Image>();
        txtInfo.color = colText;
        imgFone.color = colFone;
        Invoke("HideInfoPanel", timeHide);
    }

    public void HideInfoPanel()
    {
        infoPanel.SetActive(false);
        PlayFone(0);
    }

    public void PlayFone(int numClip)
    {
        if (GameManager.Instance.currentPlayer.isSoundFone == false) _fone.PauseSounds();
        else _fone.PlayClip(numClip);
    }
    public void PlayEffects(int numClip)
    {
        if (GameManager.Instance.currentPlayer.isSoundFone == false) _effects.PauseSounds();
        else _effects.PlayClip(numClip);
    }

}
