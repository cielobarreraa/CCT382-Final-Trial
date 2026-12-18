using UnityEngine;

// All grapple tuning values. Make several assets (e.g. Quick Hook, Heavy Hook) and swap them.
[CreateAssetMenu(fileName = "GrappleConfig", menuName = "Grapple/Grapple Config")]
public class GrappleConfigSO : ScriptableObject
{
    [Header("Targeting")]
    public float maxRange = 25f;
    public LayerMask grappleLayers;

    [Header("Rope")]
    public float ropeSpeed = 60f;        // units per second
    public float ropeThickness = 0.05f;

    [Header("Pull")]
    public float pullSpeed = 18f;
    public float pullAcceleration = 50f; // attack: how fast it reaches pull speed
    public float stopDistance = 1.5f;
    public float maxPullTime = 2f;
    [Range(0f, 1f)] public float exitMomentum = 0.4f; // share of pull speed kept on release
    public float exitUpBoost = 4f;                     // small hop onto ledges
    public float momentumTime = 0.3f;                  // release: how long the carry fades

    [Header("Energy")]
    public float maxEnergy = 3f;
    public float energyCost = 1f;
    public float regenPerSecond = 0.5f;
    public float regenDelay = 1f;
    public float cooldown = 0.2f;

    [Header("Audio")]
    public AudioClip[] fireSounds;
    public AudioClip[] attachSounds;
    public AudioClip[] releaseSounds;
    public AudioClip[] failSounds;
    public float minPitch = 0.9f;
    public float maxPitch = 1.15f;
    public float minVolume = 0.8f;
    public float maxVolume = 1f;

    [Header("Reel Audio")]
    public AudioClip reelLoop;
    public float reelMinPitch = 0.8f;
    public float reelMaxPitch = 1.6f;
    [Range(0f, 1f)] public float reelVolume = 0.6f;

    [Header("Speed Feel")]
    public float pullFieldOfView = 75f;  // camera widens during the pull
    public float fovSmoothing = 8f;

    [Header("Visual Feedback")]
    public GameObject impactPrefab;
    public float flashDuration = 0.2f;
    [Range(0f, 1f)] public float aimedFlashAmount = 0.35f;
}
