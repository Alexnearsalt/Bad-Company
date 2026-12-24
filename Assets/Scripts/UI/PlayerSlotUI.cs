using System;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerSlotUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nickname;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_Text volumeText;
    [SerializeField] private Button decreaseButton;
    [SerializeField] private Button increaseButton;

    private const int Step = 10;
    private ulong memberId;
    private int volume;

    public event Action<ulong, int> VolumeChanged;

    private void Awake()
    {
        nickname.richText = false;
        if (volumeSlider == null)
            return;

        volumeSlider.minValue = 0;
        volumeSlider.maxValue = 100 / Step;
        volumeSlider.wholeNumbers = true;
    }

    private void OnEnable()
    {
        if (volumeSlider == null)
            return;

        volumeSlider.onValueChanged.AddListener(OnSliderChanged);
        decreaseButton.onClick.AddListener(Decrease);
        increaseButton.onClick.AddListener(Increase);
    }

    private void OnDisable()
    {
        if (volumeSlider == null)
            return;

        volumeSlider.onValueChanged.RemoveListener(OnSliderChanged);
        decreaseButton.onClick.RemoveListener(Decrease);
        increaseButton.onClick.RemoveListener(Increase);
    }

    public void Setup(Friend friend, int percent)
    {
        memberId = friend.Id.Value;
        nickname.text = friend.Name;
        if (volumeSlider != null)
            SetVolume(percent);
    }

    private void OnSliderChanged(float value) => ChangeVolume(Mathf.RoundToInt(value) * Step);
    private void Decrease() => ChangeVolume(volume - Step);
    private void Increase() => ChangeVolume(volume + Step);

    private void ChangeVolume(int percent)
    {
        percent = Mathf.Clamp(percent, 0, 100);
        if (memberId == 0 || percent == volume)
            return;

        SetVolume(percent);
        VolumeChanged?.Invoke(memberId, volume);
    }

    private void SetVolume(int percent)
    {
        volume = percent;
        volumeSlider.SetValueWithoutNotify(volume / Step);
        volumeText.SetText("{0}%", volume);
        decreaseButton.interactable = volume > 0;
        increaseButton.interactable = volume < 100;
    }
}
