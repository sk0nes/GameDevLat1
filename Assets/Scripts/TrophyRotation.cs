using UnityEngine;

public class TrophyRotation : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 45f;

    void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f, Space.World);
    }
}