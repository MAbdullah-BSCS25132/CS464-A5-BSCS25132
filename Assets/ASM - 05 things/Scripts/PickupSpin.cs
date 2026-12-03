using UnityEngine;

public class PickupSpin : MonoBehaviour
{
    public float degreesPerSecond = 90f;
    public float bobHeight = 0.12f;
    public float bobSpeed = 1.5f;   // bobs per second
    public float bobPhase;          // keeps a row of pickups out of step

    float baseY;

    void OnEnable()
    {
        baseY = transform.position.y + bobHeight;
        bobPhase = (transform.position.x + transform.position.z) * 1.1f;
    }

    void Update()
    {
        transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.World);

        Vector3 p = transform.position;
        p.y = baseY + Mathf.Sin(Time.time * bobSpeed * 2f * Mathf.PI + bobPhase) * bobHeight;
        transform.position = p;
    }
}