using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class DuplicateAbility : MonoBehaviour
{
    //ability only original have, because we dont have the duplicate to duplicate you know 
    public PlayerController clonePrefab;
    public PlayerInputRouter router;
    public PlayerController original;
    public float duration = 5f;
    //duplicate object location
    private float spawnDistance = 0.1f;
    public bool sparks;

    private bool _active;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnDuplicate(InputAction.CallbackContext context)
    {
        if (context.performed && !_active && sparks==true) StartCoroutine(DuplicateRoutine());
        //sparks = false;
    }

    // true if 'who' has its feet resting on any collider belonging to 'target'
    bool IsStandingOn(PlayerController who, PlayerController target)
    {
        Collider body = null;
        foreach (Collider c in who.GetComponents<Collider>())
            if (!c.isTrigger) { body = c; break; }
        if (body == null) return false;

        Bounds b = body.bounds;
        // thin slab right at the bottom of the feet
        Vector3 center = new Vector3(b.center.x, b.min.y, b.center.z);
        Vector3 half = new Vector3(b.extents.x * 0.9f, b.size.y * 0.05f, b.extents.z * 0.9f);

        foreach (Collider h in Physics.OverlapBox(center, half, who.transform.rotation, ~0, QueryTriggerInteraction.Ignore))
        {
            // must belong to the clone, and Joy's feet must be above its middle (on top, not beside it)
            if (h.transform.IsChildOf(target.transform) && b.min.y > h.bounds.center.y)
                return true;
        }
        return false;
    }

    IEnumerator DuplicateRoutine()
    {
        _active = true;

        // 1. Spawn the clone
        Vector3 dir = original.transform.forward;
        float dist = spawnDistance;

        if (Physics.Raycast(original.transform.position + Vector3.up * 0.5f, dir, out RaycastHit hit, spawnDistance))
        {
            dist = hit.distance - 0.5f; // stop short of the wall
        }

        Vector3 spawnPos = original.transform.position + dir * Mathf.Max(dist, 0f);
        //Vector3 spawnPos = original.transform.position + original.transform.forward * spawnDistance;

        PlayerController clone = Instantiate( clonePrefab, spawnPos, original.transform.rotation);
        clone.Cam = original.Cam;

        // 2. Freeze the original
        original.rb.linearVelocity = Vector3.zero;
        original.rb.isKinematic = true;

        // 3. Give control to the clone
        router.SetActive(clone);

        yield return new WaitForSeconds(duration);

        // 4. Give control back and clean up
        router.SetActive(original);
        original.rb.isKinematic = false;

        sparks = false;

        // 5. Clone stays for 'duration' seconds, but the timer pauses
        //    while the original Joy is standing on top of it
        float timeLeft = duration;
        while (timeLeft > 0f && clone != null)
        {
            if (!IsStandingOn(original, clone))
                timeLeft -= Time.deltaTime;
            yield return null;
        }

        if (clone != null) Destroy(clone.gameObject);
        _active = false;


    }
}
