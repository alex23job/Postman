using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainUI : MonoBehaviour
{
    [SerializeField] private Image storyImage;
    [SerializeField] private Text txtStory;

    [SerializeField] private Text txtEndGame;
    [SerializeField] private GameObject panelEndGame;
    [SerializeField] private Button nextGame;

    [SerializeField] private Sprite[] storySprites;

    private string[] storyText = {
    "В 80-е годы прошлого 20 века деревня в России богатством не блистала. Электричество уже провели, где-то был газ, дороги строились. Но со связью пока было плохо: от силы пару телефонов в сельсовете да на почте. До интернета ещё далеко. А люди писали письма, отправляли посылки и телеграммы. Вся надежда на почтальона !!!",
    "Наш герой только закончил школу. После успешного окончания курсов ДОСААФ он получил права. Надо как-то налаживать жизнь и устраиваться на работу.",
    "Почта была не только в деревне практически единственным средством обмена информацией на расстоянии между людьми. Там часто бывали очереди.",
    "Наш герой устроился работать почтальоном в сельской местности. Каждый день ему предстоит объезжать свой маршрут из нескольких деревень и доставлять корреспонденцию. Насколько хорошо у него будет получаться зависит только от тебя !!!"};

    private float timer = 0;
    private int curStoryIndex = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Application.targetFrameRate = 60;

        ViewStory();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > 10f)
        {
            timer = 0;
            NextStory();
        }
    }

    public void NextStory()
    {
        curStoryIndex++;
        curStoryIndex %= storySprites.Length;
        ViewStory();
    }

    private void ViewStory()
    {
        storyImage.sprite = storySprites[curStoryIndex];
        txtStory.text = storyText[curStoryIndex];
    }
    public void LoadLevel()
    {
        SceneManager.LoadScene("LevelScene");
    }

    public void NewGame()
    {
        GameManager.Instance.currentPlayer = PlayerInfo.FirstGame();
        GameManager.Instance.currentPlayer.maxLevel = 1;
        GameManager.Instance.currentPlayer.totalGold = 0;
        GameManager.Instance.currentPlayer.numberBonusDay = 0;
        GameManager.Instance.totalRegionInfo = RegionsInfo.GenerateRegion();
        GameManager.Instance.mailRepositoryInfo = "";
        GameManager.Instance.SaveGame();
        //print(GameManager.Instance.totalRegionInfo);
        SceneManager.LoadScene("LevelScene");
    }

    public void EndGame(int straf, int lev)
    {
        panelEndGame.SetActive(true);
        if (straf >= 10)
        {
            txtEndGame.text = $"Начальник Вас уволил - слишком много штрафов : {straf}\nНачинайте сначала, будьте внимательнее и кто знает, карьера начальника почтового отделения не заставит себя ждать!";
            nextGame.interactable = false;
        }
        if (lev >= 20)
        {
            txtEndGame.text = $"Вы большой молодец 20 уровень Ваш и должность Начальника почтового отделения !!!\nЭто ПОБЕДА !!!\nНачинайте сначала, и сделайте карьеру начальника почтового отделения ещё раз!";
            nextGame.interactable = false;
        }
    }

    public void NextGameButton(bool val)
    {
        nextGame.interactable = val;
    }

    public void LevelUps()
    {
        SceneManager.LoadScene("SkilsScene");
    }

    public void Quit()
    {
        Application.Quit();
    }

}
