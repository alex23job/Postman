using UnityEngine;
using UnityEngine.UI;

public class BagMails : MonoBehaviour
{
    [SerializeField] private GameObject[] converts;

    [SerializeField] private GameObject bagsPanel;
    [SerializeField] private Button[] btnChangeBag;
    [SerializeField] private GameObject[] bagItemMails;
    [SerializeField] private Text txtBagCount;

    private MailRepository mails = null;
    private int currentBagInd = 0;
    private int[] bagMailsID = { 0, 0 };
    private int houseID = -1;

    private PostBoxControl postBoxControl = null;
    private SuportControl suportControl = null;
    private PlayerMovement playerMovement = null;

    public void SetMails(MailRepository repository)
    {
        mails = repository;
        ViewConverts(mails.CountBagMails);
    }

    public void SetHouseID(int hid, PostBoxControl pbc)
    {
        houseID = hid;
        postBoxControl = pbc;
        bagsPanel.SetActive(true);
        UpdateBagItems();
    }

    public void SetHouseID(int hid, SuportControl pbc, PlayerMovement pm)
    {
        houseID = hid;
        suportControl = pbc;
        playerMovement = pm;
        bagsPanel.SetActive(true);
        UpdateBagItems();
    }

    public void HideBagsPanel()
    {
        bagsPanel.SetActive(false);
        postBoxControl = null;
        suportControl = null;
        playerMovement = null;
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

        for (i = 0; i < converts.Length; i++)
        {
            converts[i].SetActive(i < countBagMails);
        }
    }

    public void HideBagMails()
    {
        for (int i = 0; i < converts.Length; i++) { converts[i].SetActive(false); }
    }

    public void ViewConverts(int count)
    {
        for(int i = 0;i < converts.Length; i++)
        {
            converts[i].SetActive(i < count);
        }
    }

    public void OnClickToDelivery(int zn)
    {
        if (gameObject.activeInHierarchy == false) return;

        MailItemInfo mi = mails.GetMailByID(bagMailsID[zn]);
        if (mi != null)
        {
            //print($"OnClickToDelivery  zn={zn}  mailID={mi.MailID}  houseID={houseID}");
            if (suportControl != null)
            {
                mi.DeliveryMail(houseID);
                suportControl.SetBoxDelivery(true);
                if (playerMovement != null) playerMovement.SetPostBox(false);
            }
            else
            {
                mi.DeliveryMail(houseID);
                if (postBoxControl != null) postBoxControl.SetMsgDelivery(true);
            }
            UpdateBagItems();
        }
    }
}
