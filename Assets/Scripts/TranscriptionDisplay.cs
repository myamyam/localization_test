using UnityEngine;
using TMPro;

public class TranscriptionDisplay : MonoBehaviour
{
    public static TranscriptionDisplay instance;

    [Header("UI Settings")]
    public GameObject textBubblePrefab;
    public float distance = 2.0f; // 카메라로부터의 거리
    public Vector3 offset = new Vector3(0, -0.3f, 0); // 위치 미세 조정

    [Header("HUD Settings")]
    public float followSpeed = 5.0f;

    private GameObject activeBubble;
    private TextMeshProUGUI textComponent;

    void Awake() => instance = this;

    public void DisplaySimpleText(string content)
    {
        // 1. 프리팹이 없으면 생성
        if (activeBubble == null)
        {
            activeBubble = Instantiate(textBubblePrefab, null);
            textComponent = activeBubble.GetComponentInChildren<TextMeshProUGUI>();
        }

        activeBubble.SetActive(true);

        // 2. 텍스트 내용 업데이트
        if (textComponent != null)
        {
            textComponent.text = content;
        }
        ResetPosition();
    }
    private void ResetPosition()
    {
        if (activeBubble == null) return;
        Transform cam = Camera.main.transform;
        activeBubble.transform.position = cam.position + (cam.forward * distance);
    }
    private void LateUpdate()
    {
        if (activeBubble == null || !activeBubble.activeSelf) return;

        Transform cam = Camera.main.transform;

        // 1. 목표 위치 계산 (카메라의 현재 위치/방향 기준)
        Vector3 targetPos = cam.position + (cam.forward * distance) + (cam.right * offset.x) + (cam.up * offset.y);
        
        targetPos += cam.right * offset.x + cam.up * offset.y;

        // 2. 현재 위치에서 목표 위치로 Lerp (부드러운 추적)
        activeBubble.transform.position = Vector3.Lerp(activeBubble.transform.position, targetPos, Time.deltaTime * followSpeed);

        // 3. 회전 설정: 항상 카메라와 평행하게 유지 (Billboard)
        // LookAt보다 카메라의 rotation을 그대로 복사하는 것이 VR에서 더 안정적입니다.
        activeBubble.transform.rotation = cam.rotation;
    }
}