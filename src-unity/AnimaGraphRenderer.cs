using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;

public class AnimaGraphRenderer : MonoBehaviour
{
    [Header("UI Canvas Components")]
    [SerializeField] private RectTransform graphContainer; 
    [SerializeField] private Sprite circleSprite;         
    [SerializeField] private Color graphColor = new Color(0f, 1f, 0.7f, 1f); 

    [Header("Cloud API Endpoint")]
    [SerializeField] private string fetchHistoryUrl = "https://dreamweaver.ai";

    private List<GameObject> graphElements = new List<GameObject>();

    /// <summary>
    /// Hàm gọi tương tác đám mây để tải dữ liệu lịch sử nhịp tim về vẽ đồ thị VR
    /// </summary>
    public void FetchAndRenderCloudHistory()
    {
        StartCoroutine(FetchHistoryFromCloudRoutine());
    }

    private IEnumerator FetchHistoryFromCloudRoutine()
    {
        Debug.Log("<color=cyan>[ANIMA GRAPH]</color> Fetching user health history logs from Cloud Server...");
        using (UnityWebRequest webRequest = UnityWebRequest.Get(fetchHistoryUrl))
        {
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                // Giải mã chuỗi JSON lấy về từ server thành Object C#
                string jsonResult = webRequest.downloadHandler.text;
                UserSessionHistory history = JsonUtility.FromJson<UserSessionHistory>(jsonResult);
                
                if (history != null && history.session_history.Count > 0)
                {
                    // Lấy phiên sử dụng gần nhất trên đám mây để vẽ đồ thị
                    DisplayGraph(history.session_history[history.session_history.Count - 1].heart_rate_timeline);
                }
            }
            else
            {
                Debug.LogError($"[ANIMA GRAPH CLOUD ERROR] Could not stream data: {webRequest.error}");
            }
        }
    }

    public void DisplayGraph(List<HeartRatePoint> heartRateTimeline)
    {
        ClearGraph();
        if (heartRateTimeline == null || heartRateTimeline.Count == 0) return;

        float containerWidth = graphContainer.sizeDelta.x;
        float containerHeight = graphContainer.sizeDelta.y;
        float yMin = 50f;
        float yMax = 140f;
        float xMax = heartRateTimeline[heartRateTimeline.Count - 1].time_offset_seconds;

        GameObject lastCircleGameObject = null;

        for (int i = 0; i < heartRateTimeline.Count; i++)
        {
            float xPosition = (heartRateTimeline[i].time_offset_seconds / xMax) * containerWidth;
            float yPosition = ((heartRateTimeline[i].bpm - yMin) / (yMax - yMin)) * containerHeight;

            GameObject circleGameObject = CreateCircle(new Vector2(xPosition, yPosition));
            graphElements.Add(circleGameObject);

            if (lastCircleGameObject != null)
            {
                CreateLineConnection(lastCircleGameObject.GetComponent<RectTransform>().anchoredPosition, new Vector2(xPosition, yPosition));
            }
            lastCircleGameObject = circleGameObject;
        }
    }

    private GameObject CreateCircle(Vector2 anchoredPosition)
    {
        GameObject go = new GameObject("Dot", typeof(Image));
        go.transform.SetParent(graphContainer, false);
        go.GetComponent<Image>().sprite = circleSprite;
        go.GetComponent<Image>().color = graphColor;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = anchoredPosition;
        rt.sizeDelta = new Vector2(12, 12);
        rt.anchorMin = new Vector2(0, 0);
        rt.anchorMax = new Vector2(0, 0);
        return go;
    }

    private void CreateLineConnection(Vector2 dotPositionA, Vector2 dotPositionB)
    {
        GameObject go = new GameObject("Line", typeof(Image));
        go.transform.SetParent(graphContainer, false);
        go.GetComponent<Image>().color = new Color(graphColor.r, graphColor.g, graphColor.b, 0.6f);
        RectTransform rt = go.GetComponent<RectTransform>();
        Vector2 dir = (dotPositionB - dotPositionA).normalized;
        float distance = Vector2.Distance(dotPositionA, dotPositionB);
        rt.anchorMin = new Vector2(0, 0);
        rt.anchorMax = new Vector2(0, 0);
        rt.sizeDelta = new Vector2(distance, 4f);
        rt.anchoredPosition = dotPositionA + dir * distance * 0.5f;
        rt.localEulerAngles = new Vector3(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
        graphElements.Add(go);
    }

    private void ClearGraph()
    {
        foreach (GameObject element in graphElements) Destroy(element);
        graphElements.Clear();
    }
}
