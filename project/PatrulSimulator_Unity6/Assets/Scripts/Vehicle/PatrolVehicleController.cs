using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PatrolVehicleController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float acceleration = 12f;
    [SerializeField] private float reverseAcceleration = 7f;
    [SerializeField] private float maxSpeed = 18f;
    [SerializeField] private float turnSpeed = 85f;
    [SerializeField] private float brakeStrength = 18f;
    [SerializeField] private float lateralGrip = 5f;

    private Rigidbody body;
    private float throttleInput;
    private float steeringInput;
    private bool braking;

    public float SpeedKmh => body == null ? 0f : body.linearVelocity.magnitude * 3.6f;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.mass = 1250f;
        body.linearDamping = 0.15f;
        body.angularDamping = 2.5f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        body.centerOfMass = new Vector3(0f, -0.45f, 0f);
    }

    private void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        throttleInput = Input.GetAxisRaw("Vertical");
        steeringInput = Input.GetAxisRaw("Horizontal");
        braking = Input.GetKey(KeyCode.Space);
#endif
    }

    private void FixedUpdate()
    {
        Vector3 forward = transform.forward;
        float forwardSpeed = Vector3.Dot(body.linearVelocity, forward);
        float force = throttleInput >= 0f ? acceleration : reverseAcceleration;

        if (Mathf.Abs(throttleInput) > 0.01f && Mathf.Abs(forwardSpeed) < maxSpeed)
            body.AddForce(forward * throttleInput * force, ForceMode.Acceleration);

        if (braking)
            body.linearVelocity = Vector3.MoveTowards(body.linearVelocity, Vector3.zero, brakeStrength * Time.fixedDeltaTime);

        float speedFactor = Mathf.Clamp01(body.linearVelocity.magnitude / 2f);
        if (body.linearVelocity.magnitude > 0.25f)
        {
            float direction = forwardSpeed >= -0.1f ? 1f : -1f;
            float yaw = steeringInput * turnSpeed * speedFactor * direction * Time.fixedDeltaTime;
            body.MoveRotation(body.rotation * Quaternion.Euler(0f, yaw, 0f));
        }

        Vector3 localVelocity = transform.InverseTransformDirection(body.linearVelocity);
        localVelocity.x = Mathf.Lerp(localVelocity.x, 0f, lateralGrip * Time.fixedDeltaTime);
        body.linearVelocity = transform.TransformDirection(localVelocity);
    }

    public void SetThrottle(float value) => throttleInput = Mathf.Clamp(value, -1f, 1f);
    public void SetSteering(float value) => steeringInput = Mathf.Clamp(value, -1f, 1f);
    public void SetBrake(bool value) => braking = value;
}
