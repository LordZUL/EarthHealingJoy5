using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.InputSystem;
//I used this link to make physics based controller (rigidbody) because the unity playercontroller is supposedly bad for physics based stuff https://youtu.be/1LtePgzeqjQ?si=E5nXp3k1kET3WuBu
//Improvement to rigidbody: https://www.youtube.com/watch?v=z3dequX5g_E&t=13s I updated this code according to suggestions from Semikoder on YouTube
// Rotation to character: https://www.youtube.com/watch?v=xHoRkZR61JQ 
// I also didnt lock mouse, because mouse will be used for ui exploration 
//there is no lookrotation, because camera is fixed third person

public class PlayerController : MonoBehaviour
{
    [HideInInspector] public int acidContacts;
    [HideInInspector] public int safeContacts;
    private Vector3 lastSafePos;

    [Header("Acid forgiveness")]
    [Tooltip("Seconds Joy can keep moving after stepping off a safe object (lets her cross small gaps).")]
    public float safeGraceTime = 0.4f;
    [Tooltip("How far around Joy's feet (world units) a SafeStep object still counts as being stood on.")]
    public float safeSearchMargin = 0.3f;
    private float lastSafeTime = -10f;
    private Collider bodyCol;
    public Animator animator;
    public bool hotSpot = false;
    public openPuzzle puzzle;
    public pickUp pick;
    public Rigidbody rb;
    private float speed = 2;
    public float sensitivity, maxForce, jumpForce;
    private Vector2 _inputMove;
    public bool grounded;
    //private float lookRotation;
    [SerializeField] Transform cam;
    [SerializeField] private float smoothTime = 0.05f;
    private float _currentVelocity;
    public bool lockedDirection;
    private Vector3 moveDirection;

    void Awake()
    {
        // Joy's solid body collider (the non-trigger one on this object)
        foreach (Collider c in GetComponents<Collider>())
            if (!c.isTrigger) { bodyCol = c; break; }
    }

    // true if any SafeStep collider is under/around Joy's feet
    bool NearSafeStep()
    {
        if (bodyCol == null) return false;
        Bounds b = bodyCol.bounds;
        Vector3 center = new Vector3(b.center.x, b.min.y, b.center.z);
        Vector3 half = new Vector3(b.extents.x + safeSearchMargin, safeSearchMargin, b.extents.z + safeSearchMargin);
        Collider[] hits = Physics.OverlapBox(center, half, transform.rotation, ~0, QueryTriggerInteraction.Ignore);
        foreach (Collider h in hits)
        {
            Transform t = h.transform;
            while (t != null)
            {
                if (t.CompareTag("SafeStep")) return true;
                t = t.parent;
            }
        }
        return false;
    }

