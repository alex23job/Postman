using UnityEngine;
using UnityEngine.UI;

public class PlayerWeatherUI : MonoBehaviour
{
    [SerializeField] private GameObject weatherPanel;
    [SerializeField] private Image termo;
    [SerializeField] private Image water;
    [SerializeField] private Text txtTermo;
    [SerializeField] private Text txtWater;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ViewWeatherPanel(false);
    }

    public void ViewWeatherPanel(bool val)
    {
        weatherPanel.SetActive(val);
        ViewTermo(100, 100);
        ViewWater(0, 100);
    }

    public void ViewTermo(int term, int maxTermo)
    {
        int termoPrc = Mathf.RoundToInt((100f * term) / maxTermo);
        txtTermo.text = $"{termoPrc} %";
        termo.fillAmount = (float)term / maxTermo;
    }

    public void ViewWater(int wat, int maxWater)
    {
        int waterPrc = Mathf.RoundToInt((100f * wat) / maxWater);
        txtWater.text = $"{waterPrc} %";
        water.fillAmount = (float)wat / maxWater;
    }
}
