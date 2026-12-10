using UnityEngine;

[ExecuteAlways]
public class SeasonLake : MonoBehaviour
{
    public SeasonController seasons;
    public float radius = 4f;
    public int segments = 20;
    public int seed = 3;
    public Color[] colors =
    {
        new Color32(0x7E, 0xC8, 0xE3, 0xFF),
        new Color32(0x1F, 0x78, 0xC8, 0xFF),
        new Color32(0x5C, 0x7F, 0x99, 0xFF),
        new Color32(0xE6, 0xF2, 0xFA, 0xFF)
    };
    public float[] smoothness = { 0.9f, 0.95f, 0.8f, 0.4f };

    Transform root;
    Material water;

    void OnEnable() => Build();
    void OnDisable() => LowPolyMeshes.Clear(transform, "Lake");

    [ContextMenu("Rebuild Lake")]
    void Build()
    {
        root = LowPolyMeshes.Root(transform, "Lake");
        water = LowPolyMeshes.Lit(colors[0], smoothness[0]);
        LowPolyMeshes.Part("Water", root, LowPolyMeshes.Disc(segments, radius, 0.15f, seed), water).transform.localPosition = new Vector3(0f, 0.02f, 0f);
        Update();
    }

    void Update()
    {
        if (!seasons || !root || colors.Length < 4 || smoothness.Length < 4) return;
        LowPolyMeshes.MatchLayer(root, gameObject.layer);
        LowPolyMeshes.Weight(seasons, out int i, out float t);
        LowPolyMeshes.SetColor(water, Color.Lerp(colors[i % 4], colors[(i + 1) % 4], t));
        water.SetFloat("_Smoothness", Mathf.Lerp(smoothness[i % 4], smoothness[(i + 1) % 4], t));
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
