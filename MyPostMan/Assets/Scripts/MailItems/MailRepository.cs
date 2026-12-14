using System;
using System.Collections.Generic;
using System.Text;

[Serializable]
public class MailRepository
{
    private List<MailItemInfo> mailItems = new List<MailItemInfo>();
    private int nextID = 0;
    private string[] NameMails = { "Письмо", "Посылка", "Телеграмма", "Срочное письмо", "Срочная посылка", "Срочная телеграмма"};

    public int CountMails {  get { return mailItems.Count; } }
    public int CountTotalMails { get { SelectTotalMails(); return totalMails.Count; } }
    public int CountBagMails { get { SelectBagMails(); return bagMails.Count; } }

    public int CountDeliveryMails { get { SelectDeliveryMails();return deliveryMails.Count; } }
    public int CountVillageMails(int vilID)
    {
        SelectVillageMails(vilID);
        return villageMails.Count;
    } 

    private List<MailItemInfo> totalMails = new List<MailItemInfo>();
    private List<MailItemInfo> bagMails = new List<MailItemInfo>();
    private List<MailItemInfo> villageMails = new List<MailItemInfo>();
    private List<MailItemInfo> deliveryMails = new List<MailItemInfo>();

    public MailRepository() { }
    public MailRepository(string csv, char sep = '=')
    {
        if (csv == null || csv == "")
        {
            nextID = 0;
            mailItems = new List<MailItemInfo>();
            return;
        }
        string[] ar = csv.Split(sep, StringSplitOptions.RemoveEmptyEntries);
        if (ar.Length > 0)
        {
            if (int.TryParse(ar[0], out int ni)) nextID = ni; else nextID = 0;
            mailItems.Clear();
            for (int i = 1; i < ar.Length; i++)
            {
                mailItems.Add(new MailItemInfo(ar[i], '$'));
            }
        }
    }

    public void GenerateNewMails(int count, int maxAdrMode, int maxTypeMails, RegionsInfo reg, bool inPostOtdel = false)
    {
        int i, curMode, curType, houseID, villageID;
        Random rnd = new Random();
        for (i = 0; i < count; i++)
        {
            curMode = rnd.Next(maxAdrMode);
            curType = rnd.Next(maxTypeMails);
            houseID = reg.GetRndHouseIDFromVillage(inPostOtdel ? -1 : i);
            if (inPostOtdel)
            {   //  генерация отправления для отделения в деревне
                MailItemInfo mi = new MailItemInfo(curType, nextID++, "", houseID, curMode);
                //villageID = (houseID / 1000) % 10;
                //mi.ChangeMailStatus(3, villageID);
                mi.ChangeMailStatus(3, i);
                AddMail(mi);
                //Debug.Log($"");
            }
            else AddMail(new MailItemInfo(curType, nextID++, "", houseID, curMode));
        }
    }

    public string GetNameMails(int numType)
    {
        if (numType >= 0 && numType < NameMails.Length)
        {
            return NameMails[numType];
        }
        return "";
    }

    public MailItemInfo GetMailByIndex(int index)
    {
        return mailItems[index];
    }

    public MailItemInfo GetTotalMailByIndex(int index)
    {
        if (totalMails.Count > 0 && index >= 0 && index < totalMails.Count)
        {
            return totalMails[index];
        }
        return null;
    }

    public MailItemInfo GetBagMailByIndex(int index)
    {
        if (bagMails.Count > 0 && index >= 0 && index < bagMails.Count)
        {
            return bagMails[index];
        }
        return null;
    }

    public MailItemInfo GetDelliveryMailByIndex(int index)
    {
        if (deliveryMails.Count > 0 && index >= 0 && index < deliveryMails.Count)
        {
            return deliveryMails[index];
        }
        return null;
    }

    public MailItemInfo GetVillageMailByIndex(int index)
    {
        if (villageMails.Count > 0 && index >= 0 && index < villageMails.Count)
        {
            return villageMails[index];
        }
        return null;
    }

    public MailItemInfo GetMailByID(int id)
    {
        foreach (MailItemInfo mailItem in mailItems)
        {
            if (mailItem.MailID == id) return mailItem;
        }
        return null;
    }

    public void DeleteMarkeringMails()
    {
        for (int i = mailItems.Count; i > 0; i--)
        {
            MailItemInfo mi = mailItems[i - 1];
            if ((mi.DeliveryHouseID / 100000) == 4)
            {
                mailItems.RemoveAt(i - 1);
            }
        }
    }

    private void SelectTotalMails()
    {
        totalMails.Clear();
        foreach (MailItemInfo mailItem in mailItems)
        {
            if (mailItem.DeliveryHouseID == 0) totalMails.Add(mailItem);
        }
    }

    private void SelectBagMails()
    {
        bagMails.Clear();
        foreach (MailItemInfo mailItem in mailItems)
        {
            if (mailItem.DeliveryHouseID == 200000) bagMails.Add(mailItem);
        }
    }

    private void SelectDeliveryMails()
    {
        deliveryMails.Clear();
        foreach(MailItemInfo mailItem in mailItems)
        {
            if (mailItem.DeliveryHouseID / 100000 == 1) deliveryMails.Add(mailItem);
        }
    }

    private void SelectVillageMails(int villageID)
    {
        villageMails.Clear();
        int cmpValue = 300000 + villageID;
        foreach (MailItemInfo mailItem in mailItems)
        {
            if (mailItem.DeliveryHouseID == cmpValue) villageMails.Add(mailItem);
        }
    }

    public void AddMail(MailItemInfo mail)
    {
        mailItems.Add(mail);
    }

    public void RemoveMail(MailItemInfo mail)
    {
        mailItems.Remove(mail);
    }

    public void UpdateAdresses(RegionsInfo reg)
    {
        foreach(MailItemInfo mail in mailItems)
        {
            mail.SetAdress(reg.GetHouseAdress(mail.HouseID, mail.ModeAdress));
        }
    }

    public string ToCsvString(char sep = '=')
    {
        StringBuilder sb = new StringBuilder($"{nextID}{sep}");
        foreach (MailItemInfo mailItem in mailItems)
        {
            sb.Append($"{mailItem.ToCsvString()}{sep}");
        }
        return sb.ToString();
    }
}
