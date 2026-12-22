using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private Toggle fullScreenToggle;
    [SerializeField] private PlayerController playerController;

    const string VolumeKey = "volume";
    const string SensitivityKey = "sensitivity";
    const string QualityKey = "quality";
    const string FullScreenKey = "full_screen";
    const string ResolutionKey = "resolution";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions( new System.Collections.Generic.List<String>(QualitySettings.names) );

        float volume = PlayerPrefs.GetFloat(VolumeKey, AudioListener.volume);
        float sensitivity = PlayerPrefs.GetFloat(SensitivityKey, playerController.LookSensitivity);
        int quality = PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel());
        int fullScreen = PlayerPrefs.GetInt(FullScreenKey, 0);

        volumeSlider.SetValueWithoutNotify(volume);
        sensitivitySlider.SetValueWithoutNotify(sensitivity);
        qualityDropdown.SetValueWithoutNotify(quality);
        fullScreenToggle.isOn = fullScreen != 0;
        
        SetVolume(volume);
        SetSensitivity(sensitivity);
        SetQuality(quality);
        SetFullScreen(fullScreenToggle.isOn);
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(VolumeKey, value);
    }

    public void SetSensitivity(float value)
    {
        playerController.LookSensitivity = value;
        PlayerPrefs.SetFloat(SensitivityKey, value);
    }

    public void SetQuality(int index)
    {
        QualitySettings.SetQualityLevel(index);
        PlayerPrefs.SetInt(QualityKey, index);
    }

    public void SetFullScreen(bool on)
    {
        Screen.fullScreen = on;
        PlayerPrefs.SetInt(FullScreenKey, on ? 1 : 0);
    }
}
