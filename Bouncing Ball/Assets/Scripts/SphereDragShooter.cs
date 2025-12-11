using UnityEngine;

public class SphereDragShooter : MonoBehaviour
{
    [Header("References")]
    public SpherePhysics sphere;        // Drag the sphere here
    public Transform arrow;             // A simple arrow object pointing forward

    [Header("Gauge Settings")]
    public float maxPower = 20f;
    public float chargeSpeed = 15f;
    private float currentPower = 0f;

    [Header("Aim Settings")]
    public float aimAngle = 180f;       // 180 degrees = left by default
    public float rotationSpeed = 60f;   // Degrees per second when pressing arrows

    private bool charging = false;

    void LateUpdate()
    {
        HandleAim();
        HandleCharging();
        UpdateArrow();
    }

    void HandleAim()
    {
        // Up arrow rotates up (aims more forward)
        // Down arrow rotates down (aims more backward)
        float input = 0f;
        if (Input.GetKey(KeyCode.UpArrow)) input += 1f;
        if (Input.GetKey(KeyCode.DownArrow)) input -= 1f;

        aimAngle += input * rotationSpeed * Time.deltaTime;
    }

    void HandleCharging()
    {
        if (Input.GetMouseButtonDown(1))
        {
            Debug.Log("Right Click");
            charging = true;
            currentPower = 0f;
        }

        if (Input.GetMouseButton(1) && charging)
        {
            currentPower += chargeSpeed * Time.deltaTime;
            currentPower = Mathf.Clamp(currentPower, 0f, maxPower);
            Debug.Log(currentPower);
        }

        if (Input.GetMouseButtonUp(1) && charging)
        {
            Shoot();
            charging = false;
        }
    }

    void Shoot()
    {
        // Convert aim angle into a direction on X-Z plane
        float radians = aimAngle * Mathf.Deg2Rad;
        Vector3 dir = new Vector3(Mathf.Cos(radians), 0f, -Mathf.Sin(radians));

        // Apply force as initial velocity to the sphere
        sphere.velocity = dir.normalized * currentPower;

        currentPower = 0f;
    }

    void UpdateArrow()
    {
        if (arrow == null) return;

        arrow.localScale = new Vector3(0.2f, 0.5f + currentPower * 0.05f, 0.2f);

        arrow.position = sphere.transform.position;

        arrow.rotation = Quaternion.Euler(90f, aimAngle, -90f);
    }
}
