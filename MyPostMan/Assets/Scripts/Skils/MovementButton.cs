using UnityEngine;
using UnityEngine.UI;

public class MovementButton : MonoBehaviour
{
    private Transform gameTransform;

    private Vector2 dir;
    private RectTransform rectBtn;

    private float speed = 30f;
    private float timer = 0;
    private float liveTime = 1f;

    private bool isMoving = false;
    private Vector2 startPosition;

    private GameColor game = null;
    private int _id;
    private Sprite sprite;  //  ???

    public int ID {  get { return _id; } }

    private void Awake()
    {
        rectBtn = GetComponent<RectTransform>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //float timeLv = 2f;
        //SetParams(timeLv, Vector2.down, Vector3.zero);
    }

    public void Moving(float deltaTime)
    {
        if (isMoving)
        {
            timer += deltaTime;
            //Vector2 delta = new Vector2(dir.x * speed, dir.y * speed);
            //delta *= deltaTime;
            if (timer > liveTime)
            {
                timer = 0;
                isMoving = false;
                game.ClickButton(gameObject, false);
                //gameObject.SetActive(false);
                return;
            }
            rectBtn.anchoredPosition = startPosition + dir.normalized * speed * timer;
            //rectBtn.anchoredPosition += delta;
        }
    }

    public void SetMoveParams(float lvTm, Vector2 d, Vector2 startPos)
    {
        //print($"tm={lvTm}   dir={d}   startPos={startPos}");
        //startPos = new Vector2(100, 100);
        speed = Random.Range(20f, 40f);
        float mult = Random.Range(0.8f, 1.2f);
        transform.localScale = new Vector3(mult, mult, mult);
        rectBtn.anchoredPosition = startPos;
        startPosition = startPos;
        dir = d;
        timer = 0;
        liveTime = lvTm;
        isMoving = true;
    }

    public void SetButtonParam(int id, Sprite curSpr, Color col)
    {
        //print($"id={id}  curSpr={curSpr}  col={col}");

        gameObject.SetActive(true);
        _id = id;
        
        Image img = transform.GetChild(0).gameObject.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = curSpr;
            img.color = col;
        }
    }

    public void SetGame(GameColor game)
    {
        this.game = game;
        gameObject.SetActive(false);
    }

    public void OnClick()
    {
        isMoving = false;
        game.ClickButton(gameObject);
    }
}
