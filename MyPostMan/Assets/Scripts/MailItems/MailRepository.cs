using System;
using System.Collections.Generic;
using System.Text;

[Serializable]
public class MailRepository
{
    private List<MailItemInfo> mailItems = new List<MailItemInfo>();

    public int CountMails {  get { return mailItems.Count; } }

    public MailRepository() { }
    public MailRepository(string csv, char sep = '=')
    {
        string[] ar = csv.Split(sep, StringSplitOptions.RemoveEmptyEntries);
        mailItems.Clear();
        foreach(string s in ar)
        {
            mailItems.Add(new MailItemInfo(s, '$'));
        }
    }

    public void GenerateNewMails(int count, int maxAdrMode, int maxTypeMails)
    {
        int i, curMode, curType;
        Random rnd = new Random();
        for (i = 0; i < count; i++)
        {
            curMode = rnd.Next(maxAdrMode);
            curType = rnd.Next(maxTypeMails);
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
        StringBuilder sb = new StringBuilder();
        foreach (MailItemInfo mailItem in mailItems)
        {
            sb.Append($"{mailItem.ToCsvString()}{sep}");
        }
        return sb.ToString();
    }
}
