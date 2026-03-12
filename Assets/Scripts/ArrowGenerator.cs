using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]

public class ArrowGenerator : MonoBehaviour
{
    // Start is called before the first frame update
    public float stemLength = 0.2f;   // 20cm
    public float stemWidth = 0.05f;   // 5cm
    public float tipLength = 0.1f;    // 10cm
    public float tipWidth = 0.1f;     // 10cm

    [System.NonSerialized]
    public List<Vector3> verticesList;
    [System.NonSerialized]
    public List<int> trianglesList;
    [System.NonSerialized]
    public List<Vector2> uvsList;

    Mesh mesh;
    void Awake()
    {
        mesh = new Mesh();
        this.GetComponent<MeshFilter>().mesh = mesh;
        GenerateArrow();
    }

    void OnValidate()
    {
        if (mesh != null) GenerateArrow();
    }

    public void GenerateArrow()
    {
        verticesList = new List<Vector3>();
        trianglesList = new List<int>();
        uvsList = new List<Vector2>();

        Vector3 stemOrigin = Vector3.zero;
        float stemHalfWidth = stemWidth / 2f;

        // verticesList.Add(new Vector3(-stemHalfWidth, 0, 0));          // 0: 하단 왼쪽
        // verticesList.Add(new Vector3(stemHalfWidth, 0, 0));           // 1: 하단 오른쪽
        // verticesList.Add(new Vector3(-stemHalfWidth, 0, stemLength));  // 2: 상단 왼쪽
        // verticesList.Add(new Vector3(stemHalfWidth, 0, stemLength));   // 3: 상단 오른쪽

        verticesList.Add(stemOrigin + (stemHalfWidth * Vector3.down));
        verticesList.Add(stemOrigin + (stemHalfWidth * Vector3.up));
        verticesList.Add(verticesList[0] + (stemLength * Vector3.right));
        verticesList.Add(verticesList[1] + (stemLength * Vector3.right));

        // UVs for Stem (simple 0-1 mapping)
        uvsList.Add(new Vector2(0, 0));
        uvsList.Add(new Vector2(0, 1));
        uvsList.Add(new Vector2(1, 0));
        uvsList.Add(new Vector2(1, 1));

        trianglesList.Add(0);
        trianglesList.Add(1);
        trianglesList.Add(3);

        trianglesList.Add(0);
        trianglesList.Add(3);
        trianglesList.Add(2);

        Vector3 tipOrigin = stemLength * Vector3.right;
        float tipHalfWidth = tipWidth / 2;

        // verticesList.Add(new Vector3(-tipHalfWidth, 0, stemLength));   // 4: 머리 왼쪽 바닥
        // verticesList.Add(new Vector3(tipHalfWidth, 0, stemLength));    // 5: 머리 오른쪽 바닥
        // verticesList.Add(new Vector3(0, 0, stemLength + tipLength));   // 6: 화살표 끝점(Tip)

        verticesList.Add(tipOrigin + (tipHalfWidth * Vector3.up));
        verticesList.Add(tipOrigin + (tipHalfWidth * Vector3.down));
        verticesList.Add(tipOrigin + (tipLength * Vector3.right));

        // UVs for Tip
        uvsList.Add(new Vector2(0, 1));
        uvsList.Add(new Vector2(0, 0));
        uvsList.Add(new Vector2(1, 0.5f));

        trianglesList.Add(4);
        trianglesList.Add(6);
        trianglesList.Add(5);
        
        // Backface (Double Sided)
        // 정점을 복제하지 않고 인덱스만 추가하면, RecalculateNormals()가 앞/뒤 법선을 상쇄시켜(0,0,0) 검게 나올 수 있음.
        // 따라서 정점 전체를 복제하여 뒷면용으로 따로 추가해야 함.
        
        int originalVertexCount = verticesList.Count;
        
        // 1. Vertices & UVs 복제
        List<Vector3> backVertices = new List<Vector3>(verticesList);
        List<Vector2> backUVs = new List<Vector2>(uvsList);
        
        verticesList.AddRange(backVertices);
        uvsList.AddRange(backUVs);
        
        // 2. Triangles (Indices) 추가 (Winding Order 반전 + Offset)
        // 기존 Triangles의 인덱스에 originalVertexCount만큼 더해서 뒷면 구성
        int originalTriCount = trianglesList.Count;
        for (int i = 0; i < originalTriCount; i += 3)
        {
            // 순서 반전: 0, 2, 1
            trianglesList.Add(trianglesList[i] + originalVertexCount);
            trianglesList.Add(trianglesList[i + 2] + originalVertexCount);
            trianglesList.Add(trianglesList[i + 1] + originalVertexCount);
        }

        mesh.vertices = verticesList.ToArray();
        mesh.triangles = trianglesList.ToArray();
        mesh.uv = uvsList.ToArray();
        
        // 조명 계산을 위해 Normal(법선) 재계산 (필수)
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }
}
