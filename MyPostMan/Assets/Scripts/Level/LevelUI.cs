using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelUI : MonoBehaviour
{
    [SerializeField] private PlaySounds _fone;

    [SerializeField] private Text txtTime;
    [SerializeField] private Text txtVillageTitle;

    [SerializeField] private GameObject hintPanel;
    [SerializeField] private Text txtHint;

    private void OnEnable()
    {
        EffectSignals.OnPlaySound += PlayFone;
    }

    private void OnDisable()
    {
        EffectSignals.OnPlaySound -= PlayFone;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("SetPlaySounds", 0.05f);
    }

    private void SetPlaySounds()
    {
        if (_fone != null)
        {
            _fone.SetVolume(GameManager.Instance.currentPlayer.volumeFone);
            if (GameManager.Instance.currentPlayer.isSoundFone == false) _fone.PauseSounds();
            else _fone.PlayClip(0);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ViewTime(int minute)
    {
        txtTime.text = $"{(minute / 60):D02}:{(minute % 60):D02}";
    }

    public void ViewVillageTitle(string name)
    {
        txtVillageTitle.text = $"í.ï. {name}";
    }

    public void ViewHint(string hint)
    {
        hintPanel.SetActive(true);
        txtHint.text = hint;
        Invoke("HideHint", 5f);
    }

    public void HideHint()
    {
        hintPanel.SetActive(false);
    }

    public void PlayFone(int numClip)
    {
        if (GameManager.Instance.currentPlayer.isSoundFone == false) _fone.PauseSounds();
        else _fone.PlayClip(numClip);
    }

    public void LoadMenu()
    {
        GameManager.Instance.SaveGame();
        SceneManager.LoadScene("MainScene");
    }
}
