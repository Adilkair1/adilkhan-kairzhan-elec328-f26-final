using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class SeasonBirds : MonoBehaviour
{
    public SeasonController seasons;
    public ShowDirector show;
    public Transform viewer;
    public int count = 7;
    public float span = 20f;
    public float flySpeed = 1.4f;
    public float spacing = 0.9f;
    public float flapSpeed = 8f;
    public float size = 1.5f;
    public Color color = new Color32(0x2B, 0x2B, 0x33, 0xFF);

    Transform root;
    Material mat;
    readonly List<Transform> birds = new List<Transform>();
    readonly List<Transform> leftWings = new List<Transform>();
    readonly List<Transform> rightWings = new List<Transform>();

    int ContentLayer
    {
        get
        {
            int layer = LayerMask.NameToLayer("VirtualContent");
            return layer >= 0 ? layer : gameObject.layer;
        }
    }

    void OnEnable() => Build();
    void OnDisable() => LowPolyMeshes.Clear(transform, "Birds");

    [ContextMenu("Rebuild Birds")]
    void Build()
    {
        birds.Clear(); leftWings.Clear(); rightWings.Clear();
        root = LowPolyMeshes.Root(transform, "Birds");
        root.gameObject.layer = ContentLayer;
        mat = LowPolyMeshes.Unlit(color);
        Mesh wing = LowPolyMeshes.Wing();
        for (int k = 0; k < count; k++)
        {
            var bird = new GameObject("Bird") { hideFlags = HideFlags.DontSave };
            bird.layer = ContentLayer;
            bird.transform.SetParent(root, false);
            rightWings.Add(LowPolyMeshes.Part("Right", bird.transform, wing, mat).transform);
            var left = LowPolyMeshes.Part("Left", bird.transform, wing, mat).transform;
            left.localScale = new Vector3(-1f, 1f, 1f);
            leftWings.Add(left);
            birds.Add(bird.transform);
        }
        Update();
    }

    Vector3 EyePosition()
    {
        Transform eye = viewer ? viewer : (Camera.main ? Camera.main.transform : null);
        return eye ? eye.position : Vector3.zero;
    }

    Vector3 FlightRight(Vector3 eye, out Vector3 away)
    {
        away = transform.position - eye;
        away.y = 0f;
        if (away.sqrMagnitude < 1e-4f) away = Vector3.forward;
        away.Normalize();
        return Vector3.Cross(Vector3.up, away);
    }

    void Update()
    {
        if (!seasons || !root) return;
        LowPolyMeshes.MatchLayer(root, ContentLayer);
        LowPolyMeshes.SetColor(mat, color);

        float time = show ? show.CurrentTime : (Application.isPlaying ? Time.time : 0f);
        float visible = (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1.2f, 1.8f, seasons.season))) * (1f - seasons.night);

        Vector3 eye = EyePosition();
        Vector3 right = FlightRight(eye, out Vector3 away);
        float lead = Mathf.Repeat(time * flySpeed, span) - span * 0.5f;
        float scale = size * visible / Mathf.Max(transform.lossyScale.x, 1e-4f);

        for (int k = 0; k < birds.Count; k++)
        {
            if (!birds[k]) continue;
            int row = (k + 1) / 2;
            float side = k % 2 == 0 ? 1f : -1f;
            Vector3 offset = -right * row * spacing + Vector3.up * side * row * spacing * 0.45f + away * side * row * spacing * 0.3f;
            Vector3 bob = Vector3.up * Mathf.Sin(time * 1.3f + k * 1.7f) * 0.12f;
            Vector3 pos = transform.position + right * lead + offset + bob;
            birds[k].position = pos;
            birds[k].rotation = Quaternion.LookRotation(pos - eye);
            birds[k].localScale = Vector3.one * scale;
            float flap = 15f + Mathf.Sin(time * flapSpeed + k * 0.8f) * 30f;
            rightWings[k].localRotation = Quaternion.Euler(0f, 0f, flap);
            leftWings[k].localRotation = Quaternion.Euler(0f, 0f, -flap);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 right = FlightRight(EyePosition(), out Vector3 away);
        Gizmos.DrawLine(transform.position - right * span * 0.5f, transform.position + right * span * 0.5f);
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
}
