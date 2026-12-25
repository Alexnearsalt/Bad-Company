using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class MusicManager : MonoBehaviour
{
    [FormerlySerializedAs("source")] [SerializeField]
    private AudioSource audioSource;
    [SerializeField] private MusicPlayerRandomTracks musicPlayerRandomTracks;
    [SerializeField] private UISettings uiSettings;
    [Zenject.Inject] private SettingManager settings;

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
        audioSource.volume = settings.SoundVolume;
    }

    private void Update()
    {
        if (!audioSource.isPlaying && AudioListener.pause == false)
        {
            musicPlayerRandomTracks.PlayTrack();
        }
    }
}