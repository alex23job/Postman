using UnityEngine;
using UnityEngine.UI;

public class PlayerCloth : MonoBehaviour
{
    [SerializeField] private BagMails[] mailsBags;
    [SerializeField] private GameObject[] mailsMsgs;
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private PlayerWeatherUI weatherUI;

    [SerializeField] private GameObject clothPanel;
    [SerializeField] private Toggle toggleCap;
    [SerializeField] private Toggle toggleSchuba;
    [SerializeField] private Toggle[] togglesBots;

    [SerializeField] private GameObject cap;
    [SerializeField] private GameObject schuba;
    [SerializeField] private GameObject[] bags;
    [SerializeField] private GameObject[] bots;

    [SerializeField] private int maxWater = 60;
    [SerializeField] private int maxMoroz = 120;
    private int countInWater = 0;
    private int countMoroz = 100;
    private bool isTotalMoroz = false;
    private bool isMoroz = false;
    private bool isInWater = false;
    private PlayerMovement pm = null;
    private bool isSchuba = false;
    private bool isWelingtons = false;
    private bool isValenki = false;

    private void Awake()
    {
        pm = gameObject.GetComponent<PlayerMovement>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("TranslateMails", 1f);
        UpdateCloth();
    }

    private void UpdateCloth()
    {
        int cloth = GameManager.Instance.currentPlayer.skils.Cloth;
        cap.SetActive(cloth % 10 == 2);
        schuba.SetActive((cloth / 10000) % 10 == 2);
        bags[0].SetActive((cloth / 10000) % 10 != 2);
        bags[1].SetActive((cloth / 10000) % 10 == 2);
        bags[2].SetActive((cloth / 10000) % 10 != 2);
        bags[3].SetActive((cloth / 10000) % 10 == 2);
        bots[0].SetActive((cloth / 10) % 10 == 2);
        bots[1].SetActive((cloth / 100) % 10 == 2);
        bots[2].SetActive((cloth / 1000) % 10 == 2);
    }

    private void TranslateMails()
    {
        for (int i = 0; i < mailsBags.Length; i++)
        {
            mailsBags[i].SetMails(levelManager.TotalMails);
        }
    }

    public void DeliveryPost(int houseID, PostBoxControl pbc)
    {
        for (int i = 0; i < mailsBags.Length; i++)
        {
            if (mailsBags[i].gameObject.activeInHierarchy) mailsBags[i].SetHouseID(houseID, pbc);
        }
    }

    public void DeliveryBox(int houseID, SuportControl pbc, PlayerMovement pm)
    {
        for (int i = 0; i < mailsBags.Length; i++)
        {
            if (mailsBags[i].gameObject.activeInHierarchy) mailsBags[i].SetHouseID(houseID, pbc, pm);
        }
    }

    public void HideBagsPanel()
    {
        for (int i = 0; i < mailsBags.Length; i++)
        {
            if (mailsBags[i].gameObject.activeSelf) mailsBags[i].HideBagsPanel();
        }
    }

    public void ViewConverts(int count)
    {
        for (int i = 0; i < mailsBags.Length; i++)
        {
            if (mailsBags[i].gameObject.activeSelf) mailsBags[i].ViewConverts(count);
        }
    }

    public void ViewClothPanel()
    {
        clothPanel.SetActive(true);
        int cloth = GameManager.Instance.currentPlayer.skils.Cloth;
        //print($"cloth = {cloth}");
        toggleCap.isOn = cloth % 10 == 2;
        toggleSchuba.interactable = ((cloth / 10000) % 10) > 0;
        toggleSchuba.isOn = ((cloth / 10000) % 10) == 2;

        togglesBots[0].interactable = ((cloth / 100) % 100) > 0;
        togglesBots[0].isOn = ((cloth / 10) % 10) == 2;

        togglesBots[1].interactable = ((cloth / 100) % 10) > 0;
        togglesBots[1].isOn = ((cloth / 100) % 10) == 2;

        togglesBots[2].interactable = ((cloth / 1000) % 10) > 0;
        togglesBots[2].isOn = ((cloth / 1000) % 10) == 2;
    }

