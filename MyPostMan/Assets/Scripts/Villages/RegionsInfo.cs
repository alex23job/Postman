using System;
using System.Collections.Generic;
using System.Text;

[Serializable]
public class RegionsInfo
{
    public static string[] StoreNames = { "Сельпо", "Продмаг", "Продукты", "Продторг", "Апельсин", "Уголок", "Авоська" };
    public static string[] VillageNames = { "Дятьково", "Весна", "Коньково", "Жёлтая горка", "Берёзовка", "Сенной", "Малая пустошь" };
    public static List<Village> villages = new List<Village>();

    public static string GetStoreName(int num)
    {
        if (num >= 0 && num < StoreNames.Length) return StoreNames[num];
        return "МАГАЗИН";
    }

    public static string GetVillageName(int num)
    {
        if (num >= 0 && num < VillageNames.Length) return VillageNames[num];
        return "Деревня";
    }

    public RegionsInfo() { }
    public RegionsInfo(string csv, char sep = '#')
    {
        string[] ar = csv.Split(sep, StringSplitOptions.RemoveEmptyEntries);
        villages.Clear();
        foreach (string s in ar) villages.Add(new Village(s));
    }

    public static string ToCsvString(char sep = '#')
    {
        StringBuilder sb = new StringBuilder();
        foreach (Village village in villages) sb.Append($"{village.ToString()}{sep}");
        return sb.ToString();
    }
}
