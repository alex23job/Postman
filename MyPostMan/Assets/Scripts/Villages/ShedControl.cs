using UnityEngine;

public class ShedControl : MonoBehaviour
{
    [SerializeField] private GameObject snow;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetSnow(false);
    }

    public void SetSnow(bool val)
    {
        snow.SetActive(val);
    }
}
