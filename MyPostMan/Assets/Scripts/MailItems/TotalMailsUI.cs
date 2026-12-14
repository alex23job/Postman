using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class TotalMailsUI : MonoBehaviour
{
    [SerializeField] private MailRepository mails;
    [SerializeField] private PlayerCloth playerCloth;

    [SerializeField] private GameObject[] totalItemMails;
    [SerializeField] private GameObject[] bagItemMails;

    [SerializeField] private Text txtTotalCount;
    [SerializeField] private Text txtBagCount;

    [SerializeField] private Button[] btnChangeTotal;
    [SerializeField] private Button[] btnChangeBag;

    [SerializeField] private Button[] btnTotal;
    [SerializeField] private Button[] btnBag;

    private int currentTotalInd = 0;
    private int currentBagInd = 0;

    private int[] mailsID = { 0, 0 };
    private int[] bagMailsID = { 0, 0 };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //UpdateTotalItems();
    }

    public void SetMails(MailRepository repository)
    {
        mails = repository;
        UpdateTotalItems();
        UpdateBagItems();
    }

    public void OnClickTotalPrev()
    {
        if (currentTotalInd > 0)
        {
            currentTotalInd--;
            UpdateTotalItems();
        }
    }
    public void OnClickTotalNext()
    {
        if (currentTotalInd + 2 < mails.CountTotalMails)
        {
            currentTotalInd++;
            UpdateTotalItems();
        }
    }

    public void OnClickBagPrev()
    {
        if (currentBagInd > 0)
        {
            currentBagInd--;
            UpdateBagItems();
        }
    }
    public void OnClickBagNext()
    {
        if (currentBagInd + 2 < mails.CountBagMails)
        {
            currentBagInd++;
            UpdateBagItems();
        }
    }

    private void UpdateTotalItems()
    {
        int i, countTotalMails = mails.CountTotalMails, countBagMails = mails.CountBagMails;
        txtTotalCount.text = countTotalMails.ToString();

        for (i = 0; i < totalItemMails.Length; i++)
        {
            if (i < countTotalMails)
            {
                totalItemMails[i].SetActive(true);
                MailItemInfo mi = mails.GetTotalMailByIndex(i + currentTotalInd);
                if (mi != null)
                {
                    mailsID[i] = mi.MailID;
                    Text nameMail = totalItemMails[i].transform.GetChild(0).gameObject.GetComponent<Text>();
                    Text adress = totalItemMails[i].transform.GetChild(3).gameObject.GetComponent<Text>();
                    Text param = totalItemMails[i].transform.GetChild(4).gameObject.GetComponent<Text>();
                    nameMail.text = mails.GetNameMails(mi.TypeMail);
                    adress.text = mi.Adress;
                    param.text = $"Доставок {mi.DeliveryCount} из {mi.MaxDeliveryCount}. Опыт {mi.GetExp()}";
                }
            }
            else
            {
                totalItemMails[i].SetActive(false);
            }
        }
        btnChangeTotal[0].interactable = currentTotalInd > 0;
        btnChangeTotal[1].interactable = currentTotalInd + 2 < countTotalMails;
        btnTotal[0].interactable = countBagMails < GameManager.Instance.currentPlayer.skils.BagSlots;
        btnTotal[1].interactable = countBagMails < GameManager.Instance.currentPlayer.skils.BagSlots;
        playerCloth.ViewConverts(countBagMails);
    }

    private void UpdateBagItems()
    {
        int i, countBagMails = mails.CountBagMails;
        txtBagCount.text = $"{countBagMails} / {GameManager.Instance.currentPlayer.skils.BagSlots}";

        for (i = 0; i < bagItemMails.Length; i++)
        {
            GameObject freePanel = bagItemMails[i].transform.GetChild(5).gameObject;
            if (freePanel != null) freePanel.SetActive(!(i < countBagMails));
            if (i < countBagMails)
            {
                MailItemInfo mi = mails.GetBagMailByIndex(i + currentBagInd);
                if (mi != null)
                {
                    bagMailsID[i] = mi.MailID;
                    Text nameMail = bagItemMails[i].transform.GetChild(0).gameObject.GetComponent<Text>();
                    Text adress = bagItemMails[i].transform.GetChild(3).gameObject.GetComponent<Text>();
                    Text param = bagItemMails[i].transform.GetChild(4).gameObject.GetComponent<Text>();
                    nameMail.text = mails.GetNameMails(mi.TypeMail);
                    adress.text = mi.Adress;
                    param.text = $"Доставок {mi.DeliveryCount} из {mi.MaxDeliveryCount}. Опыт {mi.GetExp()}";
                }
            }
            btnChangeBag[0].interactable = currentBagInd > 0;
            btnChangeBag[1].interactable = currentBagInd + 2 < countBagMails;
        }
    }

    public void OnClickToBag(int zn)
    {
        MailItemInfo mi = mails.GetMailByID(mailsID[zn]);
        if (mi != null)
        {
            if (mi.TypeMail == 1 || mi.TypeMail == 4)
            {
                PlayerMovement playerMovement = playerCloth.gameObject.GetComponent<PlayerMovement>();
                if (playerMovement != null)
                {
                    if (playerMovement.IsPostBox == false) playerMovement.SetPostBox(true);
                    else return;
                }
            }
            mi.ChangeMailStatus(2);
            UpdateBagItems();
        }
        UpdateTotalItems();
    }

    public void OnClickToTotal(int zn)
    {
        MailItemInfo mi = mails.GetMailByID(bagMailsID[zn]);
        if (mi != null)
        {
            if (mi.TypeMail == 1 || mi.TypeMail == 4)
            {
                PlayerMovement playerMovement = playerCloth.gameObject.GetComponent<PlayerMovement>();
                if (playerMovement != null)
                {
                    if (playerMovement.IsPostBox == true) playerMovement.SetPostBox(false);                    
                }
            }
            mi.ChangeMailStatus(0);
            UpdateBagItems();
        }
        UpdateTotalItems();
    }
}
