using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BackgroundMusicPlayer : MonoBehaviour
{
    public AudioClip music;
    public float volume = 0.32f;
    AudioSource source;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 0f;
        source.volume = volume;
        source.clip = music;
    }

    void Start()
    {
        if (source.clip != null && !source.isPlaying)
            source.Play();
    }
}
