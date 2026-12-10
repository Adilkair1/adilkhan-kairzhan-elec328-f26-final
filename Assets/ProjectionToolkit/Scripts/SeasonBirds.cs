using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class SeasonBirds : MonoBehaviour
{
    public SeasonController seasons;
    public ShowDirector show;
    public Transform viewer;
    public int count = 7;
    public float radius = 5f;
    public float speed = 0.25f;
    public float flapSpeed = 8f;
    public float size = 1.5f;
    public Color color = new Color32(0x2B, 0x2B, 0x33, 0xFF);

    Transform root;
    Material mat;
    readonly List<Transform> birds = new List<Transform>();
    readonly List<Transform> leftWings = new List<Transform>();
    readonly List<Transform> rightWings = new List<Transform>();

    void OnEnable() => Build();
    void OnDisable() => LowPolyMeshes.Clear(transform, "Birds");

    [ContextMenu("Rebuild Birds")]
    void Build()
    {
        birds.Clear(); leftWings.Clear(); rightWings.Clear();
        root = LowPolyMeshes.Root(transform, "Birds");
        mat = LowPolyMeshes.Unlit(color);
        Mesh wing = LowPolyMeshes.Wing();
        for (int k = 0; k < count; k++)
        {
            var bird = new GameObject("Bird") { hideFlags = HideFlags.DontSave };
            bird.layer = gameObject.layer;
            bird.transform.SetParent(root, false);
            rightWings.Add(LowPolyMeshes.Part("Right", bird.transform, wing, mat).transform);
            var left = LowPolyMeshes.Part("Left", bird.transform, wing, mat).transform;
            left.localScale = new Vector3(-1f, 1f, 1f);
            leftWings.Add(left);
            birds.Add(bird.transform);
        }
        Update();
    }

    void Update()
    {
        if (!seasons || !root) return;
        LowPolyMeshes.MatchLayer(root, gameObject.layer);
        LowPolyMeshes.SetColor(mat, color);

        float time = show ? show.CurrentTime : (Application.isPlaying ? Time.time : 0f);
        float visible = (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1.2f, 1.8f, seasons.season))) * (1f - seasons.night);

        for (int k = 0; k < birds.Count; k++)
        {
            if (!birds[k]) continue;
            float angle = time * speed + k * 0.35f;
            float r = radius * (0.85f + 0.05f * (k % 4));
            birds[k].localPosition = new Vector3(Mathf.Cos(angle) * r, Mathf.Sin(time * 0.7f + k) * 0.5f, Mathf.Sin(angle) * r);
            Transform eye = viewer ? viewer : (Camera.main ? Camera.main.transform : null);
            if (eye) birds[k].rotation = Quaternion.LookRotation(birds[k].position - eye.position);
            birds[k].localScale = Vector3.one * size * visible;
            float flap = 15f + Mathf.Sin(time * flapSpeed + k) * 30f;
            rightWings[k].localRotation = Quaternion.Euler(0f, 0f, flap);
            leftWings[k].localRotation = Quaternion.Euler(0f, 0f, -flap);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
