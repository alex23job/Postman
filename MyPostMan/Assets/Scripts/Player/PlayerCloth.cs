using UnityEngine;

public class PlayerCloth : MonoBehaviour
{
    [SerializeField] private BagMails[] mailsBags;
    [SerializeField] private GameObject[] mailsMsgs;
    [SerializeField] private LevelManager levelManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("TranslateMails", 1f);
    }

    private void TranslateMails()
    {
        for (int i = 0; i < mailsBags.Length; i++)
        {
            mailsBags[i].SetMails(levelManager.TotalMails);
        }
    }

    public void DeliveryPost(int houseID, PostBoxControl pbc)
    {
        for (int i = 0; i < mailsBags.Length; i++)
        {
            if (mailsBags[i].gameObject.activeSelf) mailsBags[i].SetHouseID(houseID, pbc);
        }
    }

    public void HideBagsPanel()
    {
        for (int i = 0; i < mailsBags.Length; i++)
        {
            if (mailsBags[i].gameObject.activeSelf) mailsBags[i].HideBagsPanel();
        }
    }
}
