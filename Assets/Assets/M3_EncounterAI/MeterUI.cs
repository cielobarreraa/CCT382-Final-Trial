using UnityEngine;
using UnityEngine.UI;

// Shows a FloatVariableSO on a Slider whenever its event fires (health bar, alert meter)
public class MeterUI : MonoBehaviour
{
    public FloatVariableSO currentValue;
    public float maxValue = 1f;
    public GameEventSO onValueChanged;
    public Slider slider;

    void OnEnable()
    {
        onValueChanged.RegisterListener(UpdateSlider);
    }

    void OnDisable()
    {
        onValueChanged.UnregisterListener(UpdateSlider);
    }

    void UpdateSlider()
    {
        slider.value = currentValue.value / maxValue;
    }
}
