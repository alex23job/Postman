using UnityEngine;
using UnityEngine.UI;

public class StorePostControl : MonoBehaviour
{
    [SerializeField] private Text storeTitle;
    [SerializeField] private GameObject lights;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ViewStoreTitle(string name)
    {
        storeTitle.text = name;
    }

    public void ViewLight(bool val)
    {
        lights.SetActive(val);
    }
}
