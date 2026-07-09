using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CircularLayout : MonoBehaviour
{
    [Header("Circular Layout Settings")]
    [Range(0.01f, 10.0f)] public float radius = 0.5f; // 원의 반지름 (HUD 크기)
    [Range(0f, 360f)] public float startAngle = 0f; // 시작 각도 (12시 방향에서 시작)

    // 인스펙터의 우클릭 메뉴에서 "Arrange Children"을 실행하여 정렬할 수 있습니다.
    [ContextMenu("Arrange Children")]
    public void ArrangeChildren()
    {
        int childCount = transform.childCount;
        if (childCount == 0) return;

        float angularStep = 360f / childCount;

        for (int i = 0; i < childCount; i++)
        {
            Transform child = transform.GetChild(i);

            // 3. 각 조각의 고유 각도 계산 (startAngle + i * angularStep)
            float angle = startAngle + (i * angularStep);
            float angleRad = angle * Mathf.Deg2Rad;

            // 4. 로컬 좌표계에서 (x, y) 위치 계산
            float x = Mathf.Sin(angleRad) * radius;
            float y = Mathf.Cos(angleRad) * radius;

            // 5. 자식의 위치를 계산된 (x, y)로 강제 고정
            child.localPosition = new Vector3(x, y, 0f);

            // 6. [중요] 자식을 원의 중심을 기준으로 회전
            // 이 회전은 아크 조각들이 정확하게 맞물려 깔끔한 원이 되게 하는 핵심입니다.
            // Z축을 기준으로 angle만큼 회전시킵니다.
            child.localRotation = Quaternion.Euler(0f, 0f, -angle);
        }
    }
}