    void Update()
    {
        if (animator != null)
        {
            animator.SetFloat("Speed", _inputMove.magnitude * speed);
        }
        //camera dir
        Vector3 camForward = cam.forward;
        Vector3 camRight = cam.right;

        camForward.y = 0;
        camRight.y = 0;

        camForward.Normalize();
        camRight.Normalize();

        //creating relative cam direction 
        // https://www.youtube.com/watch?v=reWtxGTyN78
        Vector3 forwardRelative = _inputMove.y * camForward;
        Vector3 rightRelative = _inputMove.x * camRight;

        moveDirection = forwardRelative + rightRelative;

        if (_inputMove.sqrMagnitude == 0) return;


        // rotation 
        var _targetAngle = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg;
        var angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, _targetAngle, ref _currentVelocity, smoothTime);
        transform.rotation = Quaternion.Euler(0.0f, angle, 0.0f);
        //moveDirection = camForward * _inputMove.y + camRight * _inputMove.x;

        
    }

    public Transform Cam
    {
        get { return cam; }
        set { cam = value; }
    }

    public void onInteract(InputAction.CallbackContext context)
    {
        if (context.performed && puzzle != null && puzzle.indicator.activeSelf) 
        {
            puzzle.StartPuzzle();
        }
        if(context.performed)
        {
            float checkRadius = 1.5f;
            Collider[] hits = Physics.OverlapSphere(transform.position, checkRadius);
            foreach (Collider hit in hits)
            {
                if (hit.CompareTag("journal"))
                {
                    pick.pickUpJournal(hit);
                }
                if (hit.CompareTag("wire"))
                {
                    pick.pickUpWire(hit);
                }
            }
        }
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        //Debug.Log("Player moving!");
        _inputMove = context.ReadValue<Vector2>();
        //_direction = new Vector3(_input.x, 0.0f, _input.y);
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        //I also set condition only if they are in an environment with hot spot things will happen 
        if (context.performed && hotSpot ==true)
        {
            Jump();
        }
        //Debug.Log("Player moving!");
        //JumpVersion2();
        //_direction = new Vector3(_input.x, 0.0f, _input.y);
    }

    private void FixedUpdate()
    {
        Move();

        //MoveVer2();
    }

    void Move()
    {
        if (lockedDirection == true)
        {
            if (!grounded)
            {
                return;
            }
        }
        //find target velocity 
        // needs to be updated; you should not set velocity every physics frame because it breaks rigid built in physics, ned to add force.mode.velocity when adding force to rigidbody
        //need to solve slip
        // need to have seperate ground check system

        Vector3 currentVelocity = rb.linearVelocity;
        //Vector3 targetVelocity = new Vector3(_inputMove.x, 0.0f, _inputMove.y);
        Vector3 targetVelocity = moveDirection * speed;

        bool inAcid = acidContacts > 0;
        bool onSafe = safeContacts > 0 || (inAcid && NearSafeStep());
        if (onSafe) lastSafeTime = Time.time;
        bool inGrace = Time.time - lastSafeTime < safeGraceTime;

        if (!inAcid || onSafe || inGrace)
        {
            lastSafePos = transform.position;          // remember where she was safe
        }
        else
        {
            // in acid without a safe object: only allow moving back toward safety
            Vector3 toSafe = lastSafePos - transform.position;
            toSafe.y = 0f;
            if (Vector3.Dot(targetVelocity, toSafe) <= 0f)
                targetVelocity = Vector3.zero;          // walk in place
        }
        //targetVelocity *= speed;

        //align direction 
        //targetVelocity = transform.TransformDirection(targetVelocity);

        //calculate force
        Vector3 velocityChange = (targetVelocity - currentVelocity);
        // right now if you get on slope it doesnt fall
        //velocityChange = new Vector3(velocityChange.x, 0, velocityChange.z);
        velocityChange.y = 0f;


        //limit force 
        velocityChange = Vector3.ClampMagnitude(velocityChange, maxForce);

        //rb.AddForce(velocityChange, ForceMode.VelocityChange);
        //rb.AddForce(new Vector3(0, forceMagnitude, 0), ForceMode.VelocityChange);

        //rb.AddForce(new Vector3(velocityChange.x, 0.0f, velocityChange.z), ForceMode.VelocityChange);
        rb.AddForce(velocityChange, ForceMode.VelocityChange);
    }

   
    void Jump()
    {
        Debug.Log("Jump pressed. Grounded: " + grounded);

        if (lockedDirection == true)
        {
            if (!grounded)
            {
                return;
            }
        }

        Vector3 jumpForces = rb.linearVelocity; 
        if (grounded)
        {
            jumpForces.y = jumpForce;
        }
        rb.linearVelocity = jumpForces;
        hotSpot = false;
        //if (rb.linearVelocity.y < 0)
        //{
            //rb.gravityScale = Data.gravityScale * 1.5f;
        //}
    }

    /*
    void JumpVersion2()
    {
        if (!grounded)
        {
            return;
        }

        Vector3 jumpForces = rb.linearVelocity;
        if (grounded)
        {
            jumpForces.y = jumpForce;
        }
        rb.linearVelocity = jumpForces;
        grounded = false;
        //if (rb.linearVelocity.y < 0)
        //{
        //rb.gravityScale = Data.gravityScale * 1.5f;
        //}
    }
    */
    public void SetGrounded(bool state)
    {
        grounded = state;
    }

    public void ClearInput()
    {
        _inputMove = Vector2.zero;
    }
}
