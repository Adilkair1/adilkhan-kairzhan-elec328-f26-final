using UnityEngine;

[ExecuteAlways]
public class RiderLook : MonoBehaviour
{
    public float size = 1.2f;
    public float stance = 28f;
    public Color jacket = new Color32(0xE8, 0x45, 0x3C, 0xFF);
    public Color pants = new Color32(0x2B, 0x2B, 0x33, 0xFF);
    public Color helmet = new Color32(0xF2, 0xF2, 0xF2, 0xFF);
    public Color skis = new Color32(0xFF, 0xD2, 0x3F, 0xFF);
    public Color trackColor = new Color32(0x8C, 0xA3, 0xC4, 0xFF);
    public float trackWidth = 0.3f;
    public bool hideOriginal = true;
    public float sprayRate = 80f;

    Transform root;

    void OnEnable() => Build();
    void OnDisable() => LowPolyMeshes.Clear(transform, "Skier");

    [ContextMenu("Rebuild Skier")]
    void Build()
    {
        root = LowPolyMeshes.Root(transform, "Skier");
        root.localScale = Vector3.one * size / Mathf.Max(transform.lossyScale.x, 1e-4f);

        var original = GetComponent<MeshRenderer>();
        if (original) original.enabled = !hideOriginal;
        var oldTrail = GetComponent<TrailRenderer>();
        if (oldTrail) oldTrail.enabled = false;

        Material jacketMat = LowPolyMeshes.Lit(jacket, 0.3f);
        Material pantsMat = LowPolyMeshes.Lit(pants, 0.2f);
        Material helmetMat = LowPolyMeshes.Lit(helmet, 0.6f);
        Material skiMat = LowPolyMeshes.Lit(skis, 0.5f);
        Material poleMat = LowPolyMeshes.Lit(new Color(0.12f, 0.12f, 0.15f), 0.4f);

        Mesh box = LowPolyMeshes.Box();
        Mesh limb = LowPolyMeshes.Cylinder(6, 0.06f, 1f);
        Mesh body = LowPolyMeshes.Cylinder(6, 0.15f, 1f);
        Mesh head = LowPolyMeshes.Blob(0.11f, 5);

        for (int side = -1; side <= 1; side += 2)
        {
            var ski = LowPolyMeshes.Part("Ski", root, box, skiMat).transform;
            ski.localPosition = new Vector3(side * 0.1f, 0.02f, 0.08f);
            ski.localScale = new Vector3(0.1f, 0.03f, 1.2f);
        }

        var pivot = new GameObject("Body") { hideFlags = HideFlags.DontSave };
        pivot.layer = gameObject.layer;
        pivot.transform.SetParent(root, false);
        pivot.transform.localPosition = new Vector3(0f, 0.04f, 0f);
        pivot.transform.localRotation = Quaternion.Euler(-stance, 0f, 0f);
        Transform bodyRoot = pivot.transform;

        for (int side = -1; side <= 1; side += 2)
        {
            var leg = LowPolyMeshes.Part("Leg", bodyRoot, limb, pantsMat).transform;
            leg.localPosition = new Vector3(side * 0.1f, 0f, 0f);
            leg.localRotation = Quaternion.Euler(12f, 0f, 0f);
            leg.localScale = new Vector3(1.35f, 0.42f, 1.35f);

            var arm = LowPolyMeshes.Part("Arm", bodyRoot, limb, jacketMat).transform;
            arm.localPosition = new Vector3(side * 0.17f, 0.74f, 0.16f);
            arm.localRotation = Quaternion.Euler(130f, 0f, side * -12f);
            arm.localScale = new Vector3(0.85f, 0.32f, 0.85f);

            var pole = LowPolyMeshes.Part("Pole", bodyRoot, limb, poleMat).transform;
            pole.localPosition = new Vector3(side * 0.24f, 0.54f, 0.4f);
            pole.localRotation = Quaternion.Euler(235f, 0f, side * -6f);
            pole.localScale = new Vector3(0.3f, 0.7f, 0.3f);
        }

        var torso = LowPolyMeshes.Part("Torso", bodyRoot, body, jacketMat).transform;
        torso.localPosition = new Vector3(0f, 0.39f, 0.07f);
        torso.localRotation = Quaternion.Euler(15f, 0f, 0f);
        torso.localScale = new Vector3(1f, 0.4f, 1f);

        var helmetPart = LowPolyMeshes.Part("Head", bodyRoot, head, helmetMat).transform;
        helmetPart.localPosition = new Vector3(0f, 0.87f, 0.2f);

        var trackGo = new GameObject("Track") { hideFlags = HideFlags.DontSave };
        trackGo.layer = gameObject.layer;
        trackGo.transform.SetParent(root, false);
        trackGo.transform.localPosition = new Vector3(0f, 0.02f, 0f);
        trackGo.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
        var track = trackGo.AddComponent<TrailRenderer>();
        track.time = 30f;
        track.minVertexDistance = 0.05f;
        track.alignment = LineAlignment.TransformZ;
        track.widthMultiplier = trackWidth * size;
        track.widthCurve = AnimationCurve.Linear(0f, 1f, 1f, 0.7f);
        track.startColor = Color.white;
        track.endColor = Color.white;
        track.numCapVertices = 2;
        track.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        track.receiveShadows = false;
        var trackMat = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { hideFlags = HideFlags.DontSave };
        trackMat.SetColor("_BaseColor", trackColor);
        track.sharedMaterial = trackMat;
        track.Clear();

        var sprayGo = new GameObject("Spray") { hideFlags = HideFlags.DontSave };
        sprayGo.layer = gameObject.layer;
        sprayGo.transform.SetParent(root, false);
        sprayGo.transform.localPosition = new Vector3(0f, 0.05f, -0.5f);
        sprayGo.transform.localRotation = Quaternion.Euler(-30f, 180f, 0f);
        var spray = sprayGo.AddComponent<ParticleSystem>();
        spray.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = spray.main;
        main.startLifetime = 0.6f;
        main.startSpeed = new ParticleSystem.MinMaxCurve(1f, 2.5f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.05f * size, 0.12f * size);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.78f, 0.86f, 0.98f), new Color(0.62f, 0.74f, 0.9f));
        main.gravityModifier = 0.6f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 400;
        var emission = spray.emission;
        emission.rateOverTime = sprayRate;
        var shape = spray.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 30f;
        shape.radius = 0.1f;
        var renderer = sprayGo.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")) { hideFlags = HideFlags.DontSave };
        spray.Play();
    }

    void Update()
    {
        LowPolyMeshes.MatchLayer(root, gameObject.layer);
    }
}
