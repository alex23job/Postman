using System;
using System.Text;
using UnityEngine;

[Serializable]
public class MailItemInfo
{
    private int itemID;
    private int houseID;
    private int typeMail;
    private string adress;
    private int maxExp = 50;
    private int maxDeliveryCounts = 5;
    private int deliveryCount = 0;

    public MailItemInfo() { }
    public MailItemInfo(string csv, char sep = '$')
    {
        string[] ar = csv.Split(sep, StringSplitOptions.RemoveEmptyEntries);
        if (ar.Length >= 4)
        {
            if (int.TryParse(ar[0], out int id)) { this.itemID = id; }
            if (int.TryParse(ar[1], out int hid)) { this.houseID = hid; }
            if (int.TryParse(ar[2], out int tm))
            {
                this.typeMail = tm;
                InitParam();
            }
            if (int.TryParse(ar[3], out int dc)) { this.deliveryCount = dc; }
        }
    }
    public MailItemInfo(int typeItem, int id, string adr, int hid)
    {
        typeMail = typeItem;
        houseID = hid;
        itemID = id;
        adress = adr;
        InitParam();
    }

    private void InitParam()
    {
        if (typeMail == 0)
        {   //  письмо
            maxDeliveryCounts = 5;
            maxExp = 50;
        }
        if (typeMail == 1)
        {   //  посылка
            maxDeliveryCounts = 3;
            maxExp = 60;
        }
        if (typeMail == 2)
        {   //  телеграмма
            maxDeliveryCounts = 2;
            maxExp = 40;
        }
        if (typeMail == 3)
        {   //  письмо срочное
            maxDeliveryCounts = 3;
            maxExp = 75;
        }
        if (typeMail == 4)
        {   //  посылка срочная
            maxDeliveryCounts = 2;
            maxExp = 100;
        }
        if (typeMail == 5)
        {   //  телеграмма срочная
            maxDeliveryCounts = 1;
            maxExp = 80;
        }
    }

    public void SetAdress(string adr)
    {
        adress = adr;
    }

    public int GetExp()
    {
        return (maxExp / maxDeliveryCounts) * (maxDeliveryCounts - deliveryCount);
    }

    public void DeliveryAdd()
    {
        deliveryCount++;
    }

    public string ToCsvString(char sep = '$')
    {
        StringBuilder sb = new StringBuilder($"{itemID}{sep}{houseID}{sep}");
        sb.Append($"{typeMail}{sep}{deliveryCount}{sep}");
        return sb.ToString();
    }
}
