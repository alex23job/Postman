using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    [SerializeField] private PlaySounds _playSounds;

    [SerializeField] private GameObject _settingsPanel;
    [SerializeField] private Slider _sliderFone;
    [SerializeField] private Slider _sliderEffects;
    [SerializeField] private Toggle _togleFone;
    [SerializeField] private Toggle _togleEffects;
    [SerializeField] private Toggle _togleFullScreen;

    private void Start()
    {
        Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        //Screen.fullScreen = true;

        Invoke("SetPlaySounds", 0.5f);
    }

    private void SetPlaySounds()
    {
        GameManager.Instance.currentPlayer.isFullScreen = true;
        if (_playSounds != null)
        {
            _playSounds.SetVolume(GameManager.Instance.currentPlayer.volumeFone);
            if (GameManager.Instance.currentPlayer.isSoundFone == false) _playSounds.PauseSounds();
            else _playSounds.PlayClip(0);
        }
    }

    public void Settings()
    {
        _settingsPanel.SetActive(true);
        _togleFullScreen.isOn = GameManager.Instance.currentPlayer.isFullScreen;
        _togleFone.isOn = GameManager.Instance.currentPlayer.isSoundFone;
        _togleEffects.isOn = GameManager.Instance.currentPlayer.isSoundEffects;
        _sliderFone.value = GameManager.Instance.currentPlayer.volumeFone / 100f;
        _sliderEffects.value = GameManager.Instance.currentPlayer.volumeEffects / 100f;
        _sliderFone.interactable = _togleFone.isOn;
        _sliderEffects.interactable = _togleEffects.isOn;
    }

    public void ChangeFullScreen()
    {
        GameManager.Instance.currentPlayer.isFullScreen = _togleFullScreen.isOn;
        if (_togleFullScreen.isOn)
        {
            //Screen.fullScreen = true;
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        }
        else
        {
            //Screen.fullScreen = false;
            //Screen.SetResolution(1280, 720, false);
            Screen.fullScreenMode = FullScreenMode.Windowed;
        }
    }
    public void ChangeSoundFone()
    {
        GameManager.Instance.currentPlayer.isSoundEffects = _togleFone.isOn;
        _sliderFone.interactable = _togleFone.isOn;
        if (_togleFone.isOn) _playSounds.PlayClip(0);
        else _playSounds.PauseSounds();
    }

    public void ChangeSoundEffects()
    {
        GameManager.Instance.currentPlayer.isSoundEffects = _togleEffects.isOn;
        _sliderEffects.interactable = _togleEffects.isOn;
    }

    public void ChangeVolumeFone()
    {
        GameManager.Instance.currentPlayer.volumeFone = (int)(_sliderFone.value * 100);
        _playSounds.SetVolume(GameManager.Instance.currentPlayer.volumeFone);
    }

    public void ChangeVolumeEffects()
    {
        GameManager.Instance.currentPlayer.volumeEffects = (int)(_sliderEffects.value * 100);
    }

    public void CloseSettings()
    {
        GameManager.Instance.SaveGame();
        _settingsPanel.SetActive(false);
    }
}
