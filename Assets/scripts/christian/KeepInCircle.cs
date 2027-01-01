using UnityEngine;

public class KeepInCircle : MonoBehaviour
{
    public Transform center;   // drag pSphere11 or the floor disc here
    public float radius = 5f;  // adjust to fit the edge

    Rigidbody rb;

    void Awake() => rb = GetComponent<Rigidbody>();

    void FixedUpdate()
    {
        Vector3 offset = rb.position - center.position;
        offset.y = 0f;
        Debug.Log($"{name}: {offset.magnitude} / {radius}");
        if (offset.magnitude <= radius) return;

        Vector3 dir = offset.normalized;
        rb.position -= dir * (offset.magnitude - radius);

        float outward = Vector3.Dot(rb.linearVelocity, dir);
        if (outward > 0f) rb.linearVelocity -= dir * outward;
    }

    void OnDrawGizmosSelected()
    {
        if (center == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(center.position, radius);
    }
}
