using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DataSystem : MonoBehaviour
{
    [SerializeField] private Slider _volumeSlider;
    [SerializeField] private Slider _brightnessSlider;
    [SerializeField] private Toggle _Checkbox;


    private void Start()
    {
        Load();
    }

    public void Save()
    {
       PlayerPrefs.SetFloat(PlayerPrefsKeys.Volume, _volumeSlider.value);
       PlayerPrefs.SetFloat(PlayerPrefsKeys.Luminosity, _brightnessSlider.value);
       PlayerPrefs.SetInt(PlayerPrefsKeys.FullScreen, _Checkbox.isOn ? 1 : 0);
    }

    public void Load()
    {
        _volumeSlider.value = PlayerPrefs.GetFloat(PlayerPrefsKeys.Volume, 0.5f);
        _brightnessSlider.value = PlayerPrefs.GetFloat(PlayerPrefsKeys.Luminosity, 0.5f);
        _Checkbox.isOn = PlayerPrefs.GetInt(PlayerPrefsKeys.FullScreen,0) == 1 ? true : false;
    }
}
