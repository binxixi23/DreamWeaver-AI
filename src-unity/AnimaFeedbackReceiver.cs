using UnityEngine;

public class AnimaFeedbackReceiver : MonoBehaviour
{
    [Header("Safety System Link")]
    [SerializeField] private AnimaSafetyVisualShift safetyVisualShift;

    /// <summary>
    /// This method is automatically called by Ardity's SerialController 
    /// whenever a new text string arrives from the Arduino.
    /// </summary>
    public void OnMessageArrived(string incomingMessage)
    {
        // Clean the string to prevent hidden space errors
        incomingMessage = incomingMessage.Trim();

        // 1. Handle Diagnostic Acknowledgment from Arduino Test Code
        if (incomingMessage.Contains("ARDUINO_ACK"))
        {
            Debug.Log($"<color=green>[HARDWARE ACK]</color> Arduino confirms: {incomingMessage}");
        }

        // 2. Handle Critical Medical Safety Trigger
        else if (incomingMessage.Contains("EMERGENCY_HEART_RATE_TOO_HIGH"))
        {
            Debug.LogError("<color=red>[CRITICAL HEALTH FAIL-SAFE]</color> User heart-rate exceeded safe thresholds!");
            
            // Instantly notify the visual script to begin fading into the soothing blue soft landing scene
            if (safetyVisualShift != null)
            {
                safetyVisualShift.OnMessageArrived(incomingMessage);
            }
            else
            {
                Debug.LogError("ANIMA: SafetyVisualShift reference is missing on the Feedback Receiver component!");
            }
        }
    }

    /// <summary>
    /// This method is automatically called by Ardity to track the USB/Bluetooth status.
    /// </summary>
    public void OnConnectionEvent(bool isConnected)
    {
        if (isConnected)
        {
            Debug.Log("<color=cyan>[DREAMWEAVER COM]</color> Serial pipeline connected successfully. Ready to stream dream data.");
        }
        else
        {
            Debug.LogWarning("<color=orange>[DREAMWEAVER COM]</color> Connection lost or target COM Port was disconnected physically.");
        }
    }
}
