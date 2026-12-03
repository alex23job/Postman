using System;

[Serializable]
public class HouseInfo
{
    private int id = 0;
    private int countWindows = 0;
    private int numRoofColor = 0;
    private int numFence = 0;
    private int paramGateDoorWalls = 0;


    /// <summary>
    /// Ќомер позиции дома из списка возможных позиций
    /// </summary>
    public int ID { get { return id; } }
    public int CountWindows { get { return countWindows; } }
    public int NumRoofColor {  get { return numRoofColor; } }
    public int NumFence { get { return numFence; } }
    public int ParamGateDoorWalls { get { return paramGateDoorWalls; } }

    public HouseInfo() { }
    public HouseInfo(string csv, char sep = '%') 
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

    public string ToCsvString(char sep = '%')
    {
        return $"{countWindows}{sep}{numRoofColor}{sep}{numFence}{sep}{paramGateDoorWalls}{sep}{id}{sep}";
    }
}
