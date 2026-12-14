using UnityEngine;
using UnityEngine.Rendering;

public class PlayerSkils
{
    private int maxModeAdress = 1;
    private int maxTypeMails = 1;
    private int prcSpeed = 100;
    private int maxColor = 0;
    private int maxWallMat = 17;
    private int bagSlots = 3;
    private int cloth = 22;

    /// <summary>
    /// Шкала набираемого опыта для 1 - 20
    /// </summary>
    private int[] ScaleExp = { 0, 100, 200, 300, 500, 800, 1200, 1800, 2500, 3000, 3500, 4000, 5000, 6000, 7000, 8000, 9000, 10000, 11000, 12000, 14000};

    /// <summary>
    /// цифры [1][2][3][4][5] - 1 - шуба, 2 - валенки, 3 - сапоги, 4 - ботинки, 5 - фуражка => 0 - нет, 1 - есть, 2 - надето
    /// </summary>
    public int Cloth { get { return cloth; } }

    /// <summary>
    /// 0 - все поля открыты, 1 - название деревни не полностью, 2 - название деревни скрыто, цвет крыши в серых тонах
    /// </summary>
    public int MaxModeAdress { get => maxModeAdress; }

    /// <summary>
    /// 1 - письма, 2 - +посылки, 3 - +телеграммы, 4 - +срочные письма, 5 - +срочные посылки, 6 - +срочные телеграммы
    /// </summary>
    public int MaxTypeMails { get => maxTypeMails; }

    /// <summary>
    /// 100 - 150 % для множителя скорости с шагом 5
    /// </summary>
    public int PrcSpeed { get => prcSpeed; }

    /// <summary>
    /// изученные цвета крыш: 0 - 9 => ни одного - все : 0 - 3 бит - кол-во цветов, 4 - 12 бит - значения изученных цветов в 1 
    /// </summary>
    public int MaxColor { get => maxColor; }

    /// <summary>
    /// изученные материалы стен: 1 - 7 => один (дерево) - все (дерево + кирпичи разных цветов)
    /// </summary>
    public int MaxWallMat { get => maxWallMat; }

    /// <summary>
    /// Максимальное число писем и телеграмм в сумке
    /// </summary>
    public int BagSlots { get => bagSlots; }

    public PlayerSkils() { }
    public PlayerSkils(string csv, char sep = '#')
    {
        string[] ar = csv.Split(sep, System.StringSplitOptions.RemoveEmptyEntries);
        if (ar.Length >= 7)
        {
            if (int.TryParse(ar[0], out int ma)) { maxModeAdress = ma; } else { maxModeAdress = 1; }
            if (int.TryParse(ar[1], out int tm)) { maxTypeMails = tm; } else { maxTypeMails = 1; }
            if (int.TryParse(ar[2], out int ps)) { prcSpeed = ps; } else { prcSpeed = 100; }
            if (int.TryParse(ar[3], out int mc)) { maxColor = mc; } else { maxColor = 0; }
            if (int.TryParse(ar[4], out int mw)) { maxWallMat = mw; } else { maxWallMat = 17; }
            if (int.TryParse(ar[5], out int cl)) { cloth = cl; } else { cloth = 22; }
            if (int.TryParse(ar[6], out int bs)) { bagSlots = bs; } else { bagSlots = 3; }
        }
        else
        {
            maxModeAdress = 1;
            maxTypeMails = 1;
            prcSpeed = 100;
            maxColor = 0;
            maxWallMat = 17;
            bagSlots = 3;
            cloth = 22;
        }
    }

    public void AddModeAdress()
    {
        maxModeAdress++;
        if (maxModeAdress > 3) maxModeAdress = 3;
    }

    public void AddTypeMails()
    {
        maxTypeMails++;
        if (maxTypeMails > 6) maxTypeMails = 6;
    }

    public void AddSpeedMult()
    {
        prcSpeed += 5;
        if (prcSpeed > 150) prcSpeed = 150;
    }

    public void AddRoofColor(int numColor)
    {
        int countColor = maxColor & 0xf;
        int lernColor = maxColor & 0xfffff0;
        countColor++;
        if (countColor > 9) countColor = 9;
        lernColor |= 1 << (numColor + 4);

        maxColor = lernColor + countColor;
        // Debug.Log($"maxColor={maxColor}({maxColor:X08})   count={countColor}  lern={lernColor}({lernColor:X08})");
    }

    public bool CheckLernRoofColor(int numColor)
    {
        int countColor = maxColor & 0xf;
        int lernColor = maxColor & 0xfffff0;
        if (countColor > 0)
        {
            if ((lernColor & (1 << (numColor + 4))) > 0) return true;
        }
        return false;
    }

    public void AddWallMats(int numColor)
    {
        int countColor = maxWallMat & 0xf;
        int lernColor = maxWallMat & 0xfffff0;
        countColor++;
        if (countColor > 7) countColor = 7;
        lernColor |= 1 << (numColor + 4);

        maxWallMat = lernColor + countColor;
        Debug.Log($"maxWallMat={maxWallMat}({maxWallMat:X08})   count={countColor}  lern={lernColor}({lernColor:X08})");
        //maxWallMat++;
        //if (maxWallMat > 7) maxWallMat = 7;
    }

    public bool CheckLernWallMats(int numColor)
    {
        int countColor = maxWallMat & 0xf;
        int lernColor = maxWallMat & 0xfffff0;
        if (countColor > 0)
        {
            if ((lernColor & (1 << (numColor + 4))) > 0) return true;
        }
        return false;
    }

