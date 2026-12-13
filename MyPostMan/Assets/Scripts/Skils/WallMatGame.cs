using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WallMatGame : MonoBehaviour
{
    //[SerializeField] GameObject buttonPrefab; // префаб кнопки (с SkillMove — см. ниже)
    //[SerializeField] RectTransform field; // игровое поле (панель внутри Canvas)
    //private SkillMove[] moves; // 2 экз. SkillMove — заполнишь в инспекторе

    [SerializeField] private SkilsUI skilsUI;
    [SerializeField] private GameObject btnPrefab;
    [SerializeField] private GameObject ceilPrefab;
    [SerializeField] private Sprite[] sprites;
    [SerializeField] private Color[] colors;
    [SerializeField] private Dropdown dropdownColor;
    [SerializeField] private Button startBtn;

    private List<GameObject> buttons = new List<GameObject>();
    private List<FlipButton> movBtns = new List<FlipButton>();

    private List<GameObject> ceils = new List<GameObject>();
    private List<CeilButton> ceilBtns = new List<CeilButton>();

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

    private int currentPoleIndex = 0;
    private int[] countColum = { 2, 3, 4, 3, 4, 4 };
    private int[] countRow = { 2, 2, 2, 3, 3, 4 };
    private int[] ofs_X = { -50, -100, -150, -100, -150, -150 };
    private int[] ofs_Y = { -50, -50, -50, -100, -100, -150 };
    private int[] countButtons = { 4, 6, 8, 9, 12, 16 };
    private int currentCountButtons = 0;


    void Start()
    {
        //moves = new SkillMove[2];
        //for (int i = 0; i < 2; i++)
        //{
        //    GameObject b = Instantiate(buttonPrefab, field, false); // false — не «true»: в координатах поля
        //    SkillMove sm = b.GetComponent<SkillMove>();
        //    if (sm != null && moves != null && i < moves.Length)
        //    {
        //        //sm.speed = moves[i].speed; // своя скорость у кнопки 0 и 1
        //        //sm.moveTime = moves[i].moveTime; // своё время
        //        //sm.direction = moves[i].direction;// своё направление
        //        sm.speed = Random.Range(0, 30f); // своя скорость у кнопки 0 и 1
        //        sm.moveTime = Random.Range(5f, 15f); // своё время
        //        sm.direction = Vector2.up; // своё направление
        //    }
        //    moves[i] = sm;
        //    sm?.StartAtField(field); // стартовая позиция внутри rect поля
        //}
    }

    private void OnEnable()
    {
        int i;

        List<int> nums = new List<int>();
        int numColor = GameManager.Instance.currentPlayer.skils.MaxWallMat;
        currentPoleIndex = (numColor & 0xf) - 1;
        //        print($"");
        if (currentPoleIndex < 0) currentPoleIndex = 0;
        currentCountButtons = countButtons[currentPoleIndex];
        if (buttons.Count == 0 && movBtns.Count == 0)
        {
            for (i = 0; i < currentCountButtons; i++) CreateButton(i);
        }
        //multWin += 0.03f * (numColor & 0xf);
        for (i = 0; i < 7; i++)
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

    private void CreateButton(int num)
    {
        Vector2 startPos;
        GameObject ceil = Instantiate(ceilPrefab, gamePole, false);
        CeilButton ceilCntr = ceil.GetComponent<CeilButton>();
        //startPos = new Vector2(Random.Range(gameRect.min.x + 40, gameRect.max.x - 40), Random.Range(gameRect.min.y + 40, gameRect.max.y - 40));
        startPos = new Vector2( gameRect.max.x / 2 + ofs_X[currentPoleIndex] + 100 * (num % countColum[currentPoleIndex]),
                                gameRect.max.y / 2 + ofs_Y[currentPoleIndex] + 100 * (num / countRow[currentPoleIndex]));
        print($"num={num}   startPos={startPos}");
        ceilCntr.SetGameAndParam(this, startPos, num);
        ceils.Add(ceil);
        ceilBtns.Add(ceilCntr);

        /*GameObject go = Instantiate(btnPrefab, gamePole, false);
        FlipButton btnCntr = go.GetComponent<FlipButton>();
        btnCntr.SetGame(this);
        buttons.Add(go);
        movBtns.Add(btnCntr);*/
    }

    public void ClickButton(GameObject btn, bool isClick = true)
    {

    }

    public void ClickCeil(GameObject btn, bool isClick = true)
    {

    }
}
