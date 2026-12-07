using System;
using UnityEngine;
using UnityEngine.UI;

public class MapControl : MonoBehaviour
{
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private GameObject mapPanel;
    [SerializeField] private TailPath[] tailPaths;
    [SerializeField] private RectTransform postCar;
    [SerializeField] private Text txtTime;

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

        }
        ViewTime(restTime);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = postCar.position;
        canvasSize = new Vector2(Screen.width, Screen.height);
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
                    CloseDay();
                }
                countTimer++;
                if (countTimer > maxTimer)
                {   //  приехали
                    isMoving = false;
                    countTimer = 0;
                    restTime -= VillageMoveTimes[currentTailIndex % 8];
                    levelManager.MoveToVillage(currentTailIndex);
                    currentTailIndex++;
                    mapPanel.SetActive(false);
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

    public void BeginMarshrut()
    {
        currentTailIndex %= tailPaths.Length;
        //print($"currentTailIndex = {currentTailIndex} maxPath = {tailPaths.Length}");
        SelectTail(currentTailIndex);
        
    }

    public void CloseDay()
    {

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
