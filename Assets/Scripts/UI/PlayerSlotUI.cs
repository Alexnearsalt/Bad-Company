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
        if (volumeSlider == null)
            return;

        volumeSlider.minValue = 0;
        volumeSlider.maxValue = 100 / Step;
        volumeSlider.wholeNumbers = true;
    }

    private void OnEnable()
    {
        if (volumeSlider != null)
            volumeSlider.onValueChanged.AddListener(OnSliderChanged);
        if (decreaseButton != null)
            decreaseButton.onClick.AddListener(Decrease);
        if (increaseButton != null)
            increaseButton.onClick.AddListener(Increase);
    }

    private void OnDisable()
    {
        if (volumeSlider != null)
            volumeSlider.onValueChanged.RemoveListener(OnSliderChanged);
        if (decreaseButton != null)
            decreaseButton.onClick.RemoveListener(Decrease);
        if (increaseButton != null)
            increaseButton.onClick.RemoveListener(Increase);
    }

    public void Setup(Friend friend, int percent)
    {
        memberId = friend.Id.Value;
        if (nickname != null)
        {
            nickname.richText = false;
            nickname.text = friend.Name;
        }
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
        if (volumeSlider != null)
            volumeSlider.SetValueWithoutNotify(volume / Step);
        if (volumeText != null)
            volumeText.SetText("{0}%", volume);
        if (decreaseButton != null)
            decreaseButton.interactable = volume > 0;
        if (increaseButton != null)
            increaseButton.interactable = volume < 100;
    }
}
