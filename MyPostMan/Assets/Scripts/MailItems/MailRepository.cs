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

    public void GenerateNewMails(int count, int maxAdrMode, int maxTypeMails, RegionsInfo reg)
    {
        int i, curMode, curType, houseID;
        Random rnd = new Random();
        for (i = 0; i < count; i++)
        {
            curMode = rnd.Next(maxAdrMode);
            curType = rnd.Next(maxTypeMails);
            houseID = reg.GetRndHouseIDFromVillage();
            AddMail(new MailItemInfo(curType, nextID++, "", houseID, curMode));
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
