using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;          // the ball
    public float distance = 10f;      // how far behind the ball
    public float height = 4f;         // how high above the ball
    public float lookUp = 2f;         // look a bit above the ball, so the sky shows
    public float smoothTime = 0.2f;   // higher = slower, smoother camera

    Vector3 velocity;

    void LateUpdate()
    {
        Vector3 desired = target.position + new Vector3(0f, height, -distance);
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
        transform.LookAt(target.position + Vector3.up * lookUp);
    }
}