using System;
using UnityEngine;
using UnityEngine.UI;

public class MapControl : MonoBehaviour
{
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private GameObject mapPanel;
    [SerializeField] private TailPath[] tailPaths;
    [SerializeField] private RectTransform postCar;
    [SerializeField] private Text txtDay;
    [SerializeField] private Text txtTime;
    [SerializeField] private Button btnMarshrut;

    private TailPath currentTailPath = null;
    private int currentTailIndex = 0;
    private float timer = 0;
    private int countTimer = 0;
    private int maxTimer = 30;
    private bool isMoving = false;
    private Vector3 startPos;
    private Vector2 canvasSize;

    private int restTime = 480;
    private int[] VillageMoveTimes = { 30, 35, 25, 35, 35, 25, 25, 30 };

    public int RestTime { get { return restTime; } }

    private void OnEnable()
    {
        EffectSignals.OnSendPairVillageTime += ReceiveVillageTime;
        
    }

    private void OnDisable()
    {
        EffectSignals.OnSendPairVillageTime -= ReceiveVillageTime;
    }

    private void ReceiveVillageTime(Pair pair)
    {
        restTime -= pair.Value;
        if (restTime < 0)
        {   //  Завершить день
            restTime = 0;
            CloseDay();
        }
        else
        {
            UpdateTextMarshrut("Ехать по маршруту");
        }
        ViewTime(restTime);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = postCar.position;
        canvasSize = new Vector2(Screen.width, Screen.height);
        ViewDay();
        ViewTime(restTime);
    }

    // Update is called once per frame
    void Update()
    {
        if (isMoving)
        {
            timer += Time.deltaTime;
            if (timer > 0.1f)
            {
                timer = 0;
                int dTm = Mathf.RoundToInt((VillageMoveTimes[currentTailIndex % 8] * countTimer) / (float)maxTimer);
                if (restTime - dTm > 0) ViewTime(restTime - dTm);
                else
                {
                    countTimer = 0;
                    restTime = 0;
                    isMoving = false;
                    CloseDay();
                    return;
                }
                countTimer++;
                if (countTimer > maxTimer)
                {   //  приехали
                    isMoving = false;
                    countTimer = 0;
                    restTime -= VillageMoveTimes[currentTailIndex % 8];
                    levelManager.MoveToVillage(currentTailIndex, restTime);
                    currentTailIndex++;
                    mapPanel.SetActive(false);
                    if (currentTailIndex == tailPaths.Length)
                    {   //  приехали в город - это конец дня? (пока без повторного объезда)
                        CloseDay();
                    }
                }
                else
                {
                    float dx = (currentTailPath.endX - currentTailPath.startX) * (float)countTimer / maxTimer;
                    float dy = (currentTailPath.endY - currentTailPath.startY) * (float)countTimer / maxTimer;
                    int gradus = 0;
                    if (dx < 0) gradus = 180;
                    postCar.rotation = Quaternion.Euler(0, gradus, 0);
                    Vector3 delta = new Vector3(dx, dy, 0), d = delta;
                    Vector2 circlePos = new Vector2(dx - canvasSize.x / 2, dy - canvasSize.y / 2);
                    float atan = Mathf.Atan2(dy, dx);
                    delta.x += (maxTimer / 2 - Mathf.Abs(maxTimer / 2 - countTimer)) * Mathf.Sin(atan);
                    delta.y -= (maxTimer / 2 - Mathf.Abs(maxTimer / 2 - countTimer)) * Mathf.Cos(atan);
                    //print($"d={d}   atan={atan}    delta={delta}");
                    postCar.position = startPos + delta;
                }
            }
        }
    }

    public void ViewTime(int minute)
    {
        txtTime.text = $"{(minute / 60):D02}:{(minute % 60):D02}";
    }

    public void ViewDay()
    {
        txtDay.text = $"День {GameManager.Instance.currentPlayer.maxLevel}";
    }

    public void BeginMarshrut()
    {
        currentTailIndex %= tailPaths.Length;
        //print($"currentTailIndex = {currentTailIndex} maxPath = {tailPaths.Length}");
        SelectTail(currentTailIndex);
        
    }

