using UnityEngine;
using UnityEngine.UI;

public class SettingsModalController : MonoBehaviour
{
    private const string SoundKey = "Settings_Sound";
    private const string MusicKey = "Settings_Music";
    private const string VibrationKey = "Settings_Vibration";

    [SerializeField] private Slider soundSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider vibrationSlider;

    private void OnEnable()
    {
        if (soundSlider == null || musicSlider == null || vibrationSlider == null)
        {
            return;
        }

        soundSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(SoundKey, 1f));
        musicSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(MusicKey, 1f));
        vibrationSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(VibrationKey, 0.5f));

        soundSlider.onValueChanged.AddListener(SetSound);
        musicSlider.onValueChanged.AddListener(SetMusic);
        vibrationSlider.onValueChanged.AddListener(SetVibration);

        AudioListener.volume = soundSlider.value;
        MusicPlayer.SetVolume(musicSlider.value);
    }

    private void OnDisable()
    {
        if (soundSlider != null)
        {
            soundSlider.onValueChanged.RemoveListener(SetSound);
        }
        if (musicSlider != null)
        {
            musicSlider.onValueChanged.RemoveListener(SetMusic);
        }
        if (vibrationSlider != null)
        {
            vibrationSlider.onValueChanged.RemoveListener(SetVibration);
        }
        PlayerPrefs.Save();
    }

    private void SetSound(float value)
    {
        PlayerPrefs.SetFloat(SoundKey, value);
        AudioListener.volume = value;
    }

    private void SetMusic(float value)
    {
        PlayerPrefs.SetFloat(MusicKey, value);
        MusicPlayer.SetVolume(value);
    }

    private void SetVibration(float value)
    {
        PlayerPrefs.SetFloat(VibrationKey, value);
    }
}
