using UnityEngine;

public class HouseControl : MonoBehaviour
{
    [SerializeField] private GameObject[] windows;
    [SerializeField] private GameObject[] fences;
    [SerializeField] private GameObject[] doors;
    [SerializeField] private GameObject[] bedLinens;
    [SerializeField] private GameObject[] snowRoofs;
    [SerializeField] private GameObject baseSnow;

    [SerializeField] private GameObject wall;
    [SerializeField] private GameObject roof;
    [SerializeField] private Material[] roofMats;
    [SerializeField] private Material[] wallMats;
    [SerializeField] private Material fenceMaterial;

    [SerializeField] private PostBoxControl postBoxControl;
    [SerializeField] private SuportControl suportControl;

    private HouseInfo houseInfo;
    private MeshRenderer fenceMR = null;
    private MeshRenderer roofMR = null;
    private MeshRenderer wallMR = null;

    public int HouseID { get { return houseInfo.ID; } } 
    public string Adress { get { return houseInfo.Adress; } }

    private void Awake()
    {
        roofMR = roof.GetComponent<MeshRenderer>();
        wallMR = wall.GetComponent<MeshRenderer>();
        SetSnow(0);
        SetCurrentBedLinen(0);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    public void SetSnow(int numSnow)
    {
        //print($"HC   SetSnow   numSnow={numSnow}");
        snowRoofs[0].SetActive(numSnow == 1);
        snowRoofs[1].SetActive(numSnow == 2);
        baseSnow.SetActive(numSnow > 0);
    }

    public void SetHouseInfo(HouseInfo info, int modeSnow = 0, int modeBedLinen = 0)
    {
        houseInfo = info;
        SetSnow(modeSnow);
        //print($"HC  modeSnow={modeSnow}   modeBedLinen={modeBedLinen}");
        BuildHouse();
    }

    public void BuildHouse()
    {
        int i, num;
        for (i = 0; i < windows.Length; i++)
        {
            windows[i].SetActive(false);
        }
        num = houseInfo.CountWindows % 10;  //  back windows
        if (num > 0) windows[num - 1].SetActive(true);
        num = (houseInfo.CountWindows / 10) % 10;   //  left windows
        if (num > 0) windows[num + 1].SetActive(true);
        num = (houseInfo.CountWindows / 100) % 10;   //  right windows
        if (num > 0) windows[num + 3].SetActive(true);

        if ((houseInfo.NumFence % 10) == 0)
        {
            fences[0].SetActive(true);
            fenceMR = fences[0].GetComponent<MeshRenderer>();
        }
        else fences[0].SetActive(false);
        if ((houseInfo.NumFence % 10) == 1)
        {
            fences[1].SetActive(true);
            fenceMR = fences[1].GetComponent<MeshRenderer>();
        }
        else fences[1].SetActive(false);
        num = (houseInfo.NumFence / 10) % 10;
        if (num > 0) SetFenceMaterial(num);

        doors[0].SetActive(((houseInfo.ParamGateDoorWalls / 10) % 10) == 0);
        doors[1].SetActive(((houseInfo.ParamGateDoorWalls / 10) % 10) == 1);
        postBoxControl.SetNumberBox((houseInfo.ParamGateDoorWalls / 100) % 10);

        int expLevel = GameManager.Instance.currentPlayer.skils.GetExpLevel(GameManager.Instance.currentPlayer.totalScore);

        if (expLevel < 4)
        {
            roofMR.materials = new Material[] { roofMats[houseInfo.NumRoofColor + 2] };

            num = houseInfo.ParamGateDoorWalls % 10;
            if (num > 0) wallMR.materials = new Material[] { wallMats[num - 1] };
        }
        else
        {
            if (GameManager.Instance.currentPlayer.skils.CheckLernRoofColor(houseInfo.NumRoofColor))
            {
                roofMR.materials = new Material[] { roofMats[houseInfo.NumRoofColor + 2] };
            }
            else
            {
                roofMR.materials = new Material[] { roofMats[houseInfo.NumRoofColor > 3 ? 1 : 0] };
            }

            num = houseInfo.ParamGateDoorWalls % 10;
            if (num > 0)
            {
                if (GameManager.Instance.currentPlayer.skils.CheckLernWallMats(num))
                {
                    wallMR.materials = new Material[] { wallMats[num - 1] };
                }
                else wallMR.materials = new Material[] { wallMats[2] }; //  серый кирпич
            }
        }
    }

    public void SetCurrentBedLinen(int num)
    {
        for (int i = 0; i < bedLinens.Length; i++)
        {
            bedLinens[i].SetActive((i + 1) == num);
        }
    }

    public void SetFenceMaterial(int numCol)
    {
        Color col = Color.white;
        switch(numCol)
        {
            case 1:
                col = Color.yellow;
                break;
            case 2:
                col = Color.red;
                break;
            case 3:
                col = Color.green;
                break;
            case 4:
                col = Color.blue;
                break;
            case 5:
                col = Color.magenta;
                break;
            case 6:
                col = Color.brown;
                break;
        }
        var block = new MaterialPropertyBlock();
        fenceMR.materials = new Material[] { fenceMaterial };
        fenceMR.GetPropertyBlock(block);
        block.SetColor("_FenceColor", col); // "_FenceColor" Ч им€ твоего параметра в шейдере (не Ђцветї Ч как в материале называешь Ч 1 строка)
        fenceMR.SetPropertyBlock(block);
    }
}
