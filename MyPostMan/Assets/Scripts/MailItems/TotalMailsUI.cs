using UnityEngine;
using UnityEngine.UI;

public class TotalMailsUI : MonoBehaviour
{
    [SerializeField] private MailRepository mails;

    [SerializeField] private GameObject[] totalItemMails;
    [SerializeField] private GameObject[] bagItemMails;

    [SerializeField] private Text txtTotalCount;
    [SerializeField] private Text txtBagCount;

    [SerializeField] private Button[] btnTotal;
    [SerializeField] private Button[] btnBag;

    private int currentTotalInd = 0;
    private int currentBagInd = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //UpdateTotalItems();
    }

    public void SetMails(MailRepository repository)
    {
        mails = repository;
        UpdateTotalItems();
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
        if (currentTotalInd + 2 < mails.CountMails)
        {
            currentTotalInd++;
            UpdateTotalItems();
        }
    }

    private void UpdateTotalItems()
    {
        int i;
        txtTotalCount.text = mails.CountMails.ToString();

        for (i = 0; i < totalItemMails.Length; i++)
        {
            if (i < mails.CountMails)
            {
                totalItemMails[i].SetActive(true);
                MailItemInfo mi = mails.GetMailByIndex(i + currentTotalInd);
                Text nameMail = totalItemMails[i].transform.GetChild(0).gameObject.GetComponent<Text>();
                Text adress = totalItemMails[i].transform.GetChild(3).gameObject.GetComponent<Text>();
                Text param = totalItemMails[i].transform.GetChild(4).gameObject.GetComponent<Text>();
                nameMail.text = mails.GetNameMails(mi.TypeMail);
                adress.text = mi.Adress;
                param.text = $"Доставок {mi.DeliveryCount} из {mi.MaxDeliveryCount}. Опыт {mi.GetExp()}";
            }
            else
            {
                totalItemMails[i].SetActive(false);
            }
        }
        btnTotal[0].interactable = currentTotalInd > 0;
        btnTotal[1].interactable = currentTotalInd + 2 < mails.CountMails;
    }
}
