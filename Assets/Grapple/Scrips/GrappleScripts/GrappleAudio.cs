using UnityEngine;

// Plays grapple sounds when events fire, with random pitch and volume to avoid fatigue.
[RequireComponent(typeof(AudioSource))]
public class GrappleAudio : MonoBehaviour
{
    public GrappleConfigSO config;

    [Header("Events")]
    public GameEventSO onFire;
    public GameEventSO onAttach;
    public GameEventSO onRelease;
    public GameEventSO onFail;

    AudioSource source;

    void Awake()
    {
        source = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        onFire.RegisterListener(PlayFire);
        onAttach.RegisterListener(PlayAttach);
        onRelease.RegisterListener(PlayRelease);
        onFail.RegisterListener(PlayFail);
    }

    void OnDisable()
    {
        onFire.UnregisterListener(PlayFire);
        onAttach.UnregisterListener(PlayAttach);
        onRelease.UnregisterListener(PlayRelease);
        onFail.UnregisterListener(PlayFail);
    }

    void PlayFire() { PlayRandom(config.fireSounds); }
    void PlayAttach() { PlayRandom(config.attachSounds); }
    void PlayRelease() { PlayRandom(config.releaseSounds); }
    void PlayFail() { PlayRandom(config.failSounds); }

    void PlayRandom(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0) return;

        AudioClip clip = clips[Random.Range(0, clips.Length)];
        source.pitch = Random.Range(config.minPitch, config.maxPitch);
        source.PlayOneShot(clip, Random.Range(config.minVolume, config.maxVolume));
    }
}
