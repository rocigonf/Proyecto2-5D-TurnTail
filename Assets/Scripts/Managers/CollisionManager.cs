using UnityEngine;

public class CollisionManager : MonoBehaviour
{
    [Header("Collision Settings")]
    [SerializeField] private int collisionDamage = 1;

    // [Header("Audio Settings")]
    // [SerializeField] private AudioClip landingAudioClip;

    // [Header("Particle Systems")]
    // [SerializeField] private ParticleSystem landingParticleSystem;

    HealthSystem playerHealth;
    // AudioSource audioSource;
    private bool isControllable = true;

    void Awake()
    {
        // audioSource = GetComponent<AudioSource>();
        playerHealth = GetComponent<HealthSystem>();
    }

    /// <summary>
    /// Manages collisions when the player touches either a launch pad, landing, pad, an enemy, walls or an obstacle.
    /// </summary>
    /// <param name="collision"></param>
    void OnCollisionEnter(Collision collision)
    {
        switch (collision.gameObject.tag)
        {
            // If the player collides with walls, enemies or obstacles, it takes damage
            case "Enemy":
            case "CollisionDamage":
                playerHealth.TakeDamage(collisionDamage);
                break;
            case "OutOfBounds":
                Debug.Log("Out of bounds collision detected");
                playerHealth.TakeDamage(9999);
                break;
            default:
                break;
        }
    }

    /// <summary>
    /// Manages the collision by disabling player control, 
    /// stopping ongoing audio, playing the specified audio clip
    /// </summary>
    /// <param name="audio"></param>
    // private void ManageCollision(AudioClip audio)
    private void ManageCollision()
    {
        isControllable = false;
        // audioSource.Stop();
        // audioSource.PlayOneShot(audio);
        GetComponent<PlayerController>().enabled = false;
    }
}