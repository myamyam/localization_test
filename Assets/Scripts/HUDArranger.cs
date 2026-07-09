using UnityEngine;

public class HUDRearranger : MonoBehaviour
{
    [Header("HUD Settings")]
    public float radius = 0.5f; // 퀘스트 3 시야에 적당한 반지름 (0.5m 권장)

    [ContextMenu("배그 스타일(90도 정면) 정렬 실행")]
    public void RearrangeFor90DegreeFront()
    {
        int childCount = transform.childCount;
        if (childCount == 0) return;

        // 조각당 각도 (12분할이면 30도)
        float angleStep = 360f / childCount;

        for (int i = 0; i < childCount; i++)
        {
            Transform child = transform.GetChild(i);

            // 1. 배치 각도 계산: i=0일 때 90도(맨 위)에서 시작하여 시계방향으로 배치
            float placementAngle = 90f - (i * angleStep);
            float angleRad = placementAngle * Mathf.Deg2Rad;

            // 2. 좌표 계산 (x = cos, y = sin)
            // 638 같은 픽셀 값이 아니라 0.5 같은 미터 값으로 변환됩니다.
            float x = Mathf.Cos(angleRad) * radius;
            float y = Mathf.Sin(angleRad) * radius;

            child.localPosition = new Vector3(x, y, 0);

            // 3. 회전 설정: 각 조각이 중심을 바라보거나 정렬되도록 Z축 회전
            // arc1(i=0)이 90도 위치에서 똑바로 서있으려면 - (i * 30)을 적용합니다.
            child.localRotation = Quaternion.Euler(0, 0, -(i * angleStep));
        }

        Debug.Log($"정렬 완료: 반지름 {radius}m / 90도(Top) 기준");
    }
}