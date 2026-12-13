using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameColor : MonoBehaviour
{
    [SerializeField] private SkilsUI skilsUI;
    [SerializeField] private GameObject btnPrefab;
    [SerializeField] private Sprite[] sprites;
    [SerializeField] private Color[] colors;
    [SerializeField] private Dropdown dropdownColor;
    [SerializeField] private Button startBtn;

    private List<GameObject> buttons = new List<GameObject>();
    private List<MovementButton> movBtns = new List<MovementButton>();

    [SerializeField] private RectTransform gamePole;
    private Rect gameRect;
    private int selectColor;

    private int countYes = 0;
    private int countTotal = 0;
    private float timer = 0;
    private int second = 0;
    [SerializeField] private int maxSecond = 30;
    private bool isEndGame = false;
    private float multWin = 0.5f;

    private string[] nameColorRoof = { "Белый", "Розовый", "Жёлтый", "Голубой", "Красный", "Зелёный", "Синий", "Сиреневый", "Коричневый" };
    List<string> nameColors = new List<string>();


    private void Awake()
    {
        for (int i = 0; i < colors.Length; i++)
        {
            colors[i] = new Color(colors[i].r, colors[i].g, colors[i].b, 1f);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameRect = gamePole.rect;
        print($"{gamePole.rect}  {gamePole.rect.size}");
    }

    private void OnEnable()
    {
        int i;
        if (buttons.Count == 0 && movBtns.Count == 0)
        {
            for (i = 0; i < 4; i++) CreateButton();
        }

        List<int> nums = new List<int>();
        int numColor = GameManager.Instance.currentPlayer.skils.MaxColor;
        multWin += 0.04f * (numColor & 0xf);
        for (i = 0; i < 9; i++)
        {
            if ((numColor & (1 << (i + 4))) == 0) nums.Add(i);
        }
        for (i = 0; i < nums.Count; i++)
        {
            nameColors.Add(nameColorRoof[nums[i]]);
        }
        dropdownColor.options.Clear();
        dropdownColor.options = nameColors.ConvertAll(s => new Dropdown.OptionData(s));
        startBtn.interactable = false;
        isEndGame = true;
        skilsUI.ViewColor(countYes, maxSecond - second);
    }

    private void CreateButton()
    {
        GameObject go = Instantiate(btnPrefab, gamePole, false);
        MovementButton btnCntr = go.GetComponent<MovementButton>();
        btnCntr.SetGame(this);
        buttons.Add(go);
        movBtns.Add(btnCntr);
    }

    // Update is called once per frame
    void Update()
    {
        if (isEndGame) return;
        float deltaTm = Time.deltaTime;
        timer += deltaTm;
        if (timer > 1f)
        {
            timer -= 1f;
            second++;
            if (second > maxSecond)
            {   //  end game
                isEndGame = true;
                startBtn.interactable = false;
                if (countYes > (multWin * countTotal))
                {   //  win
                    skilsUI.ViewInfo("Цвет изучен !!!", new Color(0.2f, 0.7f, 0.2f, 1f), new Color(0.9f, 1f, 0.9f, 1f), 2f);
                    GameManager.Instance.currentPlayer.skils.AddRoofColor(selectColor);    //  это только добавляет счётчик цветов ?! - уже нет
                }
                else
                {   //  loss
                    skilsUI.ViewInfo("Время закончилось !!!", new Color(0.7f, 0.2f, 0.2f, 1f), new Color(1f, 0.9f, 0.9f, 1f), 2f);
                }
                Invoke("HideGame", 2f);
            }
            skilsUI.ViewColor(countYes, maxSecond - second);
        }
        foreach(MovementButton mb in movBtns)
        {
            mb.Moving(deltaTm);
        }
    }

    private void HideGame()
    {
        skilsUI.CloseGame();
        gameObject.SetActive(false);
    }

    public void StartGame()
    {
        skilsUI.PlayFone(1);

        int i = 0;
        second = 0;
        countTotal = 0;
        countYes = 0;
        timer = 0;
        isEndGame = false;
        skilsUI.ViewColor(countYes, maxSecond - second);

        //  пока без выбора пользователя
        //List<int> nums = new List<int>();
        //int numColor = GameManager.Instance.currentPlayer.skils.MaxColor;
        //multWin += 0.04f * (numColor & 0xf);
        //for (i = 0; i < 9; i++)
        //{
        //    if ((numColor & (1 << (i + 4))) == 0) nums.Add(i);
        //}
        //i = Random.Range(0, nums.Count);
        //selectColor = nums[i];

        foreach (MovementButton mb in movBtns)
        {
            RestartButton(mb);
        }
    }

    private void RestartButton(MovementButton mb)
    {
        Vector2 startPos, dir;
        float liveTime;

        mb.gameObject.SetActive(true);
        int numSelect = Random.Range(0, 2);
        int numSprite;
        int numCol = selectColor;
        if (numSelect == 0)
        {
            numSprite = Random.Range(0, 4);
            while (numCol == selectColor)
            {
                numCol = Random.Range(0, colors.Length);
            }
        }
        else
        {
            countTotal++;
            numSprite = Random.Range(4, sprites.Length);
        }
        Color col = colors[numCol];
        mb.SetButtonParam(numSprite * 10 + numCol, sprites[numSprite], col);
        liveTime = Random.Range(2f, 3.5f);
        startPos = new Vector2(Random.Range(gameRect.min.x + 40, gameRect.max.x - 40), Random.Range(gameRect.min.y + 40, gameRect.max.y - 40));
        if (startPos.x < gameRect.min.x / 2) dir = Vector2.right;
        else if (startPos.x > gameRect.max.x / 2) dir = Vector2.left;
        else if (startPos.y > gameRect.max.y / 2) dir = Vector2.down;
        else if (startPos.y < gameRect.min.y / 2) dir = Vector2.up;
        else dir = new Vector2(Random.Range(-1, 1), Random.Range(-1, 1));
        mb.SetMoveParams(liveTime, dir, startPos);
    }

    public void ClickButton(GameObject btn, bool isClick = true)
    {
        MovementButton mb = btn.GetComponent<MovementButton>();
        if (isClick)
        {
            //print($"id={mb.ID}");
            int numCol = mb.ID % 10;
            int numSpr = (mb.ID / 10) % 10;
            if (numCol == selectColor && numSpr > 3)
            {
                countYes++;
                skilsUI.ViewColor(countYes, maxSecond - second);
                skilsUI.PlayEffects(0);
            }
        }
        RestartButton(mb);
    }

    public void OnColorChange()
    {
        //print($"value = {dropdownColor.value}     colorName = {nameColors[dropdownColor.value]}");
        int i, numColor = 0;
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
    }

    public void OnExitGame()
    {
        isEndGame = true;
        second = 0;
        countTotal = 0;
        countYes = 0;
        timer = 0;
        skilsUI.ViewColor(countYes, maxSecond - second);
        movBtns.Clear();
        for (int i = buttons.Count; i > 0; i--)
        {
            GameObject go = buttons[i - 1];
            buttons.RemoveAt(i - 1);
            Destroy(go);
        }
    }
}
