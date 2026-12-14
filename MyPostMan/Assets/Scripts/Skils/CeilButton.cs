using UnityEngine;
using UnityEngine.UI;

public class CeilButton : MonoBehaviour
{
    private WallMatGame game = null;
    private RectTransform rectBtn;
    private int _id;
    private Color _oldColor;
    private Image _img;
    public int ID { get { return _id; } }
    public Vector2 AnchoredPosition { get {  return rectBtn.anchoredPosition; } }
    private void Awake()
    {
        rectBtn = GetComponent<RectTransform>();
        _img = GetComponent<Image>();
        _oldColor = _img.color;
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

    public void ChangeFone(int numColor)
    {
        if (numColor == 0) _img.color = _oldColor;
        if (numColor == 1) _img.color = Color.green;
        if (numColor == 2) _img.color = Color.red;
    }
}
