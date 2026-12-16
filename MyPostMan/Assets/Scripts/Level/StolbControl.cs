using UnityEngine;

public class StolbControl : MonoBehaviour
{
    [SerializeField] private Light spot;
    [SerializeField] private GameObject lampa;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public void SetSvet(bool isOn = false)
    {
        spot.gameObject.SetActive(isOn);
        lampa.SetActive(isOn);
    }
}
