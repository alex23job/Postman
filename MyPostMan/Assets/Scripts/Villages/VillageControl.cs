using System;
using System.Collections.Generic;
using UnityEngine;

public class VillageControl : MonoBehaviour
{
    [SerializeField] private GameObject[] housePrefabs;
    [SerializeField] private GameObject[] groundPrefabs;
    [SerializeField] private StorePostControl storeControl;
 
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
        CreateBaseGround();
    }

    private void CreateBaseGround()
    {
        int i, x, z;
        for (i = 0; i < 88; i++)
        {
            x = i % 11;
            z = i / 11;
            if ((z == 0) || (z == 1) || (z == 3) || (z == 6) || (z == 7))
            {
                if (z == 3)
                {
                    if ((x == 0) || (x == 1) || (x == 4) || (x == 5) || (x == 6) || (x == 9) || (x == 10))
                    {
                        GameObject go = Instantiate(groundPrefabs[0], posForGrounds[i], Quaternion.identity);
                        groundList.Add(go);
                    }
                    if ((x == 2) || (x == 8))
                    {
                        GameObject go = Instantiate(groundPrefabs[1], posForGrounds[i], Quaternion.identity);
                        groundList.Add(go);
                    }
                    if ((x == 3) || (x == 7))
                    {
                        GameObject go = Instantiate(groundPrefabs[2], posForGrounds[i], Quaternion.identity);
                        groundList.Add(go);
                    }
                }
                else
                {
                    GameObject go = Instantiate(groundPrefabs[0], posForGrounds[i], Quaternion.identity);
                    groundList.Add(go);
                }
            }
            else
            {
                if ((x == 0) || (x == 1) || (x == 5) || (x == 9) || (x == 10))
                {
                    if ((x == 5) && (z == 5))
                    {
                        GameObject go = Instantiate(groundPrefabs[2], posForGrounds[i], Quaternion.identity);
                        groundList.Add(go);
                    }
                    else
                    {
                        GameObject go = Instantiate(groundPrefabs[0], posForGrounds[i], Quaternion.identity);
                        groundList.Add(go);
                    }
                }
            }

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
        ClearFreeGround();
        Quaternion houseRotation = Quaternion.identity;
        for (i = 0; i < villageInfo.CountHouse; i++)
        {
            houseInfo = villageInfo.GetHouseInfo(i);
            if (houseInfo != null)
            {
                //print($"i={i} house={houseInfo.ID}");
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
        storeControl.ViewStoreTitle(villageInfo.StoreName);
        AddFreeGround();
    }

    private void AddFreeGround()
    {
        List<int> houseNumberPos = new List<int>();
        houseNumberPos.Add(24); houseNumberPos.Add(25); houseNumberPos.Add(26);
        houseNumberPos.Add(28); houseNumberPos.Add(29); houseNumberPos.Add(30);
        houseNumberPos.Add(46); houseNumberPos.Add(47); houseNumberPos.Add(48);
        houseNumberPos.Add(50); houseNumberPos.Add(51); houseNumberPos.Add(52);
        houseNumberPos.Add(57); houseNumberPos.Add(58); houseNumberPos.Add(59);
        houseNumberPos.Add(61); houseNumberPos.Add(62); houseNumberPos.Add(63);
        int i, j;
        HouseInfo houseInfo = null;
        bool isFree = true;
        for (i = 0; i < houseNumberPos.Count; i++)
        {
            isFree = true;
            for (j = 0; j < villageInfo.CountHouse; j++) 
            {
                houseInfo = villageInfo.GetHouseInfo(j);
                if (houseInfo != null)
                {
                    if (houseInfo.NumPosition == i)
                    {
                        isFree = false;
                        break;
                    }
                }
            }
            if (isFree)
            {
                GameObject go = Instantiate(groundPrefabs[0], posForGrounds[houseNumberPos[i]], Quaternion.identity);
                groundList.Add(go);
            }
        }
    }

    private void ClearFreeGround()
    {
        if (groundList.Count > 70)
        {
            for (int i = groundList.Count; i > 70; i--)
            {
                GameObject go = groundList[i - 1];
                groundList.RemoveAt(i - 1);
                Destroy(go);
            }
        }
    }

    private void ClearHouseList()
    {
        for (int i = houseList.Count; i > 0; i--)
        {
            GameObject go = houseList[i - 1];
            houseList.RemoveAt(i - 1);
            Destroy(go);
        }
    }
}
