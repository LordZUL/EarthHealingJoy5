using UnityEngine;

public class AcidZone : MonoBehaviour
{
    public DuplicateAbility duplicateAbility;
    private void OnTriggerEnter(Collider other)
    {
        PlayerController p = GetOriginal(other);
        if (p != null) p.acidContacts++;
    }
    private void OnTriggerExit(Collider other)
    {
        PlayerController p = GetOriginal(other);
        if (p != null) p.acidContacts = Mathf.Max(0, p.acidContacts - 1);
    }

    PlayerController GetOriginal(Collider other)
    {
        if (other.isTrigger) return null;   // count Joy's body, not her GroundCheck
        PlayerController p = other.GetComponentInParent<PlayerController>();
        if (p == null || p != duplicateAbility.original) return null;   // only the original
        return p;
    }
}
