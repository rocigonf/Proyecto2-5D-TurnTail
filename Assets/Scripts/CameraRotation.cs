using UnityEngine;

public class CameraRotation : MonoBehaviour
{
    // The object the camera rig follows (usually the player).
    [SerializeField] Transform target;
    // Maximum rotation speed, in degrees per second.
    [SerializeField] float rotationSpeed = 360f;
    // Angle, in degrees, added or subtracted on each rotation input
    [SerializeField] float stepAngle = 90f;
    // The desired yaw (Y rotation) the camera is rotating around.
    float targetYaw;
    public bool IsRotating { get; private set; }

    /// <summary>
    /// Initializes the target yaw from the current rotation and
    /// snaps the rig to the target's position.
    /// </summary>
    void Start()
    {
        targetYaw = transform.eulerAngles.y;
        transform.position = target.position;
    }

    /// <summary>
    /// The camera follows the target's final position for the frame. 
    /// Handles rotation input and rotates the camera towards the desired yaw.
    /// </summary>
    void LateUpdate()
    {
        // Follows the player by position
        transform.position = target.position;

        // Only accepts new rotation input when the previous rotation has finished
        if (!IsRotating)
        {
            if (SOManagerInput.WasPressed("Previous")) targetYaw -= stepAngle;
            else if (SOManagerInput.WasPressed("Next")) targetYaw += stepAngle;
        }

        // Rotates at a constant speed around the target yaw
        Quaternion targetRot = Quaternion.Euler(0f, targetYaw, 0f);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);

        // Considers the camera is rotating until it reaches its target rotation
        IsRotating = Quaternion.Angle(transform.rotation, targetRot) > 0.01f;
    }
}