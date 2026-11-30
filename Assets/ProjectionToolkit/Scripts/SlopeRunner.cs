using UnityEngine;

public class SlopeRunner : MonoBehaviour
{
    public Vector3 startLocal = new Vector3(-6f, 10f, 14f);
    public Vector3 endLocal = new Vector3(6f, 1f, 4f);
    public float duration = 4f;

    void Update()
    {
        float t = Mathf.PingPong(Time.time / duration, 1f);
        transform.localPosition = Vector3.Lerp(startLocal, endLocal, Mathf.SmoothStep(0f, 1f, t));
    }
}