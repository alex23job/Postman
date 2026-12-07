using System;

[Serializable]
public class HouseInfo
{
    public static HouseInfo GenerateHouse(int hid)
    {
        Random rnd = new Random();
        HouseInfo info = new HouseInfo();
        info.id = hid;
        info.countWindows = 100 * (rnd.Next(3)) + 10 * (rnd.Next(3)) + (rnd.Next(3));
        if (info.countWindows == 0)
        {
            info.countWindows = (rnd.Next(2) == 0) ? 220 : 1;
        }
        info.numRoofColor = rnd.Next(9);
        info.numFence = 10 * rnd.Next(7) + rnd.Next(2);
        info.paramGateDoorWalls = 100 * rnd.Next(3) + 10 * rnd.Next(2) + rnd.Next(7);
        return info;
    }

    private int id = 0; //  [1][2][3] => 1 - village, 2 - house position, 3 - house prefab
    private int countWindows = 0;   //  [1][2][3] => 1 - windows rights, 2 - windows left, 3 - windows back 
    private int numRoofColor = 0;   //  number roof material
    private int numFence = 0;   //  [1][2] => 1 - color, 2 - type fence
    private int paramGateDoorWalls = 0; //  [1][2][3] => 1 - type msgBox, 2 - type door, 3 - number wall material


    /// <summary>
    /// Тысячи - номер деревни,
    /// Сотни и десятки - Номер позиции дома из списка возможных позиций,
    /// Единицы - номер префаба дома (0 - средний, 1 - маленький, 2 - большой)
    /// </summary>
    public int ID { get { return id; } }
    public int NumPrefab { get { return id % 10; } }

    public int NumPosition { get { return (id / 10) % 100; } }
    public int CountWindows { get { return countWindows; } }
    public int NumRoofColor {  get { return numRoofColor; } }
    public int NumFence { get { return numFence; } }
    public int ParamGateDoorWalls { get { return paramGateDoorWalls; } }

    public HouseInfo() { }
    public HouseInfo(string csv, char sep = '$') 
    {
        string[] ar = csv.Split(sep, StringSplitOptions.RemoveEmptyEntries);
        if (ar.Length >= 5)
        {
            if (int.TryParse(ar[0], out int cnt)) { this.countWindows = cnt; }
            if (int.TryParse(ar[1], out int nrc)) { this.numRoofColor = nrc; }
            if (int.TryParse(ar[2], out int nf)) { this.numFence = nf; }
            if (int.TryParse(ar[3], out int pgdw)) { this.paramGateDoorWalls = pgdw; }
            if (int.TryParse(ar[4], out int ind)) { this.id = ind; }
        }
    }

    public HouseInfo(int ind, int countWindows, int numRoofColor, int numFence, int paramGateDoorWalls)
    {
        this.id = ind;
        this.countWindows = countWindows;
        this.numRoofColor = numRoofColor;
        this.numFence = numFence;
        this.paramGateDoorWalls = paramGateDoorWalls;
    }

    public string ToCsvString(char sep = '$')
    {
        return $"{countWindows}{sep}{numRoofColor}{sep}{numFence}{sep}{paramGateDoorWalls}{sep}{id}{sep}";
    }
}
