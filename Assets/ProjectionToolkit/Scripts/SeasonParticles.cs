using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(ParticleSystem))]
public class SeasonParticles : MonoBehaviour
{
    [System.Serializable]
    public class ParticlePreset
    {
        public string name;
        public Color colorA;
        public Color colorB;
        public float size;
        public float rate;
        public float gravity;   
        public float noise;     
    }

    public SeasonController seasons;
    [Range(0f, 1f)] public float burst = 0f;
    public ParticlePreset[] presets = new ParticlePreset[4];

    ParticleSystem ps;

    void Reset() => ApplyRecommendedPresets();

    [ContextMenu("Apply Recommended Presets")]
    void ApplyRecommendedPresets()
    {
        presets = new[]
        {
            new ParticlePreset { name = "Spring petals",    colorA = Hex("#F7A1C4"), colorB = Hex("#FFFFFF"), size = 0.5f,  rate = 25,  gravity = 0.03f,  noise = 0.5f },
            new ParticlePreset { name = "Summer fireflies", colorA = Hex("#FFE27A"), colorB = Hex("#FFF6C8"), size = 0.3f,  rate = 25,  gravity = -0.03f, noise = 0.7f },
            new ParticlePreset { name = "Fall leaves",      colorA = Hex("#E07A2E"), colorB = Hex("#C9452B"), size = 0.6f,  rate = 30,  gravity = 0.1f,   noise = 0.6f },
            new ParticlePreset { name = "Winter snow",      colorA = Hex("#FFFFFF"), colorB = Hex("#DDE8FF"), size = 0.25f, rate = 120, gravity = 0.08f,  noise = 0.3f },
        };
    }

    static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }

    void Update()
    {
        if (!seasons || presets == null || presets.Length < 4) return;
        if (!ps) ps = GetComponent<ParticleSystem>();

        int i = Mathf.FloorToInt(Mathf.Clamp(seasons.season, 0f, 4f));
        float t = Mathf.Clamp01(seasons.season - i);
        ParticlePreset a = presets[i % 4];
        ParticlePreset b = presets[(i + 1) % 4];

        float size = Mathf.Lerp(a.size, b.size, t);

        var main = ps.main;
        main.startColor = new ParticleSystem.MinMaxGradient(Color.Lerp(a.colorA, b.colorA, t), Color.Lerp(a.colorB, b.colorB, t));
        main.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size * 1.4f);
        main.gravityModifier = Mathf.Lerp(a.gravity, b.gravity, t) * (1f + 2f * burst);

        var emission = ps.emission;
        emission.rateOverTime = Mathf.Lerp(a.rate, b.rate, t) * (1f + 9f * burst) * (1f - seasons.night);  

        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = Mathf.Lerp(a.noise, b.noise, t);
    }
}