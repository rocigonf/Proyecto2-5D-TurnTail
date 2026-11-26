using NaughtyAttributes;
using Unity.Cinemachine;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] float playerSpeed = 5f;
    float horizontalInput;
    [SerializeField] float rotationSpeed = 10f;

    [SerializeField] Transform cameraTransform;
    [SerializeField] Transform playerModel;
    [SerializeField] CameraRotation cameraRotation;

    PlayerShooting playerShooting;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (!cameraTransform) cameraTransform = Camera.main.transform;
        playerShooting = GetComponent<PlayerShooting>();
    }

    void Update()
    {
        horizontalInput = cameraRotation.IsRotating ? 0f : SOManagerInput.GetVector2("Move").x;
    }

    void FixedUpdate()
    {
        Move();
        ProcessShooting();
    }

    void Move()
    {
        Vector3 right = cameraTransform.right;
        right.y = 0f;
        right.Normalize();

        Vector3 horizontalVelocity = right * (horizontalInput * playerSpeed);
        rb.linearVelocity = new Vector3(horizontalVelocity.x, rb.linearVelocity.y, horizontalVelocity.z);

        if (horizontalInput != 0)
        {
            Vector3 playerFacingDirection = right * Mathf.Sign(horizontalInput);
            Quaternion target = Quaternion.LookRotation(playerFacingDirection);
            playerModel.rotation = Quaternion.Slerp(playerModel.rotation, target, rotationSpeed * Time.deltaTime);
        }
    }

    private void ProcessShooting()
    {
        if (SOManagerInput.WasPressed("Interact"))
        {
            playerShooting.Shoot();
        }
    }
}
