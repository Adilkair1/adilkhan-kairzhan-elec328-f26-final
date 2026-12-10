using UnityEngine;

[ExecuteAlways]
public class ShowDirector : MonoBehaviour
{
    public SeasonController seasons;
    public RockCover rockCover;
    public SeasonParticles particles;
    public float length = 150f;

    [Tooltip("Outside Play mode, drag this to preview any moment of the show.")]
    [Range(0f, 150f)] public float previewTime = 20f;

    [Header("Winter run: the rider follows the real 45 degree slope")]
    public Transform rider;
    public Transform runStart;
    public Transform runEnd;
    public float runStartTime = 104f;
    public float runEndTime = 130f;
    public float runDuration = 13f;
    public float carveWidth = 1f;
    public float bigRunCarve = 1.5f;
    public float leanAngle = 18f;
    public float surfaceOffset = 0.04f;

    public float CurrentTime { get; private set; }
    int lastRun = -1;
    Vector3[] rockVerts;
    int[] rockTris;

    AnimationCurve seasonCurve, nightCurve, avalancheCurve, revealCurve, growthCurve, burstCurve, splitCurve, slopeCurve;

    void OnValidate() => BuildCurves();

    void BuildCurves()
    {
        seasonCurve = Curve((0, 0), (36, 0), (40, 1), (61, 1), (65, 2), (86, 2), (90, 3), (150, 3));
        nightCurve = Curve((0, 1), (1, 1), (3, 0), (145, 0), (150, 1));
        revealCurve = Curve((0, -0.1f), (1, -0.1f), (9, 1.2f), (150, 1.2f));
        growthCurve = Curve((0, 0.3f), (8, 0.3f), (36, 1), (40, 0.3f), (61, 1), (65, 0.3f), (86, 1), (90, 0.3f), (132, 1), (150, 1));
        avalancheCurve = Curve((0, 0), (132, 0), (140, 1), (150, 1));
        burstCurve = Curve((0, 0), (130, 0), (133, 1), (141, 1), (146, 0), (150, 0));
        splitCurve = Curve((0, 0), (138, 0), (143, 1), (150, 1));
        slopeCurve = Curve((0, 0), (95, 0), (102, 1), (150, 1));
    }

    static AnimationCurve Curve(params (float time, float value)[] keys)
    {
        var curve = new AnimationCurve();
        foreach (var k in keys) curve.AddKey(new Keyframe(k.time, k.value, 0f, 0f));
        return curve;
    }

    [ContextMenu("Apply Recommended Run")]
    void ApplyRecommendedRun()
    {
#if UNITY_EDITOR
        UnityEditor.Undo.RecordObject(this, "Apply Recommended Run");
        if (runStart) UnityEditor.Undo.RecordObject(runStart, "Apply Recommended Run");
        if (runEnd) UnityEditor.Undo.RecordObject(runEnd, "Apply Recommended Run");
#endif
        if (runStart) runStart.position = new Vector3(-11.44f, 7.87f, 12.68f);
        if (runEnd) runEnd.position = new Vector3(-6.34f, 2.88f, 11.11f);
        runStartTime = 104f;
        runEndTime = 130f;
        runDuration = 13f;
        carveWidth = 1f;
        bigRunCarve = 1.5f;
        leanAngle = 18f;
        surfaceOffset = 0.04f;
    }

    void Update()
    {
        if (seasonCurve == null) BuildCurves();

        CurrentTime = Application.isPlaying ? Mathf.Repeat(Time.time, length) : previewTime;

        if (seasons)
        {
            seasons.season = seasonCurve.Evaluate(CurrentTime);
            seasons.night = nightCurve.Evaluate(CurrentTime);
        }
        if (rockCover)
        {
            rockCover.avalanche = avalancheCurve.Evaluate(CurrentTime);
            rockCover.reveal = revealCurve.Evaluate(CurrentTime);
            rockCover.growth = growthCurve.Evaluate(CurrentTime);
            rockCover.split = splitCurve.Evaluate(CurrentTime);
            rockCover.snowSlope = slopeCurve.Evaluate(CurrentTime);
            if (runStart && runEnd)
            {
                rockCover.pisteStart = runStart.position;
                rockCover.pisteEnd = runEnd.position;
            }
        }
        if (particles) particles.burst = burstCurve.Evaluate(CurrentTime);

        UpdateRider();
    }

