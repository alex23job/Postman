using UnityEngine;

public class StolbControl : MonoBehaviour
{
    [SerializeField] private Light spot;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public void SetSvet(bool isOn = false)
    {
        spot.gameObject.SetActive(isOn);
    }
}
