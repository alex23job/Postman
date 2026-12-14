using UnityEngine;

public class SuportControl : MonoBehaviour
{
    [SerializeField] private GameObject selectRect;
    [SerializeField] private GameObject deliveryBox;

    private bool isDelivery = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        selectRect.SetActive(false);
        SetBoxDelivery(false);
    }

    public void SetBoxDelivery(bool delivery)
    {
        isDelivery = delivery;
        deliveryBox.SetActive(delivery);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement playerMovement = other.gameObject.GetComponent<PlayerMovement>();
            if (playerMovement != null)
            {
                if (playerMovement.IsPostBox)
                {
                    PlayerCloth pc = other.gameObject.GetComponent<PlayerCloth>();
                    Transform house = transform.root;
                    HouseControl hc = house.gameObject.GetComponent<HouseControl>();
                    if (hc != null && pc != null)
                    {
                        pc.DeliveryBox(hc.HouseID, this, playerMovement);
                        //SetMsgDelivery(true);
                    }

                }
            }
            selectRect.SetActive(true);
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
