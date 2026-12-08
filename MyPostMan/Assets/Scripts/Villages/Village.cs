using System;
using System.Text;
using System.Collections.Generic;

[Serializable]
public class Village
{
    public static Village GenerateVillage(int numVil)
    {
        Village village = new Village();
        int i, countHouse, numberHouse, rndHouse;
        List<int> nums = new List<int>();
        for (i = 0; i < 18; i++) nums.Add(i);
        Random rand = new Random();
        village.numStoreName = numVil;
        village.numVillageName = numVil;
        countHouse = rand.Next(7, 12);
        for (i = 0; i < countHouse; i++)
        {
            rndHouse = nums[rand.Next(nums.Count)];
            nums.Remove(rndHouse);
            numberHouse = 1000 * numVil + 10 * rndHouse + rand.Next(3);
            village.houses.Add(HouseInfo.GenerateHouse(numberHouse));
        }
        return village;
    }

    private int numVillageName = 0;
    private int numStoreName = 0;
    private int oldWeather = 0;
    private List<HouseInfo> houses = new List<HouseInfo>();

    public Village() { }
    public Village(string csv, char sep = '=')
    {
        int i;
        string[] ar = csv.Split(sep, StringSplitOptions.RemoveEmptyEntries);
        if (ar.Length >= 3)
        {
            if (int.TryParse(ar[0], out int nv)) numVillageName = nv;
            if (int.TryParse(ar[1], out int ns)) numStoreName = ns;
            if (int.TryParse(ar[2], out int ow)) oldWeather = ow;
            houses.Clear();
            for (i = 3; i < ar.Length; i++)
            {
                houses.Add(new HouseInfo(ar[i]));
            }
        }
    }

    public string StoreName {  get { return RegionsInfo.GetStoreName(numStoreName); } }
    public string VillageName { get { return RegionsInfo.GetVillageName(numVillageName); } }
    public int OldWeather { get { return oldWeather; } }
    public int CountHouse {  get { return houses.Count; } }
    public int NumVillage { get { return numVillageName; } }

    //public void SetInfo(string nm_st, string nm_vil)
    //{
    //    villageName = nm_vil;
    //    storeName = nm_st;
    //}

    public void SetWeather(int wt)
    {
        oldWeather = wt;
    }

    public HouseInfo GetHouseInfo(int num)
    {
        if (num >= 0 && num < houses.Count) return houses[num];
        return null;
    }

    public string GetHouseAdress(int hid, int mode)
    {
        foreach (HouseInfo house in houses)
        {
            if (house.ID == hid)
            {
                return house.GetAdress(mode);
            }
        }
        return "";
    }

    public int GetRandomHouseID()
    {
        Random rnd = new Random();
        int num = rnd.Next(0, houses.Count);
        return houses[num].ID;
    }

    public string ToCsvString(char sep='=')
    {
        StringBuilder sb = new StringBuilder($"{numVillageName}{sep}{numStoreName}{sep}{oldWeather}{sep}");
        foreach (HouseInfo hi in houses) sb.Append($"{hi.ToCsvString()}{sep}");
        return sb.ToString();
    }
}
