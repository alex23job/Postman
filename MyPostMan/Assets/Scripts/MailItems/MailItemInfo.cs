using System;
using System.Text;

[Serializable]
public class MailItemInfo
{
    private int itemID;
    private int houseID;
    private int typeMail;
    private int modeAdress;
    private string adress;
    private int maxExp = 50;
    private int maxDeliveryCounts = 5;
    private int deliveryCount = 0;
    private int deliveryHouseID = 0;

    public int MailID { get { return itemID; } }
    public int ModeAdress { get { return modeAdress; } }
    public int HouseID { get { return houseID; } }
    public int TypeMail { get { return typeMail; } }
    public int DeliveryCount { get { return deliveryCount; } }
    public int MaxDeliveryCount { get { return maxDeliveryCounts; } }
    public int DeliveryHouseID { get { return deliveryHouseID; } }
    public string Adress { get { return adress; } }

    public MailItemInfo() { }
    public MailItemInfo(string csv, char sep = '$')
    {
        string[] ar = csv.Split(sep, StringSplitOptions.RemoveEmptyEntries);
        if (ar.Length >= 6)
        {
            if (int.TryParse(ar[0], out int id)) { this.itemID = id; }
            if (int.TryParse(ar[1], out int hid)) { this.houseID = hid; }
            if (int.TryParse(ar[2], out int tm))
            {
                this.typeMail = tm;
                InitParam();
            }
            if (int.TryParse(ar[3], out int dc)) { this.deliveryCount = dc; }
            if (int.TryParse(ar[4], out int ma)) { this.modeAdress = ma; }
            if (int.TryParse(ar[5], out int da)) { this.deliveryHouseID = da; }
        }
    }
    public MailItemInfo(int typeItem, int id, string adr, int hid, int modeAdr = 0)
    {
        typeMail = typeItem;
        houseID = hid;
        itemID = id;
        adress = adr;
        modeAdress = modeAdr;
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

    public void SetAdress(string adr, int modeAdr = 0)
    {
        adress = adr;
        modeAdress = modeAdr;
    }

    public int GetExp()
    {
        return (maxExp / maxDeliveryCounts) * (maxDeliveryCounts - deliveryCount);
    }

    public void DeliveryAdd()
    {
        deliveryCount++;
    }

    public bool CheckPoint()
    {
        return deliveryCount == maxDeliveryCounts; 
    }

    public void DeliveryMail(int hid)
    {
        if (hid == -1) deliveryHouseID = 0;
        else deliveryHouseID = 100000 + hid;
    }

    public bool CheckDelivery()
    {
        if ((deliveryHouseID % 10000) == houseID)
        {   //  доставили правильно
            deliveryHouseID += 300000;  //  400000 + houseID
            return true;
        }
        return false;
    }

    /// <summary>
    /// Изменение статуса письма (хранится в deliveryHouseID) => 0 - в машине (во всей почте)
    /// 100000 + houseID - отправление доставлено в дом, 200000 - отправление в сумке, 300000 + villageID - отправление в почтовом отделении деревни
    /// </summary>
    /// <param name="status">0 - в машину (во всю почту), 2 - в сумку, 3 - в отделение деревни, 4 - удаление</param>
    public void ChangeMailStatus(int status, int villageID = -1)
    {
        switch(status)
        {
            case 0:
                deliveryHouseID = 0;
                break;
            case 2:
                deliveryHouseID = 200000;
                break;
            case 3:
                if (villageID == -1) villageID = (deliveryHouseID / 1000) % 10;
                deliveryHouseID = 300000 + villageID;
                break;
            case 4:
                deliveryHouseID = 400000 + deliveryHouseID % 10000;
                break;
        }
    }

    public string ToCsvString(char sep = '$')
    {
        StringBuilder sb = new StringBuilder($"{itemID}{sep}{houseID}{sep}");
        sb.Append($"{typeMail}{sep}{deliveryCount}{sep}{modeAdress}{sep}{deliveryHouseID}{sep}");
        return sb.ToString();
    }
}
