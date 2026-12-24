using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip[] tracks;

    
    private void Awake()
    {
        PlayTrack(1);
    }
    
    public void PlayTrack(int index)
    {
        if (source == null || index < 0 || index >= tracks.Length) return;

        var next = tracks[index];
        if (source.clip == next && source.isPlaying) return;

        source.clip = next;
        source.Play();
    }
}
