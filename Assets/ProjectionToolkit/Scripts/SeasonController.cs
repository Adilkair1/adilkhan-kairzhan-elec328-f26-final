using UnityEngine;

[ExecuteAlways]
public class SeasonController : MonoBehaviour
{
    [System.Serializable]
    public class SeasonPreset
    {
        public string name;
        public Color sky;
        public Color sunColor;
        public float sunIntensity;
        public Color peaks;
        public Color slopes;
        public Color farRange;
        public Color ground;
        public float sunHeight = 30f;
    }

    [Header("My timeline animations of 4 seasons")]
    [Range(0f, 4f)] public float season = 0f;
    [Range(0f, 1f)] public float night = 0f; //darker intro as 1

    [Header("What I actually change for each seaeson")]
    public Camera userCamera;
    public Light sunLight;
    public Material peaksMaterial; //different for each season and will try to make it visible and distinguishable
    public Material slopesMaterial;
    public Material farMaterial;
    public Material groundMaterial;
    public Transform sunDisc;
    public float sunTravel = 0.4f;

    [Header("Spring, Summer, Fall, Winter")]
    public SeasonPreset[] presets = new SeasonPreset[4];

    [SerializeField, HideInInspector] Vector3 sunDiscBase;
    [SerializeField, HideInInspector] bool sunDiscBaseSet;

    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

    public int SeasonIndex => Mathf.FloorToInt(Mathf.Repeat(season, 4f));
    public float SeasonBlend => season - Mathf.Floor(season);

    void Reset()
    {
        presets = new[]
        {
            P("Spring", "#8EC5EA", "#FFF1D6", 1.1f, "#E8F3E0", "#6E9C78", "#8DB59A", "#9CCB7A"),
            P("Summer", "#4FA3E8", "#FFE7A8", 1.4f, "#7FB069", "#4F7F5A", "#7FA88A", "#86C060"),
            P("Fall",   "#F2B27A", "#FFB46B", 1.1f, "#E0A040", "#B5652F", "#B88060", "#C98A3E"),
            P("Winter", "#9FB8D3", "#DDE8FF", 0.8f, "#F4F8FB", "#6C849E", "#7E95B0", "#EEF3F7"),
        };
    }

    [ContextMenu("Apply Recommended Presets")]
    void ApplyRecommendedPresets()
    {
        presets = new[]
        {
            P("Spring", "#A8D8F0", "#FFE9C7", 1.15f, "#F2F6F2", "#8CC07A", "#9FB8C8", "#A6D98A", 25f),
            P("Summer", "#3D8FE0", "#FFF3B0", 1.5f,  "#9A9481", "#4A7A52", "#7F9BB0", "#6DB84A", 60f),
            P("Fall",   "#A9C4DD", "#FFC890", 1.05f, "#B8956A", "#8E5A3A", "#A9A3A6", "#A3844A", 20f),
            P("Winter", "#9DB4CC", "#DCE6FF", 0.75f, "#FFFFFF", "#7F93AA", "#B8C6D6", "#F2F6FA", 10f),
        };
    }

    static SeasonPreset P(string n, string sky, string sun, float si, string pk, string sl, string far, string gr, float height = 30f)
    {
        return new SeasonPreset { name = n, sky = Hex(sky), sunColor = Hex(sun), sunIntensity = si,
                                  peaks = Hex(pk), slopes = Hex(sl), farRange = Hex(far), ground = Hex(gr), sunHeight = height };
    }

    static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }

    void Update()
    {
        if (presets == null || presets.Length < 4) return;

        int i = Mathf.FloorToInt(Mathf.Clamp(season, 0f, 4f));
        float t = Mathf.Clamp01(season - i);
        SeasonPreset a = presets[i % 4];
        SeasonPreset b = presets[(i + 1) % 4];

        float dark = 1f - night;   // night = 1 makes everything black

        if (userCamera) userCamera.backgroundColor = Color.Lerp(a.sky, b.sky, t) * dark;
        if (sunLight)
        {
            sunLight.color = Color.Lerp(a.sunColor, b.sunColor, t);
            sunLight.intensity = Mathf.Lerp(a.sunIntensity, b.sunIntensity, t) * Mathf.Lerp(0.05f, 1f, dark);
            Vector3 e = sunLight.transform.eulerAngles;
            sunLight.transform.rotation = Quaternion.Euler(Mathf.Lerp(a.sunHeight, b.sunHeight, t), e.y, e.z);
        }
        if (sunDisc)
        {
            if (!sunDiscBaseSet) { sunDiscBase = sunDisc.localPosition; sunDiscBaseSet = true; }
            float height = Mathf.Lerp(a.sunHeight, b.sunHeight, t) - 30f;
            sunDisc.localPosition = sunDiscBase + Vector3.up * height * sunTravel;
        }
        Set(peaksMaterial,  Color.Lerp(a.peaks,    b.peaks,    t));
        Set(slopesMaterial, Color.Lerp(a.slopes,   b.slopes,   t));
        Set(farMaterial,    Color.Lerp(a.farRange, b.farRange, t));
        Set(groundMaterial, Color.Lerp(a.ground,   b.ground,   t));
    }

    static void Set(Material m, Color c)
    {
        if (m && m.HasProperty(BaseColor)) m.SetColor(BaseColor, c);
    }
}
