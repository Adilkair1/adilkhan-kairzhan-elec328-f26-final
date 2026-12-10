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
    public float runStartTime = 99f;
    public float runEndTime = 132f;
    public float runDuration = 9f;
    public float carveWidth = 0.8f;

    public float CurrentTime { get; private set; }
    int lastRun = -1;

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
        slopeCurve = Curve((0, 0), (92, 0), (99, 1), (150, 1));
    }

    static AnimationCurve Curve(params (float time, float value)[] keys)
    {
        var curve = new AnimationCurve();
        foreach (var k in keys) curve.AddKey(new Keyframe(k.time, k.value, 0f, 0f));
        return curve;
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

        float local = CurrentTime - runStartTime;
        int run = Mathf.FloorToInt(local / runDuration);
        float p = Mathf.SmoothStep(0f, 1f, (local % runDuration) / runDuration);

        Vector3 down = runEnd.position - runStart.position;
        Vector3 across = Vector3.Cross(down, Vector3.up).normalized;
        float carve = Mathf.Sin(p * Mathf.PI * 3f) * carveWidth * (run % 2 == 0 ? 1f : -1f);
        rider.position = Vector3.Lerp(runStart.position, runEnd.position, p) + across * carve;

        float slope = Mathf.Cos(p * Mathf.PI * 3f) * Mathf.PI * 3f * carveWidth * (run % 2 == 0 ? 1f : -1f);
        Vector3 heading = (down + across * slope).normalized;
        Vector3 surfaceUp = Vector3.Cross(heading, across).normalized;
        if (surfaceUp.y < 0f) surfaceUp = -surfaceUp;
        rider.rotation = Quaternion.LookRotation(heading, surfaceUp);

        if (run != lastRun)
        {
            var trail = rider.GetComponent<TrailRenderer>();
            if (trail) trail.Clear();
            lastRun = run;
        }
    }
}
