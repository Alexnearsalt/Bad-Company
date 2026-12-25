using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Serialization;

public class MusicManager : MonoBehaviour
{
    [FormerlySerializedAs("source")] [SerializeField]
    private AudioSource audioSource;

    [SerializeField] private MusicPlayerRandomTracks musicPlayerRandomTracks;
    [SerializeField] private UISettings uiSettings;
    [Zenject.Inject] private SettingManager settings;
    [SerializeField] private AudioMixer audioMixer;
    private const float Min_DB = -80f;

    private void Awake()
    {
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        audioSource.loop = false;
    }

    private void OnEnable()
    {
        uiSettings.OnChangingSettings += UiSettingsOnOnChangingSettings;
    }
    
    private void OnDisable()
    {
        uiSettings.OnChangingSettings -= UiSettingsOnOnChangingSettings;
    }

    private void UiSettingsOnOnChangingSettings()
    {
        audioMixer.SetFloat("Master", ConversionDecibels(settings.SoundVolumeMaster));
        audioMixer.SetFloat("Music", ConversionDecibels(settings.SoundVolumeMusic));
        audioMixer.SetFloat("SFX", ConversionDecibels(settings.SoundVolumeSfx));
    }

    private float ConversionDecibels(float value)
    {
        float volumeDb;
        if (value <= 0.0001f) volumeDb = Min_DB;
        volumeDb = Mathf.Log10(value) * 20f;
        return volumeDb;
    }

    private void Update()
    {
        if (!audioSource.isPlaying && AudioListener.pause == false)
        {
            musicPlayerRandomTracks.PlayTrack();
        }
    }
}