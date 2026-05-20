using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections;

public class AnimaSafetyVisualShift : MonoBehaviour
{
    [Header("Post Processing References")]
    [SerializeField] private Volume globalVolume;
    private ColorAdjustments colorAdjustments;

    [Header("Color States")]
    [SerializeField] private Color goldenHourWarmth = new Color(1.0f, 0.87f, 0.69f); 
    [SerializeField] private Color soothingCoolBlue = new Color(0.60f, 0.78f, 1.0f);  
    [SerializeField] private float shiftDuration = 3.0f; 

    private bool isEmergencyTriggered = false;

    void Start()
    {
        if (globalVolume != null && globalVolume.profile.TryGet(out colorAdjustments))
        {
            colorAdjustments.colorFilter.value = goldenHourWarmth;
        }
    }

    public void OnMessageArrived(string incomingMessage)
    {
        if (incomingMessage.Contains("EMERGENCY_HEART_RATE_TOO_HIGH") && !isEmergencyTriggered)
        {
            isEmergencyTriggered = true;
            StartCoroutine(TransitionToSafeColor());
        }
    }

    private IEnumerator TransitionToSafeColor()
    {
        float elapsedTime = 0f;
        Color initialColor = colorAdjustments.colorFilter.value;

        while (elapsedTime < shiftDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / shiftDuration;
            t = Mathf.SmoothStep(0f, 1f, t); 
            colorAdjustments.colorFilter.value = Color.Lerp(initialColor, soothingCoolBlue, t);
            yield return null;
        }
        colorAdjustments.colorFilter.value = soothingCoolBlue;
    }
}
