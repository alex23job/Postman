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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {        
        groundMR = ground.GetComponent<MeshRenderer>();
        baseMat = groundMR.materials[0];
        snow.SetActive(false);        
        if (water != null) water.SetActive(false);
    }

    public void SetSnow()
    {
        snow.SetActive(true);
    }

    public void SetDirt()
    {
        groundMR.materials = new Material[] { dirtMat };
    }

    public void SetWater()
    {
        if (mode == 2) water.SetActive(true);
    }
}
