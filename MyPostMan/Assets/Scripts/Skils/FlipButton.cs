using UnityEngine;
using UnityEngine.UI;

public class FlipButton : MonoBehaviour
{
    private Transform gameTransform;

    private Vector2 dir;
    private RectTransform rectBtn;

    private float speed = 30f;
    private float timer = 0;
    private float liveTime = 1f;

    private bool isMoving = false;
    private Vector2 startPosition;

    private WallMatGame game = null;
    private int _id;
    private Sprite sprite;  //  ???

    public int ID { get { return _id; } }

    private void Awake()
    {
        rectBtn = GetComponent<RectTransform>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void SetGame(WallMatGame game)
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
