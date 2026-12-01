using Unity.Cinemachine;
using Unity.Mathematics;
using UnityEngine;

public class CameraRotation : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] Transform center;
    [SerializeField] float rotationSpeed = 360f;
    [SerializeField] float stepAngle = 90f;

    float targetYaw;

    public bool IsRotating { get; private set; }

    void Start()
    {
        targetYaw = transform.eulerAngles.y;
        transform.position = target.position;
    }

    void LateUpdate()
    {
        // Seguir al jugador (posición)
        transform.position = target.position;

        // Input de giro
        if (!IsRotating)
        {
            if (SOManagerInput.WasPressed("Previous")) targetYaw -= stepAngle;
            else if (SOManagerInput.WasPressed("Next")) targetYaw += stepAngle;
        }

        Quaternion targetRot = Quaternion.Euler(0f, targetYaw, 0f);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);

        IsRotating = Quaternion.Angle(transform.rotation, targetRot) > 0.01f;
    }
}
