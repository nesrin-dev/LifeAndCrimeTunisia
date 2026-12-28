
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class WaterMeshGenerator : MonoBehaviour
{
    [Header("Water Mesh Settings")]
    public float waterWidth = 10f;
    public float waterLength = 10f;

    [Range(10, 300)]
    public int widthSegments = 200;

    [Range(10, 300)]
    public int lengthSegments = 200;

    void Start()
    {
        GenerateMesh();
    }

    void GenerateMesh()
    {
        Mesh mesh = new Mesh();
        mesh.name = "HighResolutionWaterMesh";

        int vertexCount = (widthSegments + 1) * (lengthSegments + 1);

        Vector3[] vertices = new Vector3[vertexCount];
        Vector2[] uv = new Vector2[vertexCount];
        int[] triangles = new int[widthSegments * lengthSegments * 6];

        int index = 0;

        for (int z = 0; z <= lengthSegments; z++)
        {
            for (int x = 0; x <= widthSegments; x++)
            {
                float xPosition = ((float)x / widthSegments - 0.5f) * waterWidth;
                float zPosition = ((float)z / lengthSegments - 0.5f) * waterLength;

                vertices[index] = new Vector3(xPosition, 0f, zPosition);
                uv[index] = new Vector2(
                    (float)x / widthSegments,
                    (float)z / lengthSegments
                );

                index++;
            }
        }

        int triangleIndex = 0;

        for (int z = 0; z < lengthSegments; z++)
        {
            for (int x = 0; x < widthSegments; x++)
            {
                int vertex = z * (widthSegments + 1) + x;

                triangles[triangleIndex++] = vertex;
                triangles[triangleIndex++] = vertex + widthSegments + 1;
                triangles[triangleIndex++] = vertex + 1;

                triangles[triangleIndex++] = vertex + 1;
                triangles[triangleIndex++] = vertex + widthSegments + 1;
                triangles[triangleIndex++] = vertex + widthSegments + 2;
            }
        }

        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().mesh = mesh;
    }
}
