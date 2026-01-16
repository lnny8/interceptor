using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;     // Sphere/Auto
    public Vector3 offset = new Vector3(0, 6, -8);
    public float smoothSpeed = 0.1f;

    void LateUpdate()
    {
        if (!target) return;

        // Zielposition + Offset
        Vector3 desiredPosition = target.position + offset;

        // Sanfte Bewegung
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;

        // Kamera immer auf das Auto schauen
        transform.LookAt(target.position + Vector3.up * 1f); // leicht oberhalb
    }
}
