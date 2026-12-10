using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class TreeGrove : MonoBehaviour
{
    public SeasonController seasons;
    public ShowDirector show;
    public int pines = 10;
    public int leafy = 10;
    public Vector2 area = new Vector2(20f, 6f);
    public Vector2 sizeRange = new Vector2(0.8f, 1.3f);
    public int seed = 7;
    public Color trunkColor = new Color32(0x6B, 0x4A, 0x2F, 0xFF);
    public Color pineColor = new Color32(0x2F, 0x5E, 0x3A, 0xFF);
    public Color pineSnowColor = new Color32(0xE9, 0xF0, 0xF5, 0xFF);
    public Color[] leafColors =
    {
        new Color32(0xF4, 0xA7, 0xC6, 0xFF),
        new Color32(0x3E, 0x8E, 0x41, 0xFF),
        new Color32(0xE0, 0x77, 0x2B, 0xFF),
        new Color32(0xF2, 0xF6, 0xFA, 0xFF)
    };
    public float[] leafSize = { 0.9f, 1.1f, 1f, 0.6f };

    Transform root;
    Material trunkMat, pineMat, leafMat;
    readonly List<Transform> trees = new List<Transform>();
    readonly List<float> sizes = new List<float>();
    readonly List<Transform> leaves = new List<Transform>();

    void OnEnable() => Build();
    void OnDisable() => LowPolyMeshes.Clear(transform, "Trees");

    [ContextMenu("Rebuild Trees")]
    void Build()
    {
        trees.Clear(); sizes.Clear(); leaves.Clear();
        root = LowPolyMeshes.Root(transform, "Trees");
        trunkMat = LowPolyMeshes.Lit(trunkColor);
        pineMat = LowPolyMeshes.Lit(pineColor);
        leafMat = LowPolyMeshes.Lit(leafColors[0]);

        Mesh trunk = LowPolyMeshes.Cylinder(5, 0.12f, 1f);
        Mesh cone = LowPolyMeshes.Cone(6, 0.7f, 2f);
        Mesh blob = LowPolyMeshes.Blob(0.8f, seed);
        var rand = new System.Random(seed);

        for (int k = 0; k < pines + leafy; k++)
        {
            bool isPine = k < pines;
            var tree = new GameObject(isPine ? "Pine" : "Tree") { hideFlags = HideFlags.DontSave };
            tree.layer = gameObject.layer;
            tree.transform.SetParent(root, false);
            tree.transform.localPosition = new Vector3(((float)rand.NextDouble() - 0.5f) * area.x, 0f, ((float)rand.NextDouble() - 0.5f) * area.y);
            tree.transform.localRotation = Quaternion.Euler(0f, (float)rand.NextDouble() * 360f, 0f);
            float size = Mathf.Lerp(sizeRange.x, sizeRange.y, (float)rand.NextDouble());

            LowPolyMeshes.Part("Trunk", tree.transform, trunk, trunkMat);
            if (isPine)
            {
                LowPolyMeshes.Part("Needles", tree.transform, cone, pineMat).transform.localPosition = new Vector3(0f, 0.6f, 0f);
            }
            else
            {
                var crown = LowPolyMeshes.Part("Leaves", tree.transform, blob, leafMat);
                crown.transform.localPosition = new Vector3(0f, 1.3f, 0f);
                leaves.Add(crown.transform);
            }
            trees.Add(tree.transform);
            sizes.Add(size);
        }
        Update();
    }

    void Update()
    {
        if (!seasons || !root || leafColors.Length < 4 || leafSize.Length < 4) return;
        LowPolyMeshes.MatchLayer(root, gameObject.layer);

        LowPolyMeshes.Weight(seasons, out int i, out float t);
        bool bloomToLeaf = i % 4 == 0;
        float mix = bloomToLeaf ? Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.4f, 0.6f, t)) : t;
        LowPolyMeshes.SetColor(leafMat, Color.Lerp(leafColors[i % 4], leafColors[(i + 1) % 4], mix));
        float winter = Mathf.Clamp01(1f - Mathf.Abs(seasons.season - 3f));
        LowPolyMeshes.SetColor(pineMat, Color.Lerp(pineColor, pineSnowColor, winter));

        float crown = Mathf.Lerp(leafSize[i % 4], leafSize[(i + 1) % 4], t) * (bloomToLeaf ? 1f - 0.45f * Mathf.Sin(Mathf.PI * t) : 1f);
        foreach (var l in leaves) if (l) l.localScale = Vector3.one * crown;

        float grow = show ? Mathf.SmoothStep(0.15f, 1f, Mathf.InverseLerp(8f, 30f, show.CurrentTime)) : 1f;
        for (int k = 0; k < trees.Count; k++) if (trees[k]) trees[k].localScale = Vector3.one * sizes[k] * grow;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(area.x, 0.1f, area.y));
    }
}
