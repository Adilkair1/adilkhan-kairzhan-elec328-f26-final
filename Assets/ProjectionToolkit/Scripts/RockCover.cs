using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(Renderer))]
public class RockCover : MonoBehaviour
{
    [System.Serializable]
    public class CoverPreset
    {
        public string name;
        public Color color;
        [Range(0f, 1f)] public float amount;
        public bool fromBottom;
        [Range(0f, 1f)] public float sparkle;
        [Range(0f, 1f)] public float flowers;
        [Range(0f, 1f)] public float variety;
    }

    public SeasonController seasons;
    [Range(0f, 1f)] public float avalanche = 0f;
    public float reveal = 2f;
    [Range(0f, 1f)] public float split = 0f;
    public Transform viewer;
    public Color[] splitColors =
    {
        new Color32(0xF4, 0xA7, 0xC6, 0xFF),
        new Color32(0x4E, 0x9A, 0x3C, 0xFF),
        new Color32(0xD9, 0x77, 0x2B, 0xFF),
        new Color32(0xF4, 0xF8, 0xFB, 0xFF)
    };
    [Range(0f, 1f)] public float growth = 1f;
    [Range(0f, 1f)] public float snowSlope = 0f;
    public float pisteWidth = 1.9f;
    public Vector3 splitEdges = new Vector3(0.35f, 0.515f, 0.675f);
    [HideInInspector] public Vector3 pisteStart;
    [HideInInspector] public Vector3 pisteEnd;
    public CoverPreset[] presets = new CoverPreset[4];

    Renderer rend;
    Vector3[] verts;
    MaterialPropertyBlock block;

    static readonly int ColorId = Shader.PropertyToID("_CoverColor");
    static readonly int AmountId = Shader.PropertyToID("_Amount");
    static readonly int MinYId = Shader.PropertyToID("_MinY");
    static readonly int MaxYId = Shader.PropertyToID("_MaxY");
    static readonly int FromBottomId = Shader.PropertyToID("_FromBottom");
    static readonly int SparkleId = Shader.PropertyToID("_Sparkle");
    static readonly int FlowersId = Shader.PropertyToID("_Flowers");
    static readonly int VarietyId = Shader.PropertyToID("_Variety");
    static readonly int RevealId = Shader.PropertyToID("_Reveal");
    static readonly int SplitId = Shader.PropertyToID("_Split");
    static readonly int SplitAxisId = Shader.PropertyToID("_SplitAxis");
    static readonly int SplitMinId = Shader.PropertyToID("_SplitMin");
    static readonly int SplitMaxId = Shader.PropertyToID("_SplitMax");
    static readonly int SplitEdgesId = Shader.PropertyToID("_SplitEdges");
    static readonly int NightId = Shader.PropertyToID("_Night");
    static readonly int PisteId = Shader.PropertyToID("_Piste");
    static readonly int PisteWidthId = Shader.PropertyToID("_PisteWidth");
    static readonly int RunAId = Shader.PropertyToID("_RunA");
    static readonly int RunBId = Shader.PropertyToID("_RunB");
    static readonly int AvalancheId = Shader.PropertyToID("_Avalanche");
    static readonly int[] SplitColorIds =
    {
        Shader.PropertyToID("_SplitA"), Shader.PropertyToID("_SplitB"),
        Shader.PropertyToID("_SplitC"), Shader.PropertyToID("_SplitD")
    };

    void Reset() => ApplyRecommendedPresets();

    [ContextMenu("Apply Recommended Presets")]
    void ApplyRecommendedPresets()
    {
        presets = new[]
        {
            new CoverPreset { name = "Spring moss",   color = Hex("#6FAF5A"), amount = 0.2f,  fromBottom = true,  sparkle = 0f, flowers = 1f },
            new CoverPreset { name = "Summer grass",  color = Hex("#4E9A3C"), amount = 0.1f,  fromBottom = true,  sparkle = 0f, flowers = 0.4f },
            new CoverPreset { name = "Fall leaves",   color = Hex("#B07A3E"), amount = 0.22f, fromBottom = true,  sparkle = 0f, flowers = 0f, variety = 1f },
            new CoverPreset { name = "Winter snow",   color = Hex("#F4F8FB"), amount = 0.4f,  fromBottom = true,  sparkle = 1f, flowers = 0f },
        };
    }

