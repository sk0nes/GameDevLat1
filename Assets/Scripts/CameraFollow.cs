using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Camera Settings")]
    public float smoothSpeed = 5f;

    [Header("Batas Kamera")]
    public float minX = 0f;
    public float maxX = 21f;

    void LateUpdate()
    {
        if (target == null)
            return;

        float targetX = Mathf.Clamp(
            target.position.x, minX, maxX
        );

        Vector3 targetPosition = new Vector3(
            targetX,
            transform.position.y,
            transform.position.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );
    }
}