    public void AddBagSlots()
    {
        bagSlots++;
        if (bagSlots > 6) bagSlots = 6;
    }

    /// <summary>
    /// Получение предметов одежды
    /// </summary>
    /// <param name="num">1 - сапоги, 2 - валенки, 3 - шуба</param>
    public void LernCloth(int num)
    {
        int nc = 0;
        switch(num)
        {
            case 1:
                nc = (cloth / 100) % 10;
                if (nc == 0) cloth += 100;
                break;
            case 2:
                nc = (cloth / 1000) % 10;
                if (nc == 0) cloth += 1000;
                break;
            case 3:
                nc = (cloth / 10000) % 10;
                if (nc == 0) cloth += 10000;
                break;
        }
    }

    /// <summary>
    /// Надеть или снять предмет одежды, если он есть
    /// </summary>
    /// <param name="num">0 - ботинки, 1 - сапоги, 2 - валенки, 3 - шуба, 4 - фуражка</param>
    /// <param name="val">true - надеть, false - снять</param>
    public void ChangeCloth(int num, bool val)
    {
        int nc = 0;
        switch (num)
        {
            case 0: //  ботинки
                nc = (cloth / 10) % 10;
                cloth = (cloth / 100) * 100 + (val ? 20 : 10) + cloth % 10;
                break;
            case 1: //  сапоги
                nc = (cloth / 100) % 10;
                if (nc > 0) cloth = (cloth / 1000) * 1000 + (val ? 200 : 100) + cloth % 100;
                break;
            case 2: //  валенки
                nc = (cloth / 1000) % 10;
                if (nc > 0) cloth = (cloth / 10000) * 10000 + (val ? 2000 : 1000) + cloth % 1000;
                break;
            case 3: //  шуба
                nc = (cloth / 10000) % 10;
                if (nc > 0) cloth = (cloth / 100000) * 100000 + (val ? 20000 : 10000) + cloth % 10000;
                break;
            case 4: //  фуражка
                cloth = (cloth / 10) * 10 + (val ? 2 : 1);
                break;
        }
    }

    /// <summary>
    /// Надеть или снять предмет одежды, если он есть
    /// </summary>
    /// <param name="num">0 - ботинки, 1 - сапоги, 2 - валенки, 3 - шуба, 4 - фуражка</param>
    /// <returns>0 - нету, 1 - есть и можно надеть, 2 - надето</returns>
    public int GetClothesStatus(int num)
    {
        int nc = 0;
        switch (num)
        {
            case 0: //  ботинки
                nc = (cloth / 10) % 10;
                break;
            case 1: //  сапоги
                nc = (cloth / 100) % 10;
                break;
            case 2: //  валенки
                nc = (cloth / 1000) % 10;
                break;
            case 3: //  шуба
                nc = (cloth / 10000) % 10;
                break;
            case 4: //  фуражка
                nc = cloth % 10;
                break;
        }
        return nc;
    }

    /// <summary>
    /// Получить множитель скорости
    /// </summary>
    /// <param name="postBox">true - несёт посылку, false - без посылки</param>
    /// <returns>множитель к скорости - максимально может быть хуже на 25 пунктов</returns>
    public float GetSpeedMult(bool postBox)
    {
        int res = prcSpeed;
        int nc = (cloth / 100) % 10;
        if (nc == 2) res -= 5;  //  сапоги надеты
        nc = (cloth / 1000) % 10;
        if (nc == 2) res -= 10; //  валенки надеты
        nc = (cloth / 10000) % 10;
        if (nc == 2) res -= 5;  //  шуба надета
        if (postBox) res -= 10; //  несёт посылку
        return res / 100f;  //  0.75 - 1.5
    }

    /// <summary>
    /// Проверка изученности конкретного навыка
    /// </summary>
    /// <param name="numSkils"></param>
    /// <returns></returns>
    public bool CheckMaximumSkils(int numSkils)
    {
        switch(numSkils)
        {
            case 0: return (prcSpeed < 150);
            case 1: return (bagSlots < 6);
            case 2: return ((maxColor & 0xf) < 9);
            case 3: return ((maxWallMat & 0xf) < 7);
        }
        return false;
    }

    /// <summary>
    /// Проверка повышения уровня
    /// </summary>
    /// <param name="dayExp">опыт сегодня</param>
    /// <param name="totalExp">опыт весь</param>
    /// <returns>полученные очки навыков</returns>
    public int CheckLevelUp(int dayExp, int totalExp)
    {
        int i, oldLev = 0, upLev = 0;
        for (i = 0; i < ScaleExp.Length; i++)
        {
            if (totalExp >= ScaleExp[i]) oldLev = i;
            if (totalExp + dayExp >= ScaleExp[i]) upLev = i;
        }
        return upLev - oldLev;
    }

    public int GetExpLevel(int exp)
    {
        int i, maxLvl = 0;
        for (i = 0; i < ScaleExp.Length; i++)
        {
            if (exp >= ScaleExp[i] && i > maxLvl) maxLvl = i;
        }
        return maxLvl + 1;
    }

    public string ToCsvString(char sep = '#')
    {
        return $"{maxModeAdress}{sep}{maxTypeMails}{sep}{prcSpeed}{sep}{maxColor}{sep}{maxWallMat}{sep}{cloth}{sep}{bagSlots}{sep}";
    }

    public override string ToString()
    {
        return $"PlayerSkils : maxModeAdress={maxModeAdress}  maxTypeMails={maxTypeMails}  prcSpeed={prcSpeed}  maxColor={maxColor:X06}  maxWallMat={maxWallMat:X06}  bagSlots={bagSlots}  cloth={cloth}";
    }
}