    static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }

    void Update()
    {
        if (!seasons || presets == null || presets.Length < 4) return;
        if (!rend) rend = GetComponent<Renderer>();
        if (block == null) block = new MaterialPropertyBlock();

        int i = Mathf.FloorToInt(Mathf.Clamp(seasons.season, 0f, 4f));
        float t = Mathf.Clamp01(seasons.season - i);
        CoverPreset a = presets[i % 4];
        CoverPreset b = presets[(i + 1) % 4];

        float amount;
        bool fromBottom;
        if (a.fromBottom == b.fromBottom)
        {
            amount = Mathf.Lerp(a.amount, b.amount, t);
            fromBottom = a.fromBottom;
        }
        else if (t < 0.5f)
        {
            amount = a.amount * (1f - 2f * t);
            fromBottom = a.fromBottom;
        }
        else
        {
            amount = b.amount * (2f * t - 1f);
            fromBottom = b.fromBottom;
        }

        Color color = Color.Lerp(a.color, b.color, t);
        float sparkle = Mathf.Lerp(a.sparkle, b.sparkle, t);
        float flowers = Mathf.Lerp(a.flowers, b.flowers, t);
        float variety = Mathf.Lerp(a.variety, b.variety, t);
        amount *= growth;
        color = Color.Lerp(color, Color.white, avalanche);
        color *= 1f - seasons.night;

        Bounds rock = rend.bounds;
        rend.GetPropertyBlock(block);
        block.SetColor(ColorId, color);
        block.SetFloat(AmountId, amount);
        block.SetFloat(MinYId, rock.min.y);
        block.SetFloat(MaxYId, rock.max.y);
        block.SetFloat(FromBottomId, fromBottom ? 1f : 0f);
        block.SetFloat(SparkleId, sparkle);
        block.SetFloat(FlowersId, flowers);
        block.SetFloat(VarietyId, variety);
        block.SetFloat(RevealId, reveal);
        block.SetFloat(NightId, seasons.night);
        block.SetFloat(PisteId, snowSlope);
        block.SetFloat(PisteWidthId, pisteWidth);
        block.SetVector(RunAId, pisteStart);
        block.SetVector(RunBId, pisteEnd);
        block.SetFloat(AvalancheId, avalanche);
        block.SetVector(SplitEdgesId, splitEdges);

        Vector3 right = viewer ? viewer.right : Vector3.right;
        Vector2 axis = new Vector2(right.x, right.z).normalized;
        float lo = float.MaxValue, hi = float.MinValue;
        if (verts == null)
        {
            var filter = GetComponent<MeshFilter>();
            if (filter && filter.sharedMesh && filter.sharedMesh.isReadable) verts = filter.sharedMesh.vertices;
        }
        if (verts == null)
        {
            lo = rock.min.x * axis.x + rock.min.z * axis.y;
            hi = rock.max.x * axis.x + rock.max.z * axis.y;
            if (lo > hi) { float tmp = lo; lo = hi; hi = tmp; }
        }
        else
        {
            foreach (var v in verts)
            {
                Vector3 w = transform.TransformPoint(v);
                float d = w.x * axis.x + w.z * axis.y;
                lo = Mathf.Min(lo, d);
                hi = Mathf.Max(hi, d);
            }
        }
        block.SetFloat(SplitId, split);
        block.SetVector(SplitAxisId, new Vector4(axis.x, axis.y, 0f, 0f));
        block.SetFloat(SplitMinId, lo);
        block.SetFloat(SplitMaxId, hi);
        for (int k = 0; k < 4 && k < splitColors.Length; k++) block.SetColor(SplitColorIds[k], splitColors[k]);
        rend.SetPropertyBlock(block);
    }
}
