using Unity.VisualScripting;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private LevelUI levelUI;
    [SerializeField] private PlayerMovement player;
    [SerializeField] private VillageControl villageControl;
    [SerializeField] private PostStage postStage;
    [SerializeField] private EndDayUI endDayUI;

    private Village currentVillageInfo = null;

    private RegionsInfo regionsInfo = null;
    private MailRepository totalMails = null;

    private int currentVillage = 0;
    private float deliveryTime = 0;
    private float timer = 0;
    private bool isDelivery = false;

    public int CurrentVillage { get { return currentVillage; } }
    public int DeliveryTime { get { return Mathf.RoundToInt(deliveryTime); } }

    public MailRepository TotalMails { get { return totalMails; } } 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        regionsInfo = new RegionsInfo(GameManager.Instance.totalRegionInfo);
        totalMails = (GameManager.Instance.mailRepositoryInfo == "") ? new MailRepository() : new MailRepository(GameManager.Instance.mailRepositoryInfo);
        if (totalMails.CountMails == 0)
        {
            totalMails.GenerateNewMails(7, GameManager.Instance.currentPlayer.skils.MaxModeAdress, GameManager.Instance.currentPlayer.skils.MaxTypeMails, regionsInfo);
            GameManager.Instance.mailRepositoryInfo = totalMails.ToCsvString();
            GameManager.Instance.SaveGame();
        }
        totalMails.UpdateAdresses(regionsInfo);        
    }

    // Update is called once per frame
    void Update()
    {
        if (isDelivery)
        {
            timer += Time.deltaTime;
            if (timer > 0.2f)
            {
                deliveryTime += 5 * timer;
                timer = 0;
                levelUI.ViewTime(Mathf.RoundToInt(deliveryTime));
            }
        }
    }

    public void MoveToVillage(int numVillage)
    {
        levelUI.PlayFone(1);
        currentVillage = numVillage;
        postStage.SetMails(totalMails);
        deliveryTime = 0;
        levelUI.ViewTime(0);
        player.ResetVillagePos();
        isDelivery = true;
        currentVillageInfo = regionsInfo.GetVillageInfo(currentVillage);
        if (currentVillageInfo != null)
        {
            villageControl.SetVillageInfo(currentVillageInfo);
        }
    }

    public void StopDelivery()
    {
        isDelivery = false;
    }

    public void ViewReport(StatMails stat, int countAtemptDelivery)
    {
        int dopPoints = GameManager.Instance.currentPlayer.GetDopPointSkils();
        GameManager.Instance.currentPlayer.totalGold += dopPoints;
        endDayUI.ViewReport(stat, countAtemptDelivery, dopPoints, GameManager.Instance.currentPlayer.totalGold);

        totalMails.GenerateNewMails(7, GameManager.Instance.currentPlayer.skils.MaxModeAdress, GameManager.Instance.currentPlayer.skils.MaxTypeMails, regionsInfo, true);

        //  Пока для Debug (без перезагрузки всё итак обновляется)
        //GameManager.Instance.mailRepositoryInfo = totalMails.ToCsvString();
        //GameManager.Instance.SaveGame();
    }
}
