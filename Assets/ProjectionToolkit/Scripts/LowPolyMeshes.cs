using System.Collections.Generic;
using UnityEngine;

public static class LowPolyMeshes
{
    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

    static void Tri(List<Vector3> v, List<int> t, Vector3 a, Vector3 b, Vector3 c, Vector3 center)
    {
        Vector3 n = Vector3.Cross(b - a, c - a);
        if (Vector3.Dot(n, (a + b + c) / 3f - center) < 0f) { Vector3 tmp = b; b = c; c = tmp; }
        int s = v.Count;
        v.Add(a); v.Add(b); v.Add(c);
        t.Add(s); t.Add(s + 1); t.Add(s + 2);
    }

    static Mesh Finish(string name, List<Vector3> v, List<int> t)
    {
        var m = new Mesh { name = name, hideFlags = HideFlags.DontSave };
        m.SetVertices(v);
        m.SetTriangles(t, 0);
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }

    static Vector3 Ring(float angle, float radius, float y) => new Vector3(Mathf.Cos(angle) * radius, y, Mathf.Sin(angle) * radius);

    public static Mesh Cone(int sides, float radius, float height)
    {
        var v = new List<Vector3>(); var t = new List<int>();
        Vector3 tip = new Vector3(0, height, 0);
        Vector3 center = new Vector3(0, height / 3f, 0);
        for (int s = 0; s < sides; s++)
        {
            Vector3 p0 = Ring(s * Mathf.PI * 2f / sides, radius, 0);
            Vector3 p1 = Ring((s + 1) * Mathf.PI * 2f / sides, radius, 0);
            Tri(v, t, p0, tip, p1, center);
            Tri(v, t, Vector3.zero, p0, p1, center);
        }
        return Finish("Cone", v, t);
    }

    public static Mesh Cylinder(int sides, float radius, float height)
    {
        var v = new List<Vector3>(); var t = new List<int>();
        Vector3 center = new Vector3(0, height / 2f, 0);
        Vector3 top = new Vector3(0, height, 0);
        for (int s = 0; s < sides; s++)
        {
            float a0 = s * Mathf.PI * 2f / sides, a1 = (s + 1) * Mathf.PI * 2f / sides;
            Vector3 b0 = Ring(a0, radius, 0), b1 = Ring(a1, radius, 0);
            Vector3 u0 = Ring(a0, radius, height), u1 = Ring(a1, radius, height);
            Tri(v, t, b0, u0, b1, center);
            Tri(v, t, b1, u0, u1, center);
            Tri(v, t, top, u0, u1, center);
            Tri(v, t, Vector3.zero, b0, b1, center);
        }
        return Finish("Cylinder", v, t);
    }

    public static Mesh Blob(float radius, int seed)
    {
        float g = (1f + Mathf.Sqrt(5f)) / 2f;
        Vector3[] p =
        {
            new(-1, g, 0), new(1, g, 0), new(-1, -g, 0), new(1, -g, 0),
            new(0, -1, g), new(0, 1, g), new(0, -1, -g), new(0, 1, -g),
            new(g, 0, -1), new(g, 0, 1), new(-g, 0, -1), new(-g, 0, 1)
        };
        var rand = new System.Random(seed);
        for (int k = 0; k < p.Length; k++)
            p[k] = p[k].normalized * radius * (0.8f + 0.4f * (float)rand.NextDouble());
        int[] f =
        {
            0,11,5, 0,5,1, 0,1,7, 0,7,10, 0,10,11, 1,5,9, 5,11,4, 11,10,2, 10,7,6, 7,1,8,
            3,9,4, 3,4,2, 3,2,6, 3,6,8, 3,8,9, 4,9,5, 2,4,11, 6,2,10, 8,6,7, 9,8,1
        };
        var v = new List<Vector3>(); var t = new List<int>();
        for (int k = 0; k < f.Length; k += 3) Tri(v, t, p[f[k]], p[f[k + 1]], p[f[k + 2]], Vector3.zero);
        return Finish("Blob", v, t);
    }

    public static Mesh Disc(int segments, float radius, float jitter, int seed)
    {
        var v = new List<Vector3>(); var t = new List<int>();
        var rand = new System.Random(seed);
        var rim = new Vector3[segments];
        for (int s = 0; s < segments; s++)
            rim[s] = Ring(s * Mathf.PI * 2f / segments, radius * (1f - jitter + 2f * jitter * (float)rand.NextDouble()), 0);
        Vector3 below = new Vector3(0, -1, 0);
        for (int s = 0; s < segments; s++) Tri(v, t, Vector3.zero, rim[s], rim[(s + 1) % segments], below);
        return Finish("Disc", v, t);
    }

    public static Mesh Wing()
    {
        var v = new List<Vector3> { new(0, 0.04f, 0), new(0.75f, 0.22f, 0), new(0.28f, -0.07f, 0), new(0, -0.04f, 0) };
        var t = new List<int> { 0, 1, 2, 0, 2, 3 };
        return Finish("Wing", v, t);
    }

    public static Mesh Box()
    {
        return Resources.GetBuiltinResource<Mesh>("Cube.fbx");
    }

    public static Material Lit(Color color, float smoothness = 0.1f)
    {
        var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { hideFlags = HideFlags.DontSave };
        m.SetColor(BaseColor, color);
        m.SetFloat("_Smoothness", smoothness);
        return m;
    }

    public static Material Unlit(Color color)
    {
        var m = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { hideFlags = HideFlags.DontSave };
        m.SetColor(BaseColor, color);
        m.SetFloat("_Cull", 0f);
        return m;
    }

    public static void SetColor(Material m, Color c)
    {
        if (m) m.SetColor(BaseColor, c);
    }

    public static GameObject Part(string name, Transform parent, Mesh mesh, Material material)
    {
        var go = new GameObject(name) { hideFlags = HideFlags.DontSave };
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial = material;
        return go;
    }

    public static Transform Root(Transform owner, string name)
    {
        Clear(owner, name);
        var go = new GameObject(name) { hideFlags = HideFlags.DontSave };
        go.layer = owner.gameObject.layer;
        go.transform.SetParent(owner, false);
        return go.transform;
    }

    public static void Clear(Transform owner, string name)
    {
        var old = new List<GameObject>();
        foreach (Transform c in owner) if (c.name == name) old.Add(c.gameObject);
        foreach (var o in old) Kill(o);
    }

    public static void Kill(Object o)
    {
        if (!o) return;
        if (Application.isPlaying) Object.Destroy(o); else Object.DestroyImmediate(o);
    }

    public static void MatchLayer(Transform root, int layer)
    {
        if (!root || root.gameObject.layer == layer) return;
        foreach (var t in root.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer;
    }

    public static float Weight(SeasonController s, out int i, out float t)
    {
        i = Mathf.FloorToInt(Mathf.Clamp(s.season, 0f, 4f));
        t = Mathf.Clamp01(s.season - i);
        return t;
    }
}
