using UnityEngine;
//https://www.youtube.com/watch?v=z3dequX5g_E&t=13s semikoder suggests using slope angle and ground surface normal to see if ground is not wall etc, potato uses physics materials to solve I think,
public class GroundCheck : MonoBehaviour
{
    public PlayerController playerController;
    void Awake()
    {
        if (playerController == null)
            playerController = GetComponentInParent<PlayerController>();

        if (playerController == null)
            Debug.LogError("GroundCheck has no PlayerController on " + name, this);
    }


    //public float maxSlopeAngle = 30f;
    // when hit ground, grounded == true
    private void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger) return;   // acid zone, puzzle zones etc. aren't ground
        if (other.gameObject == playerController.gameObject) return;
        playerController.SetGrounded(true);
        if (other.CompareTag("SafeStep")) playerController.safeContacts++;
    }
    // when leave ground, set to false
    private void OnTriggerExit(Collider other)
    {
        if (other.isTrigger) return;
        if (other.gameObject == playerController.gameObject) return;
        playerController.SetGrounded(false);
        if (other.CompareTag("SafeStep"))
            playerController.safeContacts = Mathf.Max(0, playerController.safeContacts - 1);
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.isTrigger) return;
        if (other.gameObject == playerController.gameObject) return;
        playerController.SetGrounded(true);
    }
}
