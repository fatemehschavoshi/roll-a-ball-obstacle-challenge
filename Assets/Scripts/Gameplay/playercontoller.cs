using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Move")]
    public float moveForce = 30f;
    public float maxSpeed = 12f;
    [Range(0f, 1f)] public float idleDamp = 0.95f;
    public bool cameraRelative = true;

    Rigidbody rb; Vector3 input; Transform cam;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.linearDamping = 0.2f;
        cam = Camera.main ? Camera.main.transform : null;
    }

    void Update()
    {
        input.x = Input.GetAxisRaw("Horizontal");
        input.z = Input.GetAxisRaw("Vertical");
        input = input.normalized;
    }

    void FixedUpdate()
    {
        Vector3 dir = new Vector3(input.x, 0, input.z);

        if (cameraRelative && cam)
        {
            Vector3 fwd = cam.forward; fwd.y = 0; fwd.Normalize();
            Vector3 right = cam.right; right.y = 0; right.Normalize();
            dir = (right * input.x + fwd * input.z).normalized;
        }

        if (dir.sqrMagnitude > 0.01f)
            rb.AddForce(dir * moveForce, ForceMode.Acceleration);
        else
            rb.linearVelocity = new Vector3(rb.linearVelocity.x * idleDamp, rb.linearVelocity.y, rb.linearVelocity.z * idleDamp);

        Vector3 v = rb.linearVelocity; v.y = 0;
        if (v.magnitude > maxSpeed)
        {
            v = v.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(v.x, rb.linearVelocity.y, v.z);
        }
    }
}
