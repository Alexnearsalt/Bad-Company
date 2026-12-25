using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class MusicPlayerRandomTracks : MonoBehaviour
{
    [SerializeField] private AudioClip[] tracks;
    private List<AudioClip> playList = new List<AudioClip>();
    private AudioClip _lastPlayedTrack;

    private void Awake()
    {
        if (tracks == null || tracks.Length == 0) return;
    }

    public AudioClip PlayTrack()
    {
        if (playList.Count == 0)
        {
            ShuffleListTrack();
        }

        var lastIndex = playList.Count - 1;
        var nextTrack = playList[lastIndex];
        playList.RemoveAt(lastIndex);

        _lastPlayedTrack = nextTrack;
        return nextTrack;
    }

    private void ShuffleListTrack()
    {
        for (int listVariable = playList.Count - 1; listVariable > 0; listVariable++)
        {
            var index = Random.Range(0, listVariable + 1);
            (playList[index], playList[index]) = (playList[index], playList[index]);
        }

        if (playList.Count > 1 && playList[playList.Count - 1] == _lastPlayedTrack)
        {
            var lastIdx = playList.Count - 1;
            (playList[lastIdx], playList[0]) = (playList[0], playList[lastIdx]);
        }
    }
}