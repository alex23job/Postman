using System;
using System.Collections.Generic;
using System.Text;

[Serializable]
public class RegionsInfo
{
    public static string[] StoreNames = { "Сельпо", "Продмаг", "Продукты", "Продторг", "Апельсин", "Уголок", "Авоська" };
    public static string[] VillageNames = { "Дятьково", "Весна", "Коньково", "Жёлтая горка", "Берёзовка", "Сенной", "Малая пустошь" };
    public static string[] RoofColors = { "белый", "розовый", "жёлтый", "голубой", "красный", "зелёный", "синий", "сиреневый", "коричневый" };
    public static string[] WallColors = { "дерево", "бордовый", "жёлтый", "серый", "бежевый", "коричневый", "оранжевый" };
    public static string[] FenceColors = { "деревянный", "жёлтый", "розовый", "светлозелёный", "голубой", "сиреневый", "светлокоричневый" };
    public static List<Village> villages = new List<Village>();

    public static string GenerateRegion()
    {
        villages.Clear();
        for (int i = 0; i < 7; i++) villages.Add(Village.GenerateVillage(i));
        return ToCsvString();
    }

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

    public static string GetRoofColor(int n)
    {
        if (n >= 0 && n < RoofColors.Length) return RoofColors[n];
        return "серый";
    }

    public static string GetFenceColor(int n)
    {
        if (n > 0 && n < FenceColors.Length) return $"{FenceColors[n]} металлический забор, ";
        return $"{FenceColors[0]} забор, ";
    }

    public static string GetWallColor(int n)
    {
        if (n > 0 && n < WallColors.Length) return $"материал стен - {WallColors[n]} кирпич, ";
        return $"материал стен - {WallColors[0]}, ";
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
        foreach (Village village in villages) sb.Append($"{village.ToCsvString()}{sep}");
        return sb.ToString();
    }

    public string ToCsvStringCurrentRegion(char sep = '#')
    {
        StringBuilder sb = new StringBuilder();
        foreach (Village village in villages) sb.Append($"{village.ToCsvString()}{sep}");
        return sb.ToString();
    }

    public Village GetVillageInfo(int num)
    {
        if (num >= 0 && num < villages.Count) return villages[num];
        return null;
    }

    public string GetHouseAdress(int hid, int mode)
    {
        int numVil = (hid / 1000) % 10;
        foreach(Village vil in villages)
        {
            if (vil.NumVillage == numVil)
            {
                return vil.GetHouseAdress(hid, mode);
            }
        }
        return "";
    }

    public int GetRndHouseIDFromVillage(int numberVillage = -1)
    {
        Random rnd = new Random();
        int numVillage = rnd.Next(villages.Count);
        if (numberVillage != -1) numVillage = numberVillage;
        if (villages.Count > 0 && numVillage >= 0 && numVillage < villages.Count)
        {
            return villages[numVillage].GetRandomHouseID();
        }
        return -1;
    }
}
