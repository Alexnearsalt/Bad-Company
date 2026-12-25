using System;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using Zenject;

public class UISettings : MonoBehaviour
{
    private static readonly string[] Resolutions = { "1280x720", "1920x1080", "2560x1440" };
    private static readonly string[] Languages = { "Russian", "English" };
    private static readonly Color Mint = new Color32(124, 255, 209, 255);

    [Inject] private SettingManager settings;
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private SliderRow sensitivity;
    [SerializeField] private SliderRow master;
    [SerializeField] private SliderRow music;
    [SerializeField] private SliderRow machines;
    [SerializeField] private SliderRow players;
    [SerializeField] private Image[] resolutionButtons;
    [SerializeField] private Image[] languageButtons;
    [SerializeField] private Sprite border;
    [SerializeField] private GameObject frameRateList;
    [SerializeField] private TMP_Text frameRateLabel;
    [SerializeField] private TMP_Text sensitivityLabel;

    private int resolution;
    private int language = -1;
    private int frameRate;

    public event Action OnChangingSettings;

    [Serializable]
    private sealed class SliderRow
    {
        public Slider slider;
        public TMP_Text percent;
        public Button decrease;
        public Button increase;

        public void Bind()
        {
            decrease.onClick.AddListener(Decrease);
            increase.onClick.AddListener(Increase);
            slider.onValueChanged.AddListener(Display);
            Display(slider.value);
        }

        public void Unbind()
        {
            decrease.onClick.RemoveListener(Decrease);
            increase.onClick.RemoveListener(Increase);
            slider.onValueChanged.RemoveListener(Display);
        }

        private void Decrease() => slider.value -= 0.05f;
        private void Increase() => slider.value += 0.05f;

        private void Display(float value)
        {
            percent.SetText("{0}%", Mathf.Round(value * 100f));
            decrease.interactable = value > slider.minValue;
            increase.interactable = value < slider.maxValue;
        }
    }

    private void Start()
    {
        sensitivity.slider.value = settings.MouseSensitivity;
        master.slider.value = settings.SoundVolumeMaster;
        music.slider.value = settings.SoundVolumeMusic;
        machines.slider.value = settings.SoundVolumeSfx;
        players.slider.value = settings.SoundVolumePlayers;
        SelectResolution(Array.IndexOf(Resolutions, settings.Resolution));
        SelectFrameRate(settings.FrameRate);
        MusicManager.ApplyVolume(audioMixer, settings);
    }

    private void OnEnable()
    {
        sensitivity.Bind();
        master.Bind();
        music.Bind();
        machines.Bind();
        players.Bind();
    }

    private void OnDisable()
    {
        sensitivity.Unbind();
        master.Unbind();
        music.Unbind();
        machines.Unbind();
        players.Unbind();
    }

    public void SetSensitivityLabel(string value)
    {
        sensitivityLabel.text = value == "Чувствительность мыши" ? "ЧУВСТВИТЕЛЬНОСТЬ" : value.ToUpperInvariant();
    }

    public void SelectResolution(int index)
    {
        resolution = index;
        frameRateList.SetActive(false);
        Highlight(resolutionButtons, index);
    }

    public void SelectLanguage(int index)
    {
        language = index;
        Highlight(languageButtons, index);
    }

    private void Highlight(Image[] buttons, int index)
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            var image = buttons[i];
            var selected = i == index;
            image.sprite = selected ? null : border;
            image.color = selected ? Mint : Color.white;
            foreach (var label in image.GetComponentsInChildren<TMP_Text>())
                label.color = selected ? Color.black : Mint;
        }
    }

    public void ToggleFrameRates() => frameRateList.SetActive(!frameRateList.activeSelf);

    public void SelectFrameRate(int value)
    {
        frameRate = value;
        frameRateLabel.SetText("{0}", value);
        frameRateList.SetActive(false);
    }

    public void SaveSettings()
    {
        if (language >= 0)
            settings.Language = Languages[language];
        if (resolution >= 0)
            settings.Resolution = Resolutions[resolution];
        settings.FrameRate = frameRate;
        settings.MouseSensitivity = sensitivity.slider.value;
        settings.SoundVolumeMaster = master.slider.value;
        settings.SoundVolumeMusic = music.slider.value;
        settings.SoundVolumeSfx = machines.slider.value;
        settings.SoundVolumePlayers = players.slider.value;
        frameRateList.SetActive(false);
        MusicManager.ApplyVolume(audioMixer, settings);
        OnChangingSettings?.Invoke();
    }
}
