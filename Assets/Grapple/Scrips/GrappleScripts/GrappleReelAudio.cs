using UnityEngine;

// Looping reel sound during the pull; pitch rises with pull speed.
[RequireComponent(typeof(AudioSource))]
public class GrappleReelAudio : MonoBehaviour
{
    [Header("Data")]
    public GrappleConfigSO config;
    public FloatVariableSO pullSpeed;

    [Header("Events")]
    public GameEventSO onAttach;
    public GameEventSO onRelease;

    AudioSource source;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = false;
    }

    void OnEnable()
    {
        onAttach.RegisterListener(StartReel);
        onRelease.RegisterListener(StopReel);
    }

    void OnDisable()
    {
        onAttach.UnregisterListener(StartReel);
        onRelease.UnregisterListener(StopReel);
    }

    void Update()
    {
        if (source.isPlaying)
            source.pitch = Mathf.Lerp(config.reelMinPitch, config.reelMaxPitch, pullSpeed.value);
    }

    void StartReel()
    {
        if (config.reelLoop == null) return;
        source.clip = config.reelLoop;
        source.volume = config.reelVolume;
        source.pitch = config.reelMinPitch;
        source.Play();
    }

    void StopReel()
    {
        source.Stop();
    }
}
