using UnityEngine;

public class PostBoxControl : MonoBehaviour
{
    [SerializeField] private GameObject[] postBoxs;
    [SerializeField] private GameObject deliveryMsg;
    [SerializeField] private GameObject selectRect;

    private int currentNumBox = 0;
    private bool isDelivery = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //SetNumberBox(0);
        selectRect.SetActive(false);
        SetMsgDelivery(false);
    }

    public void SetNumberBox(int num)
    {
        currentNumBox = num;
        //print($"currentNumBox = {currentNumBox}");
        for (int i = 0; i < postBoxs.Length; i++)
        {
            postBoxs[i].SetActive(i == currentNumBox);
        }
    }

    public void SetMsgDelivery(bool delivery)
    {
        isDelivery = delivery;
        deliveryMsg.SetActive(delivery);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            selectRect.SetActive(true);
            PlayerCloth pc = other.gameObject.GetComponent<PlayerCloth>();
            Transform house = transform.root;
            HouseControl hc = house.gameObject.GetComponent<HouseControl>();
            if (hc != null && pc != null)
            {
                pc.DeliveryPost(hc.HouseID, this);
                //SetMsgDelivery(true);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            selectRect.SetActive(false);
            PlayerCloth pc = other.gameObject.GetComponent<PlayerCloth>();
            pc.HideBagsPanel();
        }
    }
}
