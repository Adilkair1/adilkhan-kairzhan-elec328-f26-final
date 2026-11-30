using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class LowPolyMountain : MonoBehaviour
{
    public float height = 12f;
    public float radius = 10f;
    [Range(5, 24)] public int segments = 10;
    [Range(2, 8)] public int rings = 4;
    [Range(0f, 0.5f)] public float roughness = 0.25f;
    [Range(0f, 1f)] public float snowLine = 0.6f;
    public int seed = 1;

    Mesh mesh;
    bool dirty = true;

    void OnEnable() { dirty = true; }
    void OnValidate() { dirty = true; }

    void Update()
    {
        if (dirty)
        {
            Build();
            dirty = false;
        }
    }

    void Build()
    {
        Random.State oldState = Random.state;
        Random.InitState(seed);

        // Rings of points from the base (ring 0) up to the peak (last ring).
        Vector3[,] points = new Vector3[rings + 1, segments];
        for (int r = 0; r <= rings; r++)
        {
            float t = (float)r / rings;
            for (int s = 0; s < segments; s++)
            {
                float angle = (s + (r % 2) * 0.5f) / segments * Mathf.PI * 2f;
                float ringRadius = radius * (1f - t) * (1f + Random.Range(-roughness, roughness));
                float y = height * t * (1f + Random.Range(-roughness, roughness) * 0.5f);
                if (r == 0) y = 0f;
                if (r == rings) { ringRadius = 0f; y = height; }
                points[r, s] = new Vector3(Mathf.Cos(angle) * ringRadius, y, Mathf.Sin(angle) * ringRadius);
            }
        }
        Random.state = oldState;

        // Every triangle gets its own 3 vertices, which gives the flat low-poly look.
        List<Vector3> vertices = new List<Vector3>();
        List<int> rockTriangles = new List<int>();
        List<int> snowTriangles = new List<int>();

        void AddTriangle(Vector3 a, Vector3 b, Vector3 c)
        {
            int start = vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c);
            float centerHeight = (a.y + b.y + c.y) / 3f;
            List<int> target = centerHeight >= height * snowLine ? snowTriangles : rockTriangles;
            target.Add(start); target.Add(start + 1); target.Add(start + 2);
        }

        for (int r = 0; r < rings; r++)
        {
            for (int s = 0; s < segments; s++)
            {
                int next = (s + 1) % segments;
                Vector3 a = points[r, s];
                Vector3 b = points[r, next];
                Vector3 c = points[r + 1, s];
                Vector3 d = points[r + 1, next];

                AddTriangle(a, c, b);
                if (r < rings - 1)
                    AddTriangle(b, c, d);
            }
        }

        if (mesh == null)
        {
            mesh = new Mesh();
            mesh.name = "LowPolyMountain";
        }
        mesh.Clear();
        mesh.SetVertices(vertices);
        mesh.subMeshCount = 2;
        mesh.SetTriangles(rockTriangles, 0);   // material slot 0 = rock
        mesh.SetTriangles(snowTriangles, 1);   // material slot 1 = snow
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }
}