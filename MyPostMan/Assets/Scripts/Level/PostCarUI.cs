using UnityEngine;

public class PostCarUI : MonoBehaviour
{
    [SerializeField] private GameObject selectPanel;
    [SerializeField] private GameObject mapPanel;
    [SerializeField] private LevelManager levelManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            selectPanel.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Invoke("ClosePanel", 1f);
        }
    }

    private void ClosePanel()
    {
        selectPanel.SetActive(false);
    }

    public void OnClickGo()
    {
        levelManager.StopDelivery();
        ClosePanel();
        mapPanel.SetActive(true);
        EffectSignals.RaiseSendVillageTime(new Pair(levelManager.CurrentVillage, levelManager.DeliveryTime / 60));
        EffectSignals.RaisePlaySound(0);
    }
}
