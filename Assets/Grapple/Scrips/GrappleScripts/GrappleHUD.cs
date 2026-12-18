using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Energy bar + crosshair. Only listens to events; never references the controller.
public class GrappleHUD : MonoBehaviour
{
    [Header("Data")]
    public GrappleConfigSO config;
    public FloatVariableSO energy;

    [Header("Events")]
    public GameEventSO onEnergyChanged;
    public GameEventSO onTargetFound;
    public GameEventSO onTargetLost;
    public GameEventSO onFail;

    [Header("UI")]
    public Slider energySlider;
    public Image energyFill;
    public Color lowEnergyColor = Color.red;
    public float lowEnergyPulseSpeed = 4f;
    public Image crosshair;
    public Color noTargetColor = new Color(1f, 1f, 1f, 0.5f);
    public Color targetColor = Color.cyan;
    public Color failColor = Color.red;
    public float targetScale = 1.4f;
    public float failFlashTime = 0.3f;

    bool targetInRange;
    Color normalFillColor;

    void Awake()
    {
        normalFillColor = energyFill.color;
    }

    // Pulse the bar while there isn't enough energy for a shot
    void Update()
    {
        if (energy.value < config.energyCost)
            energyFill.color = Color.Lerp(normalFillColor, lowEnergyColor, Mathf.PingPong(Time.time * lowEnergyPulseSpeed, 1f));
        else
            energyFill.color = normalFillColor;
    }

    void OnEnable()
    {
        onEnergyChanged.RegisterListener(UpdateEnergy);
        onTargetFound.RegisterListener(ShowTarget);
        onTargetLost.RegisterListener(HideTarget);
        onFail.RegisterListener(ShowFail);
    }

    void OnDisable()
    {
        onEnergyChanged.UnregisterListener(UpdateEnergy);
        onTargetFound.UnregisterListener(ShowTarget);
        onTargetLost.UnregisterListener(HideTarget);
        onFail.UnregisterListener(ShowFail);
    }

    void UpdateEnergy()
    {
        energySlider.value = energy.value / config.maxEnergy;
    }

    void ShowTarget()
    {
        targetInRange = true;
        crosshair.color = targetColor;
        crosshair.transform.localScale = Vector3.one * targetScale;
    }

    void HideTarget()
    {
        targetInRange = false;
        crosshair.color = noTargetColor;
        crosshair.transform.localScale = Vector3.one;
    }

    void ShowFail()
    {
        StopAllCoroutines();
        StartCoroutine(FailRoutine());
    }

    // Red flash that fades back to the normal crosshair colour
    IEnumerator FailRoutine()
    {
        float t = 0f;
        while (t < failFlashTime)
        {
            t += Time.deltaTime;
            Color normal = targetInRange ? targetColor : noTargetColor;
            crosshair.color = Color.Lerp(failColor, normal, t / failFlashTime);
            yield return null;
        }
    }
}
