using UnityEngine;

public class ChaseCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 9.2f;
    public float height = 3.1f;
    Vector3 velocity;

    void LateUpdate()
    {
        if (!target) return;
        Vector3 desired = target.position - target.forward * distance + Vector3.up * height;
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, 0.18f);
        transform.LookAt(target.position + target.forward * 6.5f + Vector3.up * 1.35f);
        var cam = GetComponent<Camera>();
        if (cam)
        {
            float speed = target.GetComponent<Rigidbody>()?.linearVelocity.magnitude ?? 0f;
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, 62f + Mathf.Clamp(speed * 0.22f, 0f, 9f), Time.deltaTime * 2.2f);
        }
    }
}
