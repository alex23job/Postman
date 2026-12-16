using UnityEngine;
using UnityEngine.UI;

public class PostStage : MonoBehaviour
{
    [SerializeField] private LevelManager levelManager;

    [SerializeField] private GameObject select;     //  яркий ободок вокруг
    [SerializeField] private GameObject postBox;    //  ящик
    [SerializeField] private GameObject[] mailConverts; //  стопка конвертов

    [SerializeField] private GameObject postStagePanel;
    [SerializeField] private GameObject itemPanel;
    [SerializeField] private Text txtCount;
    [SerializeField] private Text txtAdress;
    [SerializeField] private Text txtStatus;
    [SerializeField] private Button btnNext;

    private MailRepository mails = null;
    private int currentInd = 0;
    private int mailsID = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public void SetMails(MailRepository repository)
    {
        mails = repository;
        ViewBoxAndConverts();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            select.SetActive(true);
            postStagePanel.SetActive(true);
            UpdateItemPanel();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Invoke("HideSelect", 0.5f);
        }
    }

    private void HideSelect()
    {
        select.SetActive(false);
        ClosePanel();
    }

    private void ViewBoxAndConverts()
    {
        int i, countVillageMails = mails.CountVillageMails(levelManager.CurrentVillage);
        int countBox = 0, countConvert = 0;
        MailItemInfo mi = null;
        for (i = 0; i < countVillageMails; i++)
        {
            mi = mails.GetVillageMailByIndex(i);
            if (mi != null)
            {
                if (mi.TypeMail == 1 || mi.TypeMail == 4) countBox++;
                else countConvert++;
            }
        }
        postBox.SetActive(countBox > 0);
        for (i = 0; i < mailConverts.Length; i++)
        {
            mailConverts[i].SetActive(i < countConvert);
        }
    }

    private void UpdateItemPanel()
    {
        int i, countVillageMails = mails.CountVillageMails(levelManager.CurrentVillage);
        //print($"numVil={levelManager.CurrentVillage}  countMails={countVillageMails}   totalMails={mails.CountMails}");
        int countNewMails = 0, countOldMails = 0;
        int countBox = 0, countConvert = 0;
        MailItemInfo mi = null;
        for (i = 0; i < countVillageMails; i++)
        {
            mi = mails.GetVillageMailByIndex(i);
            if (mi != null)
            {
                if (mi.DeliveryCount == 0) countNewMails++;
                if (mi.DeliveryCount > 0) countOldMails++;
                if (mi.TypeMail == 1 || mi.TypeMail == 4) countBox++;
                else countConvert++;
            }
        }
        txtCount.text = $"{countNewMails} / {countOldMails}";
        postBox.SetActive(countBox > 0);
        for (i = 0; i < mailConverts.Length; i++) 
        {
            mailConverts[i].SetActive(i < countConvert);
        }

        if ((countNewMails + countOldMails) > 0)
        {
            mi = mails.GetVillageMailByIndex(currentInd);
            if (mi != null)
            {
                Text nameMail = itemPanel.transform.GetChild(0).gameObject.GetComponent<Text>();
                nameMail.text = mails.GetNameMails(mi.TypeMail);
                txtAdress.text = mi.Adress;
                txtStatus.text = $"Доставок {mi.DeliveryCount} из {mi.MaxDeliveryCount}. Опыт {mi.GetExp()}";
                mailsID = mi.MailID;
            }
        }
        
        GameObject freePanel = itemPanel.transform.GetChild(5).gameObject;
        if (freePanel != null) freePanel.SetActive((countNewMails + countOldMails) == 0);
        btnNext.interactable = (countNewMails + countOldMails) > 0;
    }
    
    public void OnClickNext()
    {
        int countMails = mails.CountVillageMails(levelManager.CurrentVillage);
        if (currentInd < countMails)
        {
            currentInd++;
            currentInd %= countMails;
            UpdateItemPanel();
        }
    }

    public void OnClickTake()
    {
        //MailItemInfo mi = mails.GetMailByID(currentInd);
        MailItemInfo mi = mails.GetMailByID(mailsID);
        if (mi != null)
        {
            mi.ChangeMailStatus(0);
            UpdateItemPanel();
        }
    }

    public void ClosePanel()
    {
        int i, countVillageMails = mails.CountVillageMails(levelManager.CurrentVillage);
        MailItemInfo mi = null;
        for (i = 0; i < countVillageMails; i++)
        {
            mi = mails.GetVillageMailByIndex(i);
            if (mi != null)
            {
                mi.ChangeMailStatus(0);
            }
        }
        postStagePanel.SetActive(false);
    }
}