    public void OnCloseClothPanel()
    {   //  внести изменения 

        clothPanel.SetActive(false);
    }

    public void OnCapChanged()
    {
        cap.SetActive(toggleCap.isOn);
        GameManager.Instance.currentPlayer.skils.ChangeCloth(4, toggleCap.isOn);
    }
    public void OnSchubaChanged()
    {
        schuba.SetActive(toggleSchuba.isOn);
        for (int i = 0; i < 4; i++)
        {
            if (i % 2 == 0) bags[i].SetActive(toggleSchuba.isOn == false);
            else bags[i].SetActive(toggleSchuba.isOn == true);
        }
        isSchuba = toggleSchuba.isOn;
        GameManager.Instance.currentPlayer.skils.ChangeCloth(3, toggleSchuba.isOn);
    }

    public void OnBotsChanged()
    {
        int cloth = GameManager.Instance.currentPlayer.skils.Cloth;
        bots[0].SetActive(togglesBots[0].isOn);
        GameManager.Instance.currentPlayer.skils.ChangeCloth(0, togglesBots[0].isOn);
    }

    public void OnSapogChanged()
    {
        int cloth = GameManager.Instance.currentPlayer.skils.Cloth;
        bots[1].SetActive(togglesBots[1].isOn);
        isWelingtons = togglesBots[1].isOn;
        GameManager.Instance.currentPlayer.skils.ChangeCloth(1, togglesBots[1].isOn);
    }

    public void OnValenChanged()
    {
        int cloth = GameManager.Instance.currentPlayer.skils.Cloth;
        bots[2].SetActive(togglesBots[2].isOn);
        isValenki = togglesBots[2].isOn;
        GameManager.Instance.currentPlayer.skils.ChangeCloth(2, togglesBots[2].isOn);
    }

    public void ViewWeatherPanel(bool val)
    {
        if (val)
        {
            countInWater = 0;
            countMoroz = 2 * maxMoroz;
            isTotalMoroz = false;
            isMoroz = false;
            int cloth = GameManager.Instance.currentPlayer.skils.Cloth;
            isSchuba = (cloth / 10000) % 10 == 2;
            isWelingtons = (cloth / 100) % 10 == 2;
            isValenki = (cloth / 1000) % 10 == 2;
        }
        weatherUI.ViewWeatherPanel(val);
    }

    public void SetMoroz()
    {
        isTotalMoroz = true;
        isMoroz = true;
    }

    public void ChechWeatherPanel(int zn)
    {
        if (isTotalMoroz) // && isMoroz)
        {
            if (isMoroz)
            {   //  на улице
                if (!isValenki) countMoroz--;
                if (!isSchuba) countMoroz--;
            }
            else
            {   //  на почте или в магазине
                if (countMoroz < 2 * maxMoroz)
                {
                    countMoroz += 4;
                    if (countMoroz > 2 * maxMoroz) countMoroz = 2 * maxMoroz;
                }
            }
            if (countMoroz <= 0)
            {
                //countMoroz = 0;
                countMoroz = 2 * maxMoroz;
                levelManager.LossWeather(1);
            }
            weatherUI.ViewTermo(countMoroz, 2 * maxMoroz);
        }
        if (isInWater)
        {
            if (isWelingtons) return;
            countInWater++;
            if (countInWater >= maxWater)
            {
                //countInWater = maxWater;
                countInWater = 0;
                levelManager.LossWeather(2);
            }
            weatherUI.ViewWater(countInWater, maxWater);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Water"))
        {
            isInWater = true;
        }
        if (other.CompareTag("PostStory"))
        {
            isMoroz = false;
            StorePostControl spc = other.transform.parent.GetComponent<StorePostControl>();
            if (spc != null) spc.ViewLight(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Water"))
        {
            isInWater = false;
        }
        if (other.CompareTag("PostStory"))
        {
            isMoroz = true;
            StorePostControl spc = other.transform.parent.GetComponent<StorePostControl>();
            if (spc != null) spc.ViewLight(false);
        }
    }
}
