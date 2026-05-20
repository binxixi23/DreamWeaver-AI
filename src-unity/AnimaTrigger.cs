using UnityEngine;

public class AnimaTrigger : MonoBehaviour
{
    public SerialController serialController; 
    
    [Header("VR Collision Parameters")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private string enterCommand = "M";
    [SerializeField] private string exitCommand = "S";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag) && serialController != null)
        {
            serialController.SendSerialMessage(enterCommand);
            Debug.Log("DreamWeaver AI: User entered comfort zone.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag) && serialController != null)
        {
            serialController.SendSerialMessage(exitCommand);
            Debug.Log("DreamWeaver AI: User exited comfort zone.");
        }
    }
}
