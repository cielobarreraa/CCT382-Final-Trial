using System.Collections;
using UnityEngine;

// Goes on each grappleable object. Drives _FlashAmount on its Shader Graph material
public class GrappleTarget : MonoBehaviour
{
    public GrappleConfigSO config;
    public string flashProperty = "_FlashAmount";

    Renderer targetRenderer;
    bool isAimed;

    void Start()
    {
        targetRenderer = GetComponent<Renderer>();
    }

    public void SetAimed(bool aimed)
    {
        isAimed = aimed;
        SetFlash(aimed ? config.aimedFlashAmount : 0f);
    }

    public void Flash()
    {
        StopAllCoroutines();
        StartCoroutine(FlashRoutine());
    }

    // Instant attack, smooth decay
    IEnumerator FlashRoutine()
    {
        float t = 0f;
        while (t < config.flashDuration)
        {
            t += Time.deltaTime;
            SetFlash(1f - (t / config.flashDuration));
            yield return null;
        }
        SetFlash(isAimed ? config.aimedFlashAmount : 0f);
    }

    void SetFlash(float amount)
    {
        if (targetRenderer != null)
            targetRenderer.material.SetFloat(flashProperty, amount);
    }
}
