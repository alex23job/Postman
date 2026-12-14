using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WallMatGame : MonoBehaviour
{
    //[SerializeField] GameObject buttonPrefab; // префаб кнопки (с SkillMove Ч см. ниже)
    //[SerializeField] RectTransform field; // игровое поле (панель внутри Canvas)
    //private SkillMove[] moves; // 2 экз. SkillMove Ч заполнишь в инспекторе

    [SerializeField] private SkilsUI skilsUI;
    [SerializeField] private GameObject btnPrefab;
    [SerializeField] private GameObject ceilPrefab;
    [SerializeField] private Sprite[] sprites;
    [SerializeField] private Color[] colors;
    [SerializeField] private Dropdown dropdownColor;
    [SerializeField] private Button startBtn;

    private List<GameObject> buttons = new List<GameObject>();
    private List<FlipButton> movBtns = new List<FlipButton>();

    private GameObject selectButton = null;

    private List<GameObject> ceils = new List<GameObject>();
    private List<CeilButton> ceilBtns = new List<CeilButton>();
    private List<Vector2> targetsPos = new List<Vector2>();

    [SerializeField] private RectTransform gamePole;
    private Rect gameRect;
    private int selectColor;

    private int countInCeils = 0;
    private int countYes = 0;
    private int countTotal = 0;
    private float timer = 0;
    private int second = 0;
    [SerializeField] private int maxSecond = 30;
    private int viewSecond = 4;
    private bool isEndGame = false;
    private bool isViewCeils = true;
    private float multWin = 0.5f;

    private string[] nameColorRoof = { "бордовый", "жЄлтый", "серый", "бежевый", "коричневый", "оранжевый" };
    List<string> nameColors = new List<string>();

    private int currentPoleIndex = 0;
    private int[] countColum = { 2, 3, 4, 3, 4, 4 };
    private int[] countRow = { 2, 2, 2, 3, 3, 4 };
    private int[] ofs_X = { -50, -100, -150, -100, -150, -150 };
    private int[] ofs_Y = { -40, -40, -40, -80, -80, -120 };
    private int[] countButtons = { 4, 6, 8, 9, 12, 16 };
    private int currentCountButtons = 0;

    private void Awake()
    {
        for (int i = 0; i < colors.Length; i++)
        {
            colors[i] = new Color(colors[i].r, colors[i].g, colors[i].b, 1f);
        }
    }
    void Start()
    {
        //moves = new SkillMove[2];
        //for (int i = 0; i < 2; i++)
        //{
        //    GameObject b = Instantiate(buttonPrefab, field, false); // false Ч не Ђtrueї: в координатах пол€
        //    SkillMove sm = b.GetComponent<SkillMove>();
        //    if (sm != null && moves != null && i < moves.Length)
        //    {
        //        //sm.speed = moves[i].speed; // сво€ скорость у кнопки 0 и 1
        //        //sm.moveTime = moves[i].moveTime; // своЄ врем€
        //        //sm.direction = moves[i].direction;// своЄ направление
        //        sm.speed = Random.Range(0, 30f); // сво€ скорость у кнопки 0 и 1
        //        sm.moveTime = Random.Range(5f, 15f); // своЄ врем€
        //        sm.direction = Vector2.up; // своЄ направление
        //    }
        //    moves[i] = sm;
        //    sm?.StartAtField(field); // стартова€ позици€ внутри rect пол€
        //}
    }

    private void Update()
    {
        if (isEndGame) return;
        float deltaTm = Time.deltaTime;
        timer += deltaTm;
        if (timer > 1f)
        {
            timer -= 1f;
            second++;
            if (isViewCeils)
            {
                if (second > viewSecond)
                {
                    isViewCeils = false;
                    second = 0;
                    StartMoving();
                }
                else
                {
                    skilsUI.ViewWallMat(viewSecond - second, 0, 0, false);
                }
            }
            else
            {
                if (second > maxSecond)
                {   //  end game
                    isEndGame = true;
                    CheckWin();
                }
                else
                {
                    if (countInCeils >= currentCountButtons)
                    {   //  все €чейки заполнены - проверка и конец игры
                        isEndGame = true;
                        CheckWin();
                    }
                }
                
                skilsUI.ViewWallMat(maxSecond - second, countYes, countTotal);
            }
        }
        foreach (FlipButton fb in movBtns)
        {
            fb.Moving(deltaTm);
        }
    }

    private void CheckWin()
    {
        if (countYes > 0 && countYes >= countTotal)
        {   //  win
            skilsUI.ViewInfo("ћатериал изучен !!!", new Color(0.2f, 0.7f, 0.2f, 1f), new Color(0.9f, 1f, 0.9f, 1f), 2f);
            GameManager.Instance.currentPlayer.skils.AddWallMats(selectColor + 1);    //  это только добавл€ет счЄтчик цветов ?! - уже нет
        }
        else
        {   //  loss
            skilsUI.ViewInfo("¬рем€ закончилось !!!", new Color(0.7f, 0.2f, 0.2f, 1f), new Color(1f, 0.9f, 0.9f, 1f), 2f);
        }
        Invoke("HideGame", 2f);
    }

    private void HideGame()
    {
        skilsUI.CloseGame();
        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        int i;
        if (movBtns.Count > 0) ClearLists();

        List<int> nums = new List<int>();
        int numColor = GameManager.Instance.currentPlayer.skils.MaxWallMat;
        currentPoleIndex = (numColor & 0xf) - 1;
        //        print($"");
        if (currentPoleIndex < 0) currentPoleIndex = 0;
        currentCountButtons = countButtons[currentPoleIndex];
        viewSecond = 4 + 4 * currentPoleIndex;
        maxSecond = 30 + 40 * currentPoleIndex;
        countTotal = Mathf.RoundToInt((3f * currentCountButtons) / 4f);
        CreateTargetList();
        if (buttons.Count == 0 && movBtns.Count == 0)
        {
            for (i = 0; i < currentCountButtons; i++) CreateButton(i);
        }
        //multWin += 0.03f * (numColor & 0xf);
        for (i = 1; i < 7; i++)
        {
            if ((numColor & (1 << (i + 4))) == 0) nums.Add(i - 1);
        }
        nameColors.Clear();
        for (i = 0; i < nums.Count; i++)
        {
            if (nums[i] < nameColorRoof.Length) nameColors.Add(nameColorRoof[nums[i]]);
        }
        dropdownColor.options = nameColors.ConvertAll(s => new Dropdown.OptionData(s));
        startBtn.interactable = false;
        if (dropdownColor.options.Count == 1)
        {
            startBtn.interactable = true;
            OnColorChange();
        }
        isEndGame = true;
        skilsUI.ViewColor(countYes, maxSecond - second);
    }

    private void CreateTargetList()
    {
        int i;
        targetsPos.Clear();
        Vector2 pos;
        if (countRow[currentPoleIndex] == 2)
        {   //  дл€ 2 строк
            for (i = 0; i < currentCountButtons; i++)
            {
                pos = new Vector2(gameRect.max.x / 2 + ofs_X[currentPoleIndex] + 100 * (i % countColum[currentPoleIndex]),
                                        gameRect.max.y / 2 + ofs_Y[currentPoleIndex] + 80 * (i / countColum[currentPoleIndex]));
                pos.x *= 1.2f; pos.y *= 2.7f;
                targetsPos.Add(pos);
            }
        }
        if (countRow[currentPoleIndex] == 3)
        {   //  дл€ 3 строк
            for (i = 0; i < currentCountButtons; i++)
            {
                pos = new Vector2(gameRect.max.x / 2 + ofs_X[currentPoleIndex] + 100 * (i % countColum[currentPoleIndex]),
                                        gameRect.max.y / 2 + ofs_Y[currentPoleIndex] + 80 * (i / countColum[currentPoleIndex]));
                if (i / countColum[currentPoleIndex] == 1)
                {
                    if ((i % countColum[currentPoleIndex]) < 2) pos.x = gameRect.max.x / 2 - 200 - 50 * (countColum[currentPoleIndex] - 3);
                    else pos.x = gameRect.max.x / 2 + 200 + 50 * (countColum[currentPoleIndex] - 3);
                    if ((i % 2) == 0) pos.y = gameRect.max.y / 2 - 75; else pos.y = gameRect.max.y / 2 + 75;
                }
                else
                {
                    pos.x *= 1.2f; pos.y *= 2;
                }
                targetsPos.Add(pos);
            }
        }
        if (countRow[currentPoleIndex] == 4)
        {   //  дл€ 4 строк
            for (i = 0; i < currentCountButtons; i++)
            {
                pos = new Vector2(gameRect.max.x / 2 + ofs_X[currentPoleIndex] + 100 * (i % countColum[currentPoleIndex]),
                                        gameRect.max.y / 2 + ofs_Y[currentPoleIndex] + 80 * (i / countColum[currentPoleIndex]));
                if (i / countRow[currentPoleIndex] == 1)
                {
                    pos.x = gameRect.max.x / 2 - 250;
                    pos.y = gameRect.max.y / 2 + ofs_Y[currentPoleIndex] + 70 * (i % countColum[currentPoleIndex]);
                }
                else if (i / countRow[currentPoleIndex] == 2)
                {
                    pos.x = gameRect.max.x / 2 + 250;
                    pos.y = gameRect.max.y / 2 + ofs_Y[currentPoleIndex] + 70 * (i % countColum[currentPoleIndex]);
                }
                else
                {
                    pos.x *= 1.2f; pos.y *= 1.55f;
                }
                targetsPos.Add(pos);
            }
        }
    }
    private void CreateButton(int num)
    {
        Vector2 startPos;
        GameObject ceil = Instantiate(ceilPrefab, gamePole, false);
        CeilButton ceilCntr = ceil.GetComponent<CeilButton>();
        //startPos = new Vector2(Random.Range(gameRect.min.x + 40, gameRect.max.x - 40), Random.Range(gameRect.min.y + 40, gameRect.max.y - 40));
        startPos = new Vector2( gameRect.max.x / 2 + ofs_X[currentPoleIndex] + 100 * (num % countColum[currentPoleIndex]),
                                gameRect.max.y / 2 + ofs_Y[currentPoleIndex] + 80 * (num / countColum[currentPoleIndex]));
        //print($"num={num}   startPos={startPos}");
        ceilCntr.SetGameAndParam(this, startPos, num);
        ceils.Add(ceil);
        ceilBtns.Add(ceilCntr);

        GameObject go = Instantiate(btnPrefab, gamePole, false);
        FlipButton btnCntr = go.GetComponent<FlipButton>();
        int numTarget = Random.Range(0, targetsPos.Count);
        btnCntr.SetGameParams(this, startPos, num);
        btnCntr.SetMoveParams(targetsPos[numTarget]);
        targetsPos.RemoveAt(numTarget);
        buttons.Add(go);
        movBtns.Add(btnCntr);
    }

    public void OnColorChange()
    {
        //print($"value = {dropdownColor.value}     colorName = {nameColors[dropdownColor.value]}");
        int i, numColor = 0, numSprite = -1;
        bool isYes = false;
        for (i = 0; i < nameColorRoof.Length; i++)
        {
            if (nameColorRoof[i] == nameColors[dropdownColor.value])
            {
                numColor = i;
                isYes = true;
                break;
            }
        }
        if (isYes)
        {
            selectColor = numColor;
        }
        startBtn.interactable = true;

        List<int> nums = new List<int>();
        for(i = 0; i < movBtns.Count; i++) nums.Add(i);
        for (i = 0; i < movBtns.Count; i++)
        {
            FlipButton btnCntr = movBtns[i];
            numColor = selectColor;
            numSprite = Random.Range(0, nums.Count);
            if (i >= currentCountButtons / 2)
            {
                while (numColor == selectColor)
                {
                    numColor = Random.Range(0, colors.Length);
                }
            }
            //btnCntr.SetButtonParams(sprites[i % 8], colors[numColor]);
            btnCntr.SetButtonParams(sprites[nums[numSprite]], colors[numColor]);
            nums.RemoveAt(numSprite);
            btnCntr.HideSprite(false);
        }
    }

    public void StartGame()
    {
        skilsUI.PlayFone(2);
        startBtn.interactable = false;

        second = 0;
        countInCeils = 0;
        //countTotal = 0;
        countYes = 0;
        timer = 0;
        isEndGame = false;
        isViewCeils = true;
        skilsUI.ViewWallMat(viewSecond - second, 0, 0, false);
        foreach (FlipButton fb in movBtns)
        {
            fb.HideSprite(true);
        }
    }

    private void StartMoving()
    {
        foreach (FlipButton fb in movBtns)
        {
            fb.HideSprite(false);
            fb.StartMoving();
        }
    }
    public void ClickButton(GameObject btn, bool isClick = true)
    {
        selectButton = btn;
        FlipButton fb = btn.GetComponent<FlipButton>();
        print($"btn={btn.name} fb=<< {fb} >>  fb_id={(fb != null ? fb.ID : -1)}");
        if (fb != null)
        {
            fb.HideSprite(true);
        }
    }

    public void ClickCeil(GameObject btn, bool isClick = true)
    {
        if (selectButton != null)
        {
            FlipButton fb = selectButton.GetComponent<FlipButton>();
            CeilButton cb = btn.GetComponent<CeilButton>();
            if (fb != null && cb != null)
            {
                fb.SetMoveParams(cb.AnchoredPosition, false);
                //if (fb.ID == cb.ID) countYes++;
                countInCeils++;
                fb.SetCeilID(cb.ID);
                fb.StartMoving();
                selectButton = null;
            }
        }
    }

    public void ChangeFone(int ceilID, int flipID)
    {
        foreach(CeilButton cb in ceilBtns)
        {
            if (cb.ID == ceilID)
            {
                int numColor = 1;
                if (ceilID != flipID) numColor = 2;
                if (numColor == 1)
                {
                    countYes++;
                    skilsUI.PlayEffects(0);
                }
                cb.ChangeFone(numColor);
            }
        }
    }

    private void ClearLists()
    {
        int i;
        movBtns.Clear();
        for (i = buttons.Count; i > 0; i--)
        {
            GameObject go = buttons[i - 1];
            buttons.RemoveAt(i - 1);
            Destroy(go);
        }
        ceilBtns.Clear();
        for (i = ceils.Count; i > 0; i--)
        {
            GameObject go = ceils[i - 1];
            ceils.RemoveAt(i - 1);
            Destroy(go);
        }
    }
}

