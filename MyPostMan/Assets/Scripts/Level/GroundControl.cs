using UnityEngine;

public class GroundControl : MonoBehaviour
{
    [SerializeField] private int mode = 0;
    [SerializeField] private GameObject ground;
    [SerializeField] private GameObject water;
    [SerializeField] private GameObject snow;
    [SerializeField] private Material dirtMat;

    private Material baseMat;
    private MeshRenderer groundMR = null;

    private void Awake()
    {
        groundMR = ground.GetComponent<MeshRenderer>();
        baseMat = groundMR.materials[0];
        snow.SetActive(false);        
        if (water != null) water.SetActive(false);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {                     
    }

    public void SetSnow(bool val = true)
    {
        snow.SetActive(val);
    }

    public void SetDirt(bool val = true)
    {
        if (val) groundMR.materials = new Material[] { dirtMat };
        else groundMR.materials = new Material[] { baseMat };
    }

    public void SetWater(bool val = true)
    {
        if (mode == 2) water.SetActive(val);
    }
}
