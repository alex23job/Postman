using UnityEngine;

public class CeilButton : MonoBehaviour
{
    private WallMatGame game = null;
    private RectTransform rectBtn;
    private int _id;

    public int ID { get { return _id; } }
    private void Awake()
    {
        rectBtn = GetComponent<RectTransform>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void SetGameAndParam(WallMatGame game, Vector2 pos, int id)
    {
        _id = id;
        this.game = game;
        //gameObject.SetActive(false);    //  ???
        rectBtn.anchoredPosition = pos;
    }

    public void OnClick()
    {
        game.ClickCeil(gameObject);
    }
}