    void UpdateRider()
    {
        if (!rider || !runStart || !runEnd) return;

        bool running = CurrentTime >= runStartTime && CurrentTime < runEndTime;
        if (rider.gameObject.activeSelf != running) rider.gameObject.SetActive(running);
        if (!running) return;

        float duration = Mathf.Max(runDuration, 0.1f);
        int runs = Mathf.Max(1, Mathf.RoundToInt((runEndTime - runStartTime) / duration));
        float local = CurrentTime - runStartTime;
        int run = Mathf.Min(Mathf.FloorToInt(local / duration), runs - 1);
        float p = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((local - run * duration) / duration));
        float sign = run % 2 == 0 ? 1f : -1f;
        float width = carveWidth * (runs > 1 && run == runs - 1 ? bigRunCarve : 1f) * sign;

        Vector3 down = runEnd.position - runStart.position;
        Vector3 across = Vector3.Cross(down, Vector3.up).normalized;
        float wave = Mathf.Sin(p * Mathf.PI * 3f);
        Vector3 pos = Vector3.Lerp(runStart.position, runEnd.position, p) + across * wave * width;

        float slope = Mathf.Cos(p * Mathf.PI * 3f) * Mathf.PI * 3f * width;
        Vector3 heading = (down + across * slope).normalized;
        Vector3 surfaceUp = Vector3.Cross(heading, across).normalized;
        if (surfaceUp.y < 0f) surfaceUp = -surfaceUp;

        if (SnapToRock(ref pos, surfaceUp)) pos += surfaceUp * surfaceOffset;
        rider.position = pos;
        rider.rotation = Quaternion.LookRotation(heading, surfaceUp) * Quaternion.Euler(0f, 0f, -wave * leanAngle * sign);

        if (run != lastRun)
        {
            foreach (var trail in rider.GetComponentsInChildren<TrailRenderer>(true)) trail.Clear();
            lastRun = run;
        }
    }

    bool SnapToRock(ref Vector3 pos, Vector3 up)
    {
        if (!rockCover) return false;
        var filter = rockCover.GetComponent<MeshFilter>();
        if (!filter || !filter.sharedMesh || !filter.sharedMesh.isReadable) return false;
        if (rockVerts == null || rockTris == null)
        {
            rockVerts = filter.sharedMesh.vertices;
            rockTris = filter.sharedMesh.triangles;
        }

        Transform rock = filter.transform;
        Vector3 origin = pos + up * 3f;
        Vector3 dir = -up;
        bool found = false;
        float best = 0f;
        for (int k = 0; k + 2 < rockTris.Length; k += 3)
        {
            Vector3 a = rock.TransformPoint(rockVerts[rockTris[k]]);
            Vector3 b = rock.TransformPoint(rockVerts[rockTris[k + 1]]);
            Vector3 c = rock.TransformPoint(rockVerts[rockTris[k + 2]]);
            Vector3 e1 = b - a;
            Vector3 e2 = c - a;
            Vector3 pv = Vector3.Cross(dir, e2);
            float det = Vector3.Dot(e1, pv);
            if (Mathf.Abs(det) < 1e-6f) continue;
            float inv = 1f / det;
            Vector3 s = origin - a;
            float u = Vector3.Dot(s, pv) * inv;
            if (u < 0f || u > 1f) continue;
            Vector3 q = Vector3.Cross(s, e1);
            float v = Vector3.Dot(dir, q) * inv;
            if (v < 0f || u + v > 1f) continue;
            float dist = Vector3.Dot(e2, q) * inv;
            if (dist > 0f && (!found || dist < best))
            {
                best = dist;
                found = true;
            }
        }
        if (!found) return false;
        pos = origin + dir * best;
        return true;
    }
}
