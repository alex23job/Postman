using UnityEngine;

public class PerimetrTrigger : MonoBehaviour
{
    [SerializeField] private LevelUI levelUI;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement pm = other.gameObject.GetComponent<PlayerMovement>();
            if (pm != null)
            {
                pm.ResetVillagePos();
            }
            if (levelUI != null) levelUI.ViewHint("Идти в поле не надо! Вернись к машине ...");
        }
    }
}
