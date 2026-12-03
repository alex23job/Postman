using System;
using System.Text;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Village
{
    private int numVillageName = 0;
    private int numStoreName = 0;
    private int oldWeather = 0;
    private List<HouseInfo> houses = new List<HouseInfo>();

    public Village() { }
    public Village(string csv, char sep = '=')
    {
        string[] ar = csv.Split(sep, StringSplitOptions.RemoveEmptyEntries);
        if (ar.Length >= 3)
        {
            if (int.TryParse(ar[0], out int nv)) numVillageName = nv;
            if (int.TryParse(ar[1], out int ns)) numStoreName = ns;
            if (int.TryParse(ar[2], out int ow)) oldWeather = ow;
            houses.Clear();
            for (int i = 3; i < ar.Length; i++)
            {
                houses.Add(new HouseInfo(ar[i]));
            }
        }
    }

    public string StoreName {  get { return RegionsInfo.GetStoreName(numStoreName); } }
    public string VillageName { get { return RegionsInfo.GetVillageName(numVillageName); } }
    public int OldWeather { get { return oldWeather; } }

    //public void SetInfo(string nm_st, string nm_vil)
    //{
    //    villageName = nm_vil;
    //    storeName = nm_st;
    //}

    public void SetWeather(int wt)
    {
        oldWeather = wt;
    }

    public string ToCsvString(char sep='=')
    {
        StringBuilder sb = new StringBuilder($"{numVillageName}{sep}{numStoreName}{sep}{oldWeather}{sep}");
        foreach (HouseInfo hi in houses) sb.Append($"{hi.ToCsvString()}{sep}");
        return sb.ToString();
    }
}
