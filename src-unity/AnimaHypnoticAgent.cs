using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;

public class AnimaHypnoticAgent : MonoBehaviour
{
    public SerialController serialController;

    public enum HypnoticState { Awake, AngerCatharsis, SadnessNurturing, DeepTrance, SoftLanding }
    [Header("Current Simulation State")]
    public HypnoticState currentState = HypnoticState.Awake;

    [Header("Cloud Sync Configuration")]
    [SerializeField] private string cloudApiUrl = "https://dreamweaver.ai";

    public void AnalyzeUserEmotion(string userSpeechText, int currentBPM)
    {
        userSpeechText = userSpeechText.ToLower().Trim();
        Debug.Log($"[ANIMA AGENT] Processing Input: '{userSpeechText}' | Heart Rate: {currentBPM} BPM");

        // 1. Phân nhánh thực thi cục bộ (Edge Processing)
        if (userSpeechText.Contains("tức giận") || userSpeechText.Contains("bất công") || userSpeechText.Contains("bực bội") || userSpeechText.Contains("bế tắc"))
        {
            SwitchHypnoticState(HypnoticState.AngerCatharsis);
        }
        else if (userSpeechText.Contains("buồn bã") || userSpeechText.Contains("cô đơn") || userSpeechText.Contains("mệt mỏi") || userSpeechText.Contains("tổn thương"))
        {
            SwitchHypnoticState(HypnoticState.SadnessNurturing);
        }

        // 2. Đồng bộ trạng thái tức thời lên Đám mây (Real-time Cloud Sync Telemetry)
        StartCoroutine(SyncTelemetryToCloud(userSpeechText, currentBPM, currentState.ToString()));
    }

    private void SwitchHypnoticState(HypnoticState newState)
    {
        currentState = newState;
        if (currentState == HypnoticState.AngerCatharsis) ExecuteAngerBranch();
        else if (currentState == HypnoticState.SadnessNurturing) ExecuteSadnessBranch();
    }

    private void ExecuteAngerBranch()
    {
        Debug.Log("<color=red>[AI DIALOGUE - ANGER]</color> 'Sự tức giận này đang bùng cháy... Hãy nắm chặt bàn tay lại...'");
        if (serialController != null)
        {
            serialController.SendSerialMessage("W240");
            StartCoroutine(ReleaseAngerPulseRoutine());
        }
    }

    private IEnumerator ReleaseAngerPulseRoutine()
    {
        yield return new WaitForSeconds(4.0f);
        Debug.Log("<color=orange>[AI DIALOGUE - ANGER CATHARSIS]</color> 'Hãy buông tay ra thật mạnh và thở phào...'");
        if (serialController != null)
        {
            serialController.SendSerialMessage("S");
            yield return new WaitForSeconds(0.5f);
            serialController.SendSerialMessage("W100");
        }
    }

    private void ExecuteSadnessBranch()
    {
        Debug.Log("<color=cyan>[AI DIALOGUE - SADNESS]</color> 'Hãy ngả đầu ra sau, hơi ấm đang vỗ về bạn...'");
        if (serialController != null)
        {
            serialController.SendSerialMessage("M");
        }
    }

    // Cơ chế tương tác đám mây gửi dữ liệu theo thời gian thực (HTTP POST JSON)
    private IEnumerator SyncTelemetryToCloud(string text, int bpm, string state)
    {
        string jsonPayload = $"{{\n  \"user_id\": \"DW_USER_16154\",\n  \"bpm\": {bpm},\n  \"current_state\": \"{state}\",\n  \"keyword_log\": \"{text}\"\n}}";
        
        using (UnityWebRequest request = new UnityWebRequest(cloudApiUrl, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonPayload);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("<color=green>[CLOUD SYNC SUCCESS]</color> Telemetry successfully pushed to server.");
            }
            else
            {
                Debug.LogWarning($"[CLOUD SYNC FAILED] Cloud connection timeout: {request.error}");
            }
        }
    }
}
