using Unity.VisualScripting;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private LevelUI levelUI;
    [SerializeField] private PlayerMovement player;
    [SerializeField] private VillageControl villageControl;
    [SerializeField] private PostStage postStage;
    [SerializeField] private EndDayUI endDayUI;
    [SerializeField] private StolbControl[] lights;
    [SerializeField] private Light sun;
    [SerializeField] private int levelWeather = 1;
    [SerializeField] private int morozSecondPoints = 600;
    [SerializeField] private int waterSecondPoints = 900;

    [SerializeField] private ParticleSystem snow;
    [SerializeField] private ParticleSystem rain;

    private Village currentVillageInfo = null;

    private RegionsInfo regionsInfo = null;
    private MailRepository totalMails = null;

    private int currentVillage = 0;
    private float deliveryTime = 0;
    private float timer = 0;
    private bool isDelivery = false;
    private int dayTime = 0;

    private PlayerCloth playerCloth = null;
    private bool isWeatherPanel = false;
    public int CurrentVillage { get { return currentVillage; } }
    public int DeliveryTime { get { return Mathf.RoundToInt(deliveryTime); } }
    public MailRepository TotalMails { get { return totalMails; } }

    private void Awake()
    {
        playerCloth = player.gameObject.GetComponent<PlayerCloth>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //rain.gameObject.SetActive(false);
        //snow.gameObject.SetActive(false);
        rain.Stop();
        snow.Stop();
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
                if (isWeatherPanel)
                {
                    playerCloth.ChechWeatherPanel(1);
                }
            }
        }
    }

    public void MoveToVillage(int numVillage, int currentTime)
    {
        int expLevel = GameManager.Instance.currentPlayer.skils.GetExpLevel(GameManager.Instance.currentPlayer.totalScore);
        int curWeather = 0;
        if (expLevel >= levelWeather)
        {
            curWeather = Random.Range(0, 3);
            //if (currentVillageInfo != null && currentVillageInfo.OldWeather == 2) curWeather = 1;   //  проверяем дождь после снега
            if (curWeather == 2) snow.Play(); else snow.Stop();
            if (curWeather == 1) rain.Play(); else rain.Stop();
            if (playerCloth != null) playerCloth.ViewWeatherPanel(isWeatherPanel = true);
        }
        else
        {
            if (playerCloth != null) playerCloth.ViewWeatherPanel(isWeatherPanel = false);
            rain.Stop();
            snow.Stop();
        }
        levelUI.PlayFone(1);
        currentVillage = numVillage;
        postStage.SetMails(totalMails);
        deliveryTime = 0;
        levelUI.ViewTime(0);

        dayTime = currentTime;
        LightControl();

        player.ResetVillagePos();
        player.SetMultSpeed(GameManager.Instance.currentPlayer.skils.GetSpeedMult(false));
        isDelivery = true;
        currentVillageInfo = regionsInfo.GetVillageInfo(currentVillage);
        if (currentVillageInfo != null)
        {
            levelUI.ViewVillageTitle(currentVillageInfo.VillageName);
            villageControl.SetVillageInfo(currentVillageInfo, curWeather);
            if ((curWeather == 2) || (currentVillageInfo.OldWeather == 2)) playerCloth.SetMoroz();
            print($"curWeather={curWeather} oldWether={currentVillageInfo.OldWeather}");
        }
    }

    private void LightControl()
    {
        int i;
        bool isLight = true;
        if (dayTime > 420 || (dayTime > 60 && dayTime < 120))
        {   //  утро
            RenderSettings.ambientIntensity = 0.6f;
            sun.gameObject.SetActive(false);
        }
        else if (dayTime < 60)
        {
            RenderSettings.ambientIntensity = 0.3f;
            sun.gameObject.SetActive(false);
        }
        else
        {
            RenderSettings.ambientIntensity = 1f;
            sun.gameObject.SetActive(true);
            i = 100 - (dayTime - 120) / 2;
            sun.transform.rotation = Quaternion.Euler(new Vector3(50f, -50f + i, 0));
            isLight = false;
        }
        for (i = 0; i < lights.Length; i++) 
        {
            lights[i].SetSvet(isLight);
        }
    }

    public void StopDelivery()
    {
        isDelivery = false;
    }

    public void LossWeather(int val)
    {
        player.MoveToPostRoom();
        if (val == 1)   //  штраф мороз
        {
            deliveryTime += morozSecondPoints;
        }
        if (val == 2)   //  штраф за промоченные ноги
        {
            deliveryTime += waterSecondPoints;
        }
    }

    public void ViewReport(StatMails stat, int countAtemptDelivery)
    {
        int dopPoints = GameManager.Instance.currentPlayer.GetDopPointSkils();
        GameManager.Instance.currentPlayer.totalGold += dopPoints;
        endDayUI.ViewReport(stat, countAtemptDelivery, dopPoints, GameManager.Instance.currentPlayer.totalGold);
        GameManager.Instance.currentPlayer.totalScore += GameManager.Instance.currentPlayer.currentScore;
        GameManager.Instance.currentPlayer.currentScore = 0;

        int expLevel = GameManager.Instance.currentPlayer.skils.GetExpLevel(GameManager.Instance.currentPlayer.totalScore);
        if ((expLevel >= 6) && (GameManager.Instance.currentPlayer.skils.MaxModeAdress < 2)) GameManager.Instance.currentPlayer.skils.AddModeAdress(); //  1 => 2
        if ((expLevel >= 10) && (GameManager.Instance.currentPlayer.skils.MaxModeAdress == 2)) GameManager.Instance.currentPlayer.skils.AddModeAdress();    //  2 => 3

        if ((expLevel >= 1) && (GameManager.Instance.currentPlayer.skils.MaxTypeMails == 1)) GameManager.Instance.currentPlayer.skils.AddTypeMails(); //  1 => 2
        if ((expLevel >= 2) && (GameManager.Instance.currentPlayer.skils.MaxTypeMails == 2)) GameManager.Instance.currentPlayer.skils.AddTypeMails(); //  2 => 3
        if ((expLevel >= 3) && (GameManager.Instance.currentPlayer.skils.MaxTypeMails == 3)) GameManager.Instance.currentPlayer.skils.AddTypeMails(); //  3 => 4
        if ((expLevel >= 4) && (GameManager.Instance.currentPlayer.skils.MaxTypeMails == 4)) GameManager.Instance.currentPlayer.skils.AddTypeMails(); //  4 => 5
        if ((expLevel >= 5) && (GameManager.Instance.currentPlayer.skils.MaxTypeMails == 5)) GameManager.Instance.currentPlayer.skils.AddTypeMails(); //  5 => 6 max
        //if ((expLevel >= 6) && (GameManager.Instance.currentPlayer.skils.MaxTypeMails == 6)) GameManager.Instance.currentPlayer.skils.AddTypeMails(); //  3 => 4


        if (expLevel >= 8) GameManager.Instance.currentPlayer.skils.LernCloth(3);
        else if (expLevel >= 6) GameManager.Instance.currentPlayer.skils.LernCloth(2);
        else if (expLevel >= 3) GameManager.Instance.currentPlayer.skils.LernCloth(1);

        totalMails.GenerateNewMails(7, GameManager.Instance.currentPlayer.skils.MaxModeAdress, GameManager.Instance.currentPlayer.skils.MaxTypeMails, regionsInfo, true);
        totalMails.UpdateAdresses(regionsInfo);

        //print($"LM Report expLevel={expLevel}   mailCount={totalMails.CountMails}");

        //  Пока для Debug (без перезагрузки всё итак обновляется)
        GameManager.Instance.mailRepositoryInfo = totalMails.ToCsvString();
        GameManager.Instance.totalRegionInfo = regionsInfo.ToCsvStringCurrentRegion();
        GameManager.Instance.SaveGame();
    }
}
