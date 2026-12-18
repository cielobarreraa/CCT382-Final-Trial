using UnityEngine;
using Unity.Cinemachine;

// Widens the camera's field of view with pull speed and plays a speed trail during the pull.
public class GrappleSpeedFX : MonoBehaviour
{
    [Header("Data")]
    public GrappleConfigSO config;
    public FloatVariableSO pullSpeed;

    [Header("Events")]
    public GameEventSO onAttach;
    public GameEventSO onRelease;

    [Header("References")]
    public CinemachineCamera freeLookCamera;
    public ParticleSystem speedTrail;

    float normalFieldOfView;

    void Start()
    {
        normalFieldOfView = freeLookCamera.Lens.FieldOfView;
    }

    void OnEnable()
    {
        onAttach.RegisterListener(StartTrail);
        onRelease.RegisterListener(StopTrail);
    }

    void OnDisable()
    {
        onAttach.UnregisterListener(StartTrail);
        onRelease.UnregisterListener(StopTrail);
    }

    void Update()
    {
        float target = Mathf.Lerp(normalFieldOfView, config.pullFieldOfView, pullSpeed.value);
        float current = freeLookCamera.Lens.FieldOfView;
        freeLookCamera.Lens.FieldOfView = Mathf.Lerp(current, target, config.fovSmoothing * Time.deltaTime);
    }

    void StartTrail()
    {
        if (speedTrail != null) speedTrail.Play();
    }

    void StopTrail()
    {
        if (speedTrail != null) speedTrail.Stop();
    }
}
