using UnityEngine;

[ExecuteAlways]
public class RiderLook : MonoBehaviour
{
    public float size = 1.2f;
    public Color jacket = new Color32(0xE8, 0x45, 0x3C, 0xFF);
    public Color pants = new Color32(0x2B, 0x2B, 0x33, 0xFF);
    public Color helmet = new Color32(0xF2, 0xF2, 0xF2, 0xFF);
    public Color skis = new Color32(0xFF, 0xD2, 0x3F, 0xFF);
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

        Material jacketMat = LowPolyMeshes.Lit(jacket, 0.3f);
        Material pantsMat = LowPolyMeshes.Lit(pants, 0.2f);
        Material helmetMat = LowPolyMeshes.Lit(helmet, 0.6f);
        Material skiMat = LowPolyMeshes.Lit(skis, 0.5f);

        Mesh box = LowPolyMeshes.Box();
        Mesh limb = LowPolyMeshes.Cylinder(6, 0.05f, 1f);
        Mesh body = LowPolyMeshes.Cylinder(6, 0.14f, 1f);
        Mesh head = LowPolyMeshes.Blob(0.11f, 5);

        for (int side = -1; side <= 1; side += 2)
        {
            var ski = LowPolyMeshes.Part("Ski", root, box, skiMat).transform;
            ski.localPosition = new Vector3(side * 0.1f, 0.02f, 0.05f);
            ski.localScale = new Vector3(0.07f, 0.025f, 1.1f);

            var leg = LowPolyMeshes.Part("Leg", root, limb, pantsMat).transform;
            leg.localPosition = new Vector3(side * 0.1f, 0.04f, 0f);
            leg.localRotation = Quaternion.Euler(20f, 0f, 0f);
            leg.localScale = new Vector3(1f, 0.45f, 1f);

            var pole = LowPolyMeshes.Part("Pole", root, limb, pantsMat).transform;
            pole.localPosition = new Vector3(side * 0.28f, 0.05f, -0.25f);
            pole.localRotation = Quaternion.Euler(-25f, 0f, side * -10f);
            pole.localScale = new Vector3(0.35f, 0.75f, 0.35f);
        }

        var torso = LowPolyMeshes.Part("Torso", root, body, jacketMat).transform;
        torso.localPosition = new Vector3(0f, 0.45f, 0.08f);
        torso.localRotation = Quaternion.Euler(30f, 0f, 0f);
        torso.localScale = new Vector3(1f, 0.42f, 1f);

        var helmetPart = LowPolyMeshes.Part("Head", root, head, helmetMat).transform;
        helmetPart.localPosition = new Vector3(0f, 0.9f, 0.32f);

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
        main.startSize = new ParticleSystem.MinMaxCurve(0.04f * size, 0.1f * size);
        main.startColor = new ParticleSystem.MinMaxGradient(Color.white, new Color(0.85f, 0.92f, 1f));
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
