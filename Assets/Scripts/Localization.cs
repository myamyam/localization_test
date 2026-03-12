using Newtonsoft.Json;

using Newtonsoft.Json.Linq;

using System.Collections.Generic;

using UnityEngine;



public class ArrowLocalization : MonoBehaviour

{

    public static ArrowLocalization instance;



    [Header("Prefabs")]

    public GameObject arrowPrefab;        // 가이드 화살표 (HUD용)

    public GameObject sourceMarkerPrefab; // 실제 소리 위치 마커 (공간 고정용)



    [Header("Display Settings")]

    public float arrowDistance = 0.5f;    // 눈앞 화살표 거리

    public float edgeMargin = 0.3f;      // 화면 끝 여백 (0.05는 5%)

    public float markerDistance = 2.0f;   // 소리 마커 거리

    public float fadeDuration = 2.0f;     // 소리가 멈춘 후 유지 시간



    private Dictionary<int, GameObject> arrowMap = new Dictionary<int, GameObject>();

    private Dictionary<int, GameObject> markerMap = new Dictionary<int, GameObject>();

    private Dictionary<int, float> activityMap = new Dictionary<int, float>();

    private Dictionary<int, bool> isPositionLocked = new Dictionary<int, bool>();



    void Awake()

    {

        instance = this;

    }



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

                    if (markerMap.ContainsKey(id) && markerMap[id].activeSelf && isPositionLocked.ContainsKey(id) && isPositionLocked[id])

                    {

                        // 위치는 건드리지 않고 활동성(수명)만 업데이트합니다.

                        activityMap[id] = activity;

                        continue;

                    }

                    // 90도(정면) 부착 기준: y가 앞, x가 오른쪽, z가 위

                    Vector3 camForward = Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up).normalized;

                    Vector3 camRight = Vector3.ProjectOnPlane(Camera.main.transform.right, Vector3.up).normalized;



                    Vector3 worldDir = (camRight * x + camForward * y).normalized;

                    Vector3 worldPos = Camera.main.transform.position + (worldDir * markerDistance);

                    worldPos.y = Camera.main.transform.position.y;



                    UpdateArrowLogic(id, worldDir, worldPos, activity);

                }

            }

        }

        catch (System.Exception e)

        {

            Debug.LogWarning("JSON Parsing Error: " + e.Message);

        }

    }



    private void UpdateArrowLogic(int id, Vector3 worldDir, Vector3 worldPos, float activity)

    {

        if (!arrowMap.ContainsKey(id)) arrowMap[id] = Instantiate(arrowPrefab, transform);

        if (!markerMap.ContainsKey(id))
        {
            markerMap[id] = Instantiate(sourceMarkerPrefab, null);
            Canvas canvas = markerMap[id].GetComponent<Canvas>();
            if (canvas != null)
            {
                canvas.renderMode = RenderMode.WorldSpace;
                canvas.worldCamera = Camera.main;
            }
        }


        GameObject marker = markerMap[id];



        if (marker.transform.parent != null)

        {

            marker.transform.SetParent(null, true);

        }



        marker.transform.position = worldPos;

        marker.SetActive(true);



        activityMap[id] = activity;

        // isPositionLocked[id] = true; // [중요] 이제 이 ID의 위치는 고정됨

    }



    void Update()

    {

        Camera cam = Camera.main;

        if (cam == null) return;



        List<int> idsToRemove = new List<int>();



        foreach (var id in new List<int>(activityMap.Keys))

        {

            activityMap[id] -= Time.deltaTime / fadeDuration;



            if (activityMap[id] <= 0)

            {

                if (arrowMap.ContainsKey(id)) arrowMap[id].SetActive(false);

                if (markerMap.ContainsKey(id)) markerMap[id].SetActive(false);

                idsToRemove.Add(id);

                continue;

            }



            // === VR/HUD 로직: 매 프레임 업데이트 ===

            if (markerMap.ContainsKey(id) && arrowMap.ContainsKey(id))

            {

                GameObject marker = markerMap[id];

                GameObject arrow = arrowMap[id];



                if (!marker.activeSelf) continue;



                // 마커는 항상 나를 보게 함

                marker.transform.LookAt(cam.transform);



                // 1. 시야 판정 (매 프레임 갱신)

                Vector3 screenPoint = cam.WorldToViewportPoint(marker.transform.position);

                bool isVisible = screenPoint.z > 0 && screenPoint.x > edgeMargin && screenPoint.x < (1f - edgeMargin);



                if (isVisible)

                {

                    arrow.SetActive(false);

                }

                else

                {

                    arrow.SetActive(true);



                    // 2. 화살표 위치/방향 갱신 (HUD처럼 카메라 따라다니게)

                    Vector3 dirToMarker = (marker.transform.position - cam.transform.position).normalized;

                    float dot = Vector3.Dot(cam.transform.right, dirToMarker);



                    // 2. 화살표 위치 고정 (Center of Screen)

                    // 사용자가 위치 고정을 요청함. 화면 정중앙(0.5, 0.5)에 배치하여 "방향 지시" 역할만 수행.

                    Vector3 viewportPos = new Vector3(0.5f, 0.5f, arrowDistance);

                    arrow.transform.position = cam.ViewportToWorldPoint(viewportPos);



                    // 3. 방향 설정 (Face Camera Explicitly)

                    // Quest/Mobile shader may cull backfaces even with double-sided geometry.

                    // Instead of relying on backface rendering, rotate the arrow to FACE the camera.



                    if (dot >= 0)

                    {

                        // Right Arrow:

                        // Make it face the camera (Local Z points to Camera = World Back relative to Cam)

                        // Rotate 180 around Y axis relative to Camera Rotation.

                        // Wait, 180 Y flips X to Left. We want Right.

                        // So we want Local X = Right, Local Z = Back.

                        // Standard Cam Rotation: X=Right, Z=Forward.

                        // To get Z=Back, we rotate 180 around Up (Y)? No, X becomes Left.

                        // To get Z=Back and X=Right, we rotate 180 around Right (X).

                        // Note: Our arrow is symmetrical on Y-axis (Up/Down).

                        arrow.transform.rotation = cam.transform.rotation * Quaternion.Euler(180, 0, 0);

                    }

                    else

                    {

                        // Left Arrow:

                        // We want Local X = Left, Local Z = Back.

                        // Standard Cam Rotation: X=Right, Z=Forward.

                        // Rotate 180 around Up (Y) -> X=Left, Z=Back.

                        arrow.transform.rotation = cam.transform.rotation * Quaternion.Euler(0, 180, 0);

                    }

                }

            }

        }



        // 종료된 ID 정리 (옵션)

        // foreach(var id in idsToRemove) activityMap.Remove(id);

    }

}