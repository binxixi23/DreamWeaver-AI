using UnityEngine;

public class AnimaHardwareShutdownHandler : MonoBehaviour
{
    [SerializeField] private SerialController serialController;
    [SerializeField] private string shutdownCommand = "S"; 

    private void OnApplicationQuit()
    {
        Debug.Log("ANIMA SYSTEM CLEANUP: Application exit detected.");
        ExecuteSafeShutdown();
    }

    private void OnDisable()
    {
        ExecuteSafeShutdown();
    }

    private void ExecuteSafeShutdown()
    {
        if (serialController != null)
        {
            try
            {
                serialController.SendSerialMessage(shutdownCommand); // Ra lệnh tắt nguồn phần cứng vật lý
                serialController.enabled = false;                    // Giải phóng cổng COM
                Debug.Log("ANIMA CLEANUP: COM Port successfully closed and released.");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[ANIMA CLEANUP ERROR]: {ex.Message}");
            }
        }
    }
}
