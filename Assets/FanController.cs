using UnityEngine;
using UnityEngine.Networking;
using System.Text;
using System.Collections;

public class FanController : MonoBehaviour
{
    public MonoBehaviour speedProvider;   // Inspector에서 ISpeedProvider 구현체를 drag
    
    private string url = "http://192.168.50.72:8123/api/services/fan/set_percentage";

    // Your long-lived access token
    private string token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiIwNDU4ZDFiZmFmM2Q0NDMzOWEyYTMwODhlMzgyZjRkOSIsImlhdCI6MTc2NDI4OTQwNCwiZXhwIjoyMDc5NjQ5NDA0fQ.R0N4u6-sq8_2Hk9M5BI85gD4A5NDlfHnBdXHOF8NsHY";

    private float timer = 0f;

    public void SetFanPercentage(int percentage)
    {
        StartCoroutine(CallAPI(percentage));
    }

    private IEnumerator CallAPI(int percentage)
    {
        // Make JSON body
        string jsonBody = $"{{\"entity_id\": \"fan.xiaomi_smart_fan\", \"percentage\": {percentage}}}";

        // Convert to bytes
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);

        // Build request
        UnityWebRequest req = new UnityWebRequest(url, "POST");
        req.uploadHandler = new UploadHandlerRaw(bodyRaw);
        req.downloadHandler = new DownloadHandlerBuffer();

        // Set headers
        req.SetRequestHeader("Authorization", "Bearer " + token);
        req.SetRequestHeader("Content-Type", "application/json");

        // Send
        yield return req.SendWebRequest();

        // Handle response
        if (req.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("Fan set successfully: " + req.downloadHandler.text);
        }
        else
        {
            Debug.LogError("Error: " + req.error + "\n" + req.downloadHandler.text);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }


    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 1f)
        {
            timer = 0f;

            float speed = 0f;
            if (speedProvider != null && speedProvider is ISpeedProvider provider)
            {
                speed = provider.GetSpeed();
            }

            int pct = Mathf.RoundToInt(speed);
            pct = Mathf.Clamp(pct, 0, 100);

            SetFanPercentage(pct);
        }
    }
}
