using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class CloneSensor : MonoBehaviour
{
    public Collider[] walls;
    BoxCollider box;

    void Awake() => box = GetComponent<BoxCollider>();

    void FixedUpdate()
    {
        Vector3 s = transform.lossyScale;
        Vector3 half = Vector3.Scale(box.size, new Vector3(Mathf.Abs(s.x), Mathf.Abs(s.y), Mathf.Abs(s.z))) * 0.5f;
        bool inside = false;

        foreach (Collider c in Physics.OverlapBox(transform.TransformPoint(box.center), half, transform.rotation, ~0, QueryTriggerInteraction.Collide))
        {
            Rigidbody rb = c.attachedRigidbody;
            if (c.CompareTag("clone") || (rb != null && rb.CompareTag("clone"))) inside = true;
        }

        foreach (Collider w in walls)
            if (w != null) w.enabled = !inside;
    }
}