using UnityEngine;
using System.Collections;

public class EnvironmentSync : MonoBehaviour
{
    public SerialController serialController; 
    public WindZone virtualWindZone;

    [Header("Breeze Calibration")]
    [SerializeField] private float minIntensity = 0.1f;
    [SerializeField] private float maxIntensity = 0.6f;
    [SerializeField] private float shiftingSpeed = 4.0f;

    private float targetIntensity;
    private float currentIntensity;

    void Start()
    {
        if (virtualWindZone == null)
            virtualWindZone = GetComponent<WindZone>();
            
        StartCoroutine(SyncWeatherPatterns());
    }

    void Update()
    {
        currentIntensity = Mathf.Lerp(currentIntensity, targetIntensity, Time.deltaTime * 0.5f);
        virtualWindZone.windMain = currentIntensity;
    }

    private IEnumerator SyncWeatherPatterns()
    {
        while (true)
        {
            targetIntensity = Random.Range(minIntensity, maxIntensity);
            int hardwarePWM = Mathf.RoundToInt(Mathf.Clamp(currentIntensity * 300f, 40f, 200f));
            
            if (serialController != null)
            {
                serialController.SendSerialMessage("W" + hardwarePWM);
            }
            yield return new WaitForSeconds(shiftingSpeed);
        }
    }
}
