using Newtonsoft.Json.Linq;
using UnityEngine;

public class ArrowLocalization : MonoBehaviour
{
    public static ArrowLocalization instance;

    void Awake() => instance = this;

    public void ProcessLocalizationData(string jsonMessage)
    {
        try
        {
            JObject o = JObject.Parse(jsonMessage);
            JArray points = (JArray)o["src"];
            if (points == null) return;

            foreach (JObject obj in points.Children())
            {
                int id = int.Parse(obj["id"].ToString());
                float x = float.Parse(obj["x"].ToString());
                float y = float.Parse(obj["y"].ToString());
                float activity = float.Parse(obj["activity"].ToString());

                if (activity > 0.2f)
                {
                    if (TranscriptionDisplay.instance != null)
                    {
                        TranscriptionDisplay.instance.UpdateArrowLocation(x, y, activity);
                    }
                }
            }
        }
        catch (System.Exception e) { Debug.LogWarning("JSON Error: " + e.Message); }
    }
}

//using Newtonsoft.Json.Linq;
//using System.Collections.Generic;
//using UnityEngine;

//public class ArrowLocalization : MonoBehaviour
//{
//    public static ArrowLocalization instance;

//    [Header("Prefabs")]
//    public GameObject indicatorPrefab;
//    public GameObject sourceMarkerPrefab;

//    [Header("Display Settings")]
//    public float indicatorDistance = 0.5f; 
//    public float markerDistance = 2.0f;    
//    public float fadeDuration = 2.0f;

//    [Header("Dynamic Scale Settings")]
//    public float minScale = 0.5f;
//    public float maxScale = 1.2f;

//    private Dictionary<int, GameObject> hudMap = new Dictionary<int, GameObject>();
//    private Dictionary<int, GameObject> markerMap = new Dictionary<int, GameObject>();
//    private Dictionary<int, float> activityMap = new Dictionary<int, float>();

//    void Awake() => instance = this;

//    public void ProcessLocalizationData(string jsonMessage)
//    {
//        try
//        {
//            JObject o = JObject.Parse(jsonMessage);
//            JArray points = (JArray)o["src"];
//            if (points == null) return;

//            foreach (JObject obj in points.Children())
//            {
//                int id = int.Parse(obj["id"].ToString());
//                float x = float.Parse(obj["x"].ToString());
//                float y = float.Parse(obj["y"].ToString());
//                float activity = float.Parse(obj["activity"].ToString());

//                if (activity > 0.2f)
//                {
//                    Transform camTrans = Camera.main.transform;
//                    Vector3 camForward = Vector3.ProjectOnPlane(camTrans.forward, Vector3.up).normalized;
//                    Vector3 camRight = Vector3.ProjectOnPlane(camTrans.right, Vector3.up).normalized;

//                    Vector3 worldDir = (camRight * x + camForward * y).normalized;
//                    Vector3 worldPos = camTrans.position + (worldDir * markerDistance);
//                    worldPos.y = camTrans.position.y; // 눈높이 평면 고정

//                    UpdateLocalization(id, x, y, worldPos, activity);
//                }
//            }
//        }
//        catch (System.Exception e) { Debug.LogWarning("JSON Error: " + e.Message); }
//    }

//    private void UpdateLocalization(int id, float x, float y, Vector3 worldPos, float activity)
//    {
//        // HUD 인디케이터 생성 및 부모 설정 (카메라 추적용)
//        if (!hudMap.ContainsKey(id))
//        {
//            hudMap[id] = Instantiate(indicatorPrefab, Camera.main.transform);
//        }

//        // 공간 마커 생성
//        if (!markerMap.ContainsKey(id))
//        {
//            markerMap[id] = Instantiate(sourceMarkerPrefab, null);
//        }

//        markerMap[id].transform.position = worldPos;
//        markerMap[id].SetActive(true);
//        hudMap[id].SetActive(true);

//        activityMap[id] = activity;

//        UpdateArcSegments(id, x, y, activity);
//    }

//    private void UpdateArcSegments(int id, float x, float y, float activity)
//    {
//        GameObject hud = hudMap[id];

//        float angle = Mathf.Atan2(y, x) * Mathf.Rad2Deg;
//        if (angle < 0) angle += 360f;

//        int index = Mathf.FloorToInt((angle - 90f + 360f) % 360f / 30f);

//        float currentScale = Mathf.Lerp(minScale, maxScale, (activity - 0.2f) / 0.8f);

//        hud.transform.localPosition = new Vector3(0, 0, indicatorDistance);
//        hud.transform.localRotation = Quaternion.identity;

//        for (int i = 0; i < hud.transform.childCount; i++)
//        {
//            hud.transform.GetChild(i).gameObject.SetActive(i == index);
//            hud.transform.GetChild(i).gameObject.transform.localScale=new Vector3(currentScale, currentScale, 1f);
//        }
//    }

//    void Update()
//    {
//        List<int> idsToRemove = new List<int>();

//        foreach (var id in new List<int>(activityMap.Keys))
//        {
//            activityMap[id] -= Time.deltaTime / fadeDuration;

//            if (activityMap[id] <= 0)
//            {
//                if (hudMap.ContainsKey(id)) hudMap[id].SetActive(false);
//                if (markerMap.ContainsKey(id)) markerMap[id].SetActive(false);
//                idsToRemove.Add(id);
//                continue;
//            }

//            if (markerMap.ContainsKey(id))
//            {
//                markerMap[id].transform.LookAt(Camera.main.transform);
//            }
//        }

//        foreach (var id in idsToRemove) activityMap.Remove(id);
//    }
//}