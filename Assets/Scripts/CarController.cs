using UnityEngine;

// Arcade rally car: Rigidbody + WheelColliders, smooth steering rack.
[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    public WheelCollider frontLeft, frontRight, rearLeft, rearRight;
    public Transform frontLeftMesh, frontRightMesh, rearLeftMesh, rearRightMesh;
    public float motorTorque = 2200f;
    public float brakeTorque = 3500f;
    public float maxSteerAngle = 32f;
    public float steerSpeed = 2.2f; // rad/s rack speed, no snapping

    Rigidbody rb;
    float steer; // -1..1 smoothed

    void Awake() { rb = GetComponent<Rigidbody>(); rb.centerOfMass = new Vector3(0, -0.45f, 0); }

    void FixedUpdate()
    {
        float throttle = Input.GetAxis("Vertical");
        float steerInput = Input.GetAxis("Horizontal");
        bool handbrake = Input.GetKey(KeyCode.Space);

        float speedFactor = Mathf.Clamp01(1f - rb.linearVelocity.magnitude / 55f);
        float target = steerInput * (0.35f + 0.65f * speedFactor);
        steer = Mathf.MoveTowards(steer, target, steerSpeed * Time.fixedDeltaTime);

        float angle = steer * maxSteerAngle;
        frontLeft.steerAngle = angle;
        frontRight.steerAngle = angle;

        float motor = throttle * motorTorque;
        frontLeft.motorTorque = motor * 0.5f;
        frontRight.motorTorque = motor * 0.5f;
        rearLeft.motorTorque = motor * 0.5f;
        rearRight.motorTorque = motor * 0.5f;

        float brake = handbrake ? brakeTorque : 0f;
        rearLeft.brakeTorque = brake;
        rearRight.brakeTorque = brake;
    }
}
