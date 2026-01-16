using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class ArcadeCar : MonoBehaviour
{
    public float acceleration = 30f;
    public float maxSpeed = 15f;
    public float turnSpeed = 150f;
    public float dragOnGround = 2f;
    public float airDrag = 0.1f;

    Rigidbody rb;
    Vector2 moveInput;
    bool grounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearDamping = dragOnGround;
        rb.angularDamping = 2f;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        GroundCheck();
        Move();
        Turn();
        LimitSpeed();
    }

    void GroundCheck()
    {
        grounded = Physics.Raycast(transform.position, Vector3.down, 0.6f);
        rb.linearDamping = grounded ? dragOnGround : airDrag;
    }

    void Move()
    {
        if (!grounded) return;

        Vector3 forward = transform.forward * moveInput.y * acceleration;
        rb.AddForce(forward, ForceMode.Acceleration);
    }

    void Turn()
    {
        if (!grounded || Mathf.Abs(moveInput.y) < 0.1f) return;

        float turn = moveInput.x * turnSpeed * Time.fixedDeltaTime * Mathf.Sign(moveInput.y);
        Quaternion rotation = Quaternion.Euler(0f, turn, 0f);
        rb.MoveRotation(rb.rotation * rotation);
    }

    void LimitSpeed()
    {
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (flatVel.magnitude > maxSpeed)
        {
            Vector3 limited = flatVel.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(limited.x, rb.linearVelocity.y, limited.z);
        }
    }
}
