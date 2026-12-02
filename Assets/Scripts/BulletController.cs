using UnityEngine;

public class BulletController : MonoBehaviour
{
    [Header("Bullet Settings")]
    [SerializeField] private float bulletLifeTime = 1f;
    [SerializeField] private int bulletDamage = 1;

    // [Header("Audio Settings")]
    // [SerializeField] private AudioClip destroyAudioClip;

    // [Header("Particle Settings")]
    // [SerializeField] private ParticleSystem impactParticles;

    /// <summary>
    /// Starts the bullet's lifetime countdown
    /// </summary>
    void OnEnable()
    {
        Debug.Log("Bala activada");
        Invoke(nameof(DeactivateBullet), bulletLifeTime);
    }

    /// <summary>
    /// Deactivates the bullet
    /// </summary>
    private void DeactivateBullet()
    {
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Manages collisions when bullets hit either the player, enemy or an obstacle.
    /// </summary>
    /// <param name="other"></param>
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Bullet hit: " + other.name, other);

        // Ignores camera limits
        if (other.CompareTag("CameraLimit")) return;

        // Tries to obtain the collider object's health
        other.TryGetComponent<HealthSystem>(out var health);

        switch (other.tag)
        {
            // If bullet hits an enemy, reduce its health
            case "Enemy":
                if (health)
                {
                    Debug.Log("Enemy damaged");
                    health.TakeDamage(bulletDamage);
                }
                break;
            // If a bullet hits an obstacle, destroy obstacle
            case "CollisionDamage":
                // AudioSource.PlayClipAtPoint(destroyAudioClip, other.transform.position);
                Destroy(other.gameObject);
                Debug.Log("Obstáculo destruído.");
                break;
            default:
                break;
        }

        // Instantiate(impactParticles, transform.position, Quaternion.identity);
        // Deactivates the bullet after it collides with another object
        DeactivateBullet();
    }
}