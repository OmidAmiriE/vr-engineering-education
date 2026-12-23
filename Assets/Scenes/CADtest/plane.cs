using UnityEngine;

public class CreatePlane : MonoBehaviour
{
    public int widthSegments = 1;
    public int lengthSegments = 1;
    public float width = 1.0f;
    public float length = 1.0f;

    void Start()
    {
        MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
        MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();

        Mesh mesh = new Mesh();
        mesh.name = "Plane";

        mesh.vertices = GenerateVertices();
        mesh.triangles = GenerateTriangles();
        mesh.uv = GenerateUVs();

        meshFilter.mesh = mesh;
        meshRenderer.material = new Material(Shader.Find("Standard"));

        mesh.RecalculateNormals();
    }

    Vector3[] GenerateVertices()
    {
        Vector3[] vertices = new Vector3[(widthSegments + 1) * (lengthSegments + 1)];

        for (int z = 0, i = 0; z <= lengthSegments; z++)
        {
            for (int x = 0; x <= widthSegments; x++)
            {
                float xCoord = (float)x / widthSegments * width;
                float zCoord = (float)z / lengthSegments * length;
                vertices[i] = new Vector3(xCoord, 0, zCoord);
                i++;
            }
        }

        return vertices;
    }

    int[] GenerateTriangles()
    {
        int[] triangles = new int[widthSegments * lengthSegments * 6];
        int t = 0;
        int v = 0;

        for (int z = 0; z < lengthSegments; z++)
        {
            for (int x = 0; x < widthSegments; x++)
            {
                triangles[t] = v;
                triangles[t + 1] = v + widthSegments + 1;
                triangles[t + 2] = v + 1;
                triangles[t + 3] = v + 1;
                triangles[t + 4] = v + widthSegments + 1;
                triangles[t + 5] = v + widthSegments + 2;
                t += 6;
                v++;
            }
            v++;
        }

        return triangles;
    }

    Vector2[] GenerateUVs()
    {
        Vector2[] uvs = new Vector2[(widthSegments + 1) * (lengthSegments + 1)];

        for (int z = 0, i = 0; z <= lengthSegments; z++)
        {
            for (int x = 0; x <= widthSegments; x++)
            {
                uvs[i] = new Vector2((float)x / widthSegments, (float)z / lengthSegments);
                i++;
            }
        }

        return uvs;
    }
}