    public void CloseDay()
    {
        UpdateTextMarshrut("Начать маршрут");
        currentTailIndex = 0;
        restTime = 480;
        ViewTime(restTime);
        countTimer = 0;
        int i, exp = 0, countSuccesMails = 0, countDeliveryMails = levelManager.TotalMails.CountDeliveryMails;
        StatMails stat = new StatMails();
        MailItemInfo mi = null;
        for (i = 0; i < countDeliveryMails; i++)
        {
            mi = levelManager.TotalMails.GetDelliveryMailByIndex(i);
            if (mi != null)
            {
                if (mi.CheckDelivery())
                {
                    exp += mi.GetExp();
                    stat.AddMail(mi.TypeMail);
                    mi.ChangeMailStatus(4);
                }
                else
                {
                    mi.DeliveryAdd();
                    mi.ChangeMailStatus(3);
                    if (mi.CheckPoint())
                    {
                        stat.AddPoints();
                        mi.ChangeMailStatus(4);
                    }
                }
            }
        }
        countSuccesMails = stat.CountAllMails;
        if (countSuccesMails > 0 || stat.CountPoints > 0) levelManager.TotalMails.DeleteMarkeringMails();
        GameManager.Instance.currentPlayer.currentScore = exp;
        levelManager.ViewReport(stat, countDeliveryMails);
        ViewDay();
    }

    private void UpdateTextMarshrut(string txt)
    {
        Text text = btnMarshrut.GetComponentInChildren<Text>();
        if (text != null ) text.text = txt;
    }

    public void SelectTail(int numTail = 0)
    {
        if (numTail >= 0 && numTail < tailPaths.Length)
        {
            currentTailPath = tailPaths[numTail];
            currentTailPath = new TailPath(Mathf.RoundToInt(currentTailPath.startX * canvasSize.x / 800), Mathf.RoundToInt(currentTailPath.startY * canvasSize.y / 600), 
                Mathf.RoundToInt(currentTailPath.endX * canvasSize.x / 800), Mathf.RoundToInt(currentTailPath.endY * canvasSize.y / 600));
            //currentTailPath.startX = (int)canvasSize.x / 2;currentTailPath.startY = (int)canvasSize.y / 2;
            currentTailIndex = numTail;
            startPos = new Vector3(currentTailPath.startX, currentTailPath.startY, 0);
            isMoving = true;
            //print($"TailPath = {currentTailPath}    startPos = {startPos}");
        }
    }
}

[Serializable]
public class StatMails
{
    private int countMessages;
    private int countBoxes;
    private int countTlg;
    private int countFastMessages;
    private int countFastBoxes;
    private int countFastTlg;

    private int countPoints;

    public int CountPoints { get { return countPoints; } }
    public int CountAllMails { get { return countMessages + countBoxes + countTlg + countFastMessages + countFastBoxes + countFastTlg; } }
    public int CountMessages { get { return countMessages; } }
    public int CountBoxes { get { return countBoxes; } }
    public int CountTlg { get { return countTlg; } }
    public int CountFastMessages { get { return countFastMessages; } }
    public int CountFastBoxes { get { return countFastBoxes; } }
    public int CountFastTlg { get { return countFastTlg; } }

    public StatMails() 
    {
        countMessages = 0;
        countBoxes = 0;
        countTlg = 0;
        countFastMessages = 0;
        countFastBoxes = 0;
        countFastTlg = 0;
    }

    public void AddMail(int typeMail)
    {
        switch(typeMail)
        {
            case 0:
                countMessages++;
                break;
            case 1:
                countBoxes++;
                break;
            case 2:
                countTlg++;
                break;
            case 3:
                countFastMessages++;
                break;
            case 4:
                countFastBoxes++;
                break;
            case 5:
                countFastTlg++;
                break;
        }
    }

    public void AddPoints()
    {
        countPoints++;
    }
}

[Serializable]
public class TailPath
{
    public int startX;
    public int startY;
    public int endX;
    public int endY;

    public TailPath() { }
    public TailPath(int startX, int startY, int endX, int endY)
    {
        this.startX = startX;
        this.startY = startY;
        this.endX = endX;
        this.endY = endY;
    }

    public override string ToString()
    {
        return $"sX={startX} sY={startY} eX={endX} eY={endY}";
    }
}
