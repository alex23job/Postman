using System;
using System.Collections.Generic;
using UnityEngine;

public class VillageControl : MonoBehaviour
{
    [SerializeField] private GameObject[] housePrefabs;
    [SerializeField] private GameObject[] groundPrefabs;

    private List<Vector3> posForHouses = new List<Vector3>();
    private List<Vector3> posForGrounds = new List<Vector3>();
    private Village villageInfo;

    private List<GameObject> houseList = new List<GameObject>();
    private List<GameObject> groundList = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int i, x, z;
        for (i = 0; i < 18; i++)
        {
            x = i % 6;
            if (x > 2) x++;
            z = i / 6;
            posForHouses.Add(new Vector3(-24f + 8f * x, 0f, (z > 0) ? (8f + 8f * z) : 0f));
        }
        //  88 = 8 x 11
        for(i = 0; i < 88; i++)
        {
            x = i % 11;
            z = i / 11;
            posForGrounds.Add(new Vector3(-40f + 8f * x, 0f, -16f + 8f * z)); 
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetVillageInfo(Village vil)
    {
        int i;
        villageInfo = vil;
        HouseInfo houseInfo = null;
        if (houseList.Count > 0) ClearHouseList();
        Quaternion houseRotation = Quaternion.identity;
        for (i = 0; i < villageInfo.CountHouse; i++)
        {
            houseInfo = villageInfo.GetHouseInfo(i);
            if (houseInfo != null)
            {
                if (houseInfo.NumPrefab < housePrefabs.Length)
                {
                    if ((houseInfo.NumPosition / 6) == 1) houseRotation = Quaternion.Euler(new Vector3(0, 180f, 0));
                    else houseRotation = Quaternion.identity;
                    GameObject go = Instantiate(housePrefabs[houseInfo.NumPrefab], posForHouses[houseInfo.NumPosition], houseRotation);
                    HouseControl hc = go.GetComponent<HouseControl>();
                    if (hc != null)
                    {
                        hc.SetHouseInfo(houseInfo);
                    }
                    houseList.Add(go);
                }
            }
        }
    }

    private void ClearHouseList()
    {
        for (int i = houseList.Count; i > 0; i--)
        {
            //print($"count = {houseList.Count}     i = {i}   i-1 = {i - 1}");
            GameObject go = houseList[i - 1];
            houseList.RemoveAt(i - 1);
            Destroy(go);
        }
    }
}
