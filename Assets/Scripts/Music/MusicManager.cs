using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Serialization;
using Zenject;

public class MusicManager : MonoBehaviour
{
    [FormerlySerializedAs("source")] [SerializeField]
    private AudioSource audioSource;

    [SerializeField] private MusicPlayerRandomTracks musicPlayerRandomTracks;
    [SerializeField] private UISettings uiSettings;
    [Inject] private SettingManager settings;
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
        ApplyVolume(audioMixer, settings);
    }

    public static void ApplyVolume(AudioMixer mixer, SettingManager settings)
    {
        AudioListener.volume = settings.SoundVolumeMaster;
        mixer.SetFloat("Music", ConversionDecibels(settings.SoundVolumeMusic));
        mixer.SetFloat("SFX", ConversionDecibels(settings.SoundVolumeSfx));
    }

    private static float ConversionDecibels(float value) =>
        value <= 0.0001f ? Min_DB : Mathf.Log10(value) * 20f;

    private void Update()
    {
        if (!audioSource.isPlaying && AudioListener.pause == false)
        {
            musicPlayerRandomTracks.PlayTrack();
        }
    }
}
