using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FlipButton : MonoBehaviour
{
    private Transform gameTransform;

    private Vector2 dir;
    private RectTransform rectBtn;

    private float speed = 120f;
    private float timer = 0;
    private float liveTime = 1f;

    private bool isMoving = false;
    private Vector2 startPosition;

    private WallMatGame game = null;
    private int _id;
    private int _ceilID = -1;
    private Sprite sprite;  //  ???
    private Color color;
    private Image image;

    private List<Vector2> path = new List<Vector2>();
    private Vector2 target;
    private int pathIndex = 0;
    private float distance = 2f;
    public int ID { get { return _id; } }

    private void Awake()
    {
        rectBtn = GetComponent<RectTransform>();
        image = transform.GetChild(0).gameObject.GetComponent<Image>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void SetGameParams(WallMatGame game, Vector2 pos, int id)
    {
        _id = id;
        this.game = game;
        startPosition = pos;
        rectBtn.anchoredPosition = pos;

        gameObject.SetActive(false);
    }

    public void SetButtonParams(Sprite spr, Color col)
    {
        gameObject.SetActive(true);
        color = col;
        sprite = spr;
        image.color = color;
        image.sprite = sprite;
    }

    public void SetMoveParams(Vector2 targetPos, bool overCenter = true)
    {
        path.Clear();
        if (overCenter) path.Add(Vector2.zero);
        path.Add(targetPos);
        pathIndex = 0;
        target = path[pathIndex];
    }
    public void StartMoving()
    {
        isMoving = true;
    }
    public void HideSprite(bool val)
    {
        image.gameObject.SetActive(val);
    }
    public void Moving(float deltaTime)
    {
        if (isMoving)
        {
            Vector2 dir = target - rectBtn.anchoredPosition;
            if (dir.magnitude < distance)
            {
                rectBtn.anchoredPosition = target;
                pathIndex++;
                if (pathIndex < path.Count) target = path[pathIndex];
                else
                {   //  доехали в конечную точку маршрута
                    isMoving = false;
                    if (_ceilID != -1) game.ChangeFone(_ceilID, _id);
                }
            }
            else
            {
                rectBtn.anchoredPosition += dir.normalized * speed * deltaTime;
            }
            //if (timer > liveTime)
            //{
            //    timer = 0;
            //    isMoving = false;
            //    game.ClickButton(gameObject, false);
            //    //gameObject.SetActive(false);
            //    return;
            //}
            //rectBtn.anchoredPosition = startPosition + dir.normalized * speed * timer;
            //rectBtn.anchoredPosition += delta;
        }
    }
    public void OnClick()
    {
        //isMoving = false;
        game.ClickButton(gameObject);
    }

    public void SetCeilID(int id)
    {
        _ceilID = id;
    }
}
