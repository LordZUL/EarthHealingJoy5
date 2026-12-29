using UnityEngine;

public class JoyCollision : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        if (!collision.gameObject.CompareTag("clone")) return;
    }
}